using System.Text.Json;
using HueResolve.Api.Configuration;
using HueResolve.Api.Contracts.Public;
using HueResolve.Api.Data;
using HueResolve.Api.Domain;
using HueResolve.Api.Infrastructure.Classification;
using HueResolve.Api.Infrastructure.Files;
using HueResolve.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HueResolve.Api.Controllers.Public;

[ApiController]
[Route("api/public/reports")]
public sealed class ReportsController(
    HueResolveDbContext dbContext,
    TrackingCodeGenerator trackingCodeGenerator,
    IClassificationQueue classificationQueue,
    IFileStorageService fileStorageService,
    IOptions<StorageOptions> storageOptions) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web);

    [HttpPost]
    [RequestSizeLimit(15_000_000)]
    public async Task<ActionResult<CreateReportResponse>> CreateAsync(
        [FromForm] CreateReportRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedPhone = PhoneNumberNormalizer.Normalize(request.ReporterPhone);
        if (normalizedPhone.Length < 9)
        {
            ModelState.AddModelError(nameof(request.ReporterPhone), "Số điện thoại không hợp lệ.");
            return ValidationProblem(ModelState);
        }

        var report = new Report
        {
            TrackingCode = await GenerateUniqueTrackingCodeAsync(cancellationToken),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            ReporterName = request.ReporterName.Trim(),
            ReporterPhone = normalizedPhone,
            AddressText = request.AddressText.Trim(),
            WardName = request.WardName.Trim(),
            DistrictName = request.DistrictName.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            ClassificationState = ClassificationState.Pending,
            Status = ReportStatus.TiepNhan,
            NeedsReview = false
        };

        var area = await dbContext.AdministrativeAreas.FirstOrDefaultAsync(
            x => x.DistrictName == report.DistrictName && x.WardName == report.WardName,
            cancellationToken);

        if (area is not null)
        {
            report.AdministrativeAreaId = area.Id;
        }

        if (request.Attachments is { Count: > 0 })
        {
            foreach (var file in request.Attachments)
            {
                var stored = await fileStorageService.SaveReportAttachmentAsync(report.Id, file, cancellationToken);
                report.Attachments.Add(
                    new ReportAttachment
                    {
                        OriginalFileName = file.FileName,
                        StoredFileName = stored.StoredFileName,
                        RelativePath = stored.RelativePath,
                        ContentType = stored.ContentType,
                        SizeBytes = stored.SizeBytes
                    });
            }
        }

        report.StatusHistories.Add(
            new ReportStatusHistory
            {
                Status = ReportStatus.TiepNhan,
                Note = "Phản ánh đã được tiếp nhận và đang chờ AI phân loại.",
                UpdatedByName = "Hệ thống",
                IsSystemGenerated = true
            });

        dbContext.Reports.Add(report);
        await dbContext.SaveChangesAsync(cancellationToken);
        await classificationQueue.QueueAsync(report.Id, cancellationToken);

        return Created(
            "/api/public/reports/track",
            new CreateReportResponse(
                report.Id,
                report.TrackingCode,
                report.Status.ToString(),
                report.ClassificationState.ToString(),
                report.NeedsReview,
                report.CreatedAtUtc));
    }

    [HttpPost("track")]
    public async Task<ActionResult<PublicReportDetailResponse>> TrackAsync(
        [FromBody] TrackReportRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedPhone = PhoneNumberNormalizer.Normalize(request.Phone);

        var report = await dbContext.Reports
            .Include(x => x.Category)
            .Include(x => x.Attachments)
            .Include(x => x.StatusHistories)
            .FirstOrDefaultAsync(
                x => x.TrackingCode == request.TrackingCode.Trim().ToUpperInvariant()
                    && x.ReporterPhone == normalizedPhone,
                cancellationToken);

        if (report is null)
        {
            return NotFound(new { message = "Không tìm thấy phản ánh với mã tra cứu và số điện thoại đã cung cấp." });
        }

        var response = report.ToPublicDetail(storageOptions.Value.RequestPath);
        Response.ContentType = "application/json";
        await Response.WriteAsync(JsonSerializer.Serialize(response, JsonSerializerOptions), cancellationToken);
        return new EmptyResult();
    }

    private async Task<string> GenerateUniqueTrackingCodeAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var trackingCode = trackingCodeGenerator.Generate();
            var exists = await dbContext.Reports.AnyAsync(x => x.TrackingCode == trackingCode, cancellationToken);
            if (!exists)
            {
                return trackingCode;
            }
        }

        throw new InvalidOperationException("Không thể tạo mã tra cứu duy nhất.");
    }
}
