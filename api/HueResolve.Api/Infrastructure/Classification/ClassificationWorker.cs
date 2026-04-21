using HueResolve.Api.Configuration;
using HueResolve.Api.Data;
using HueResolve.Api.Domain;
using HueResolve.Api.Infrastructure.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HueResolve.Api.Infrastructure.Classification;

public sealed class ClassificationWorker(
    IServiceScopeFactory scopeFactory,
    IClassificationQueue queue,
    ILogger<ClassificationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Guid reportId;

            try
            {
                reportId = await queue.DequeueAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            await ProcessReportAsync(reportId, stoppingToken);
        }
    }

    private async Task ProcessReportAsync(Guid reportId, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<HueResolveDbContext>();
        var aiClient = scope.ServiceProvider.GetRequiredService<IAiClassificationClient>();
        var aiOptions = scope.ServiceProvider.GetRequiredService<IOptions<AiServiceOptions>>().Value;

        var report = await dbContext.Reports.FirstOrDefaultAsync(x => x.Id == reportId, cancellationToken);
        if (report is null || report.ClassificationState != ClassificationState.Pending)
        {
            return;
        }

        var aiResult = await aiClient.ClassifyAsync(report.Description, cancellationToken);
        var fallbackCategory = await dbContext.Categories.FirstAsync(x => x.Code == "Khac", cancellationToken);

        report.UpdatedAtUtc = DateTime.UtcNow;

        if (!aiResult.Success)
        {
            report.CategoryId = fallbackCategory.Id;
            report.ClassificationState = ClassificationState.Failed;
            report.NeedsReview = true;
            report.AiConfidence = null;
            report.StatusHistories.Add(
                new ReportStatusHistory
                {
                    Status = report.Status,
                    Note = "Phân loại AI thất bại, hệ thống gán mặc định vào nhóm Khác.",
                    UpdatedByName = "Hue Resolve AI",
                    IsSystemGenerated = true
                });

            await dbContext.SaveChangesAsync(cancellationToken);
            return;
        }

        if (aiResult.Confidence.GetValueOrDefault() < aiOptions.LowConfidenceThreshold)
        {
            report.CategoryId = fallbackCategory.Id;
            report.ClassificationState = ClassificationState.LowConfidence;
            report.NeedsReview = true;
            report.AiConfidence = aiResult.Confidence;
            report.StatusHistories.Add(
                new ReportStatusHistory
                {
                    Status = report.Status,
                    Note = $"AI có độ tin cậy thấp ({aiResult.Confidence:P0}), cần cán bộ rà soát lại danh mục.",
                    UpdatedByName = "Hue Resolve AI",
                    IsSystemGenerated = true
                });

            await dbContext.SaveChangesAsync(cancellationToken);
            return;
        }

        var category = await dbContext.Categories.FirstOrDefaultAsync(
            x => x.Code == aiResult.CategoryCode,
            cancellationToken);

        report.CategoryId = category?.Id ?? fallbackCategory.Id;
        report.ClassificationState = ClassificationState.Success;
        report.NeedsReview = category is null;
        report.AiConfidence = aiResult.Confidence;
        report.StatusHistories.Add(
            new ReportStatusHistory
            {
                Status = report.Status,
                Note = $"AI đã phân loại phản ánh vào nhóm {category?.Name ?? fallbackCategory.Name}.",
                UpdatedByName = "Hue Resolve AI",
                IsSystemGenerated = true
            });

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Classified report {ReportId} with category {CategoryCode}.", reportId, aiResult.CategoryCode);
    }
}
