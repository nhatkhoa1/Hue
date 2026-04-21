using System.Security.Claims;
using HueResolve.Api.Configuration;
using HueResolve.Api.Contracts.Admin;
using HueResolve.Api.Data;
using HueResolve.Api.Domain;
using HueResolve.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HueResolve.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/admin/reports")]
public sealed class ReportsController(
    HueResolveDbContext dbContext,
    StatusTransitionValidator statusTransitionValidator,
    IOptions<StorageOptions> storageOptions) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AdminReportSummaryDto>>> GetReportsAsync(
        [FromQuery] AdminReportFilterQuery query,
        CancellationToken cancellationToken)
    {
        var reportsQuery = dbContext.Reports
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Assignments)
            .ThenInclude(x => x.Assignee)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            reportsQuery = reportsQuery.Where(
                x => x.Title.Contains(query.Search)
                    || x.TrackingCode.Contains(query.Search)
                    || x.ReporterName.Contains(query.Search));
        }

        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<ReportStatus>(query.Status, true, out var status))
        {
            reportsQuery = reportsQuery.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            reportsQuery = reportsQuery.Where(x => x.Category != null && x.Category.Code == query.Category);
        }

        if (query.NeedsReview.HasValue)
        {
            reportsQuery = reportsQuery.Where(x => x.NeedsReview == query.NeedsReview.Value);
        }

        var reports = await reportsQuery
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);

        return Ok(reports.Select(x => x.ToAdminSummary()).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AdminReportDetailDto>> GetReportAsync(Guid id, CancellationToken cancellationToken)
    {
        var report = await BuildDetailQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (report is null)
        {
            return NotFound();
        }

        return Ok(report.ToAdminDetail(storageOptions.Value.RequestPath));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<AdminReportDetailDto>> UpdateStatusAsync(
        Guid id,
        [FromBody] UpdateReportStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<ReportStatus>(request.Status, true, out var nextStatus))
        {
            return BadRequest(new { message = "Trạng thái không hợp lệ." });
        }

        var report = await dbContext.Reports
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (report is null)
        {
            return NotFound();
        }

        if (!statusTransitionValidator.CanTransition(report.Status, nextStatus))
        {
            return BadRequest(new { message = "Không thể chuyển trạng thái theo luồng xử lý hiện tại." });
        }

        report.Status = nextStatus;
        report.UpdatedAtUtc = DateTime.UtcNow;
        report.ResolutionNote = request.Note?.Trim();

        if (nextStatus == ReportStatus.HoanThanh)
        {
            report.CompletedAtUtc = DateTime.UtcNow;
        }

        dbContext.ReportStatusHistories.Add(
            new ReportStatusHistory
            {
                ReportId = report.Id,
                Status = nextStatus,
                Note = request.Note?.Trim(),
                UpdatedByName = User.FindFirstValue(ClaimTypes.Name) ?? "Cán bộ xử lý",
                IsSystemGenerated = false
            });

        await dbContext.SaveChangesAsync(cancellationToken);

        var updatedReport = await BuildDetailQuery().FirstAsync(x => x.Id == id, cancellationToken);

        return Ok(updatedReport.ToAdminDetail(storageOptions.Value.RequestPath));
    }

    [HttpPatch("{id:guid}/assign")]
    public async Task<ActionResult<AdminReportDetailDto>> AssignAsync(
        Guid id,
        [FromBody] AssignReportRequest request,
        CancellationToken cancellationToken)
    {
        var report = await dbContext.Reports
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (report is null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var assigneeId = request.AssigneeId ?? Guid.Parse(currentUserId!);

        var assignee = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == assigneeId, cancellationToken);
        if (assignee is null)
        {
            return BadRequest(new { message = "Không tìm thấy cán bộ được giao xử lý." });
        }

        dbContext.Assignments.Add(
            new Assignment
            {
                ReportId = report.Id,
                AssigneeId = assignee.Id,
                Note = request.Note?.Trim()
            });

        report.UpdatedAtUtc = DateTime.UtcNow;
        dbContext.ReportStatusHistories.Add(
            new ReportStatusHistory
            {
                ReportId = report.Id,
                Status = report.Status,
                Note = $"Phân công xử lý cho {assignee.FullName}. {request.Note}".Trim(),
                UpdatedByName = User.FindFirstValue(ClaimTypes.Name) ?? "Cán bộ xử lý",
                IsSystemGenerated = false
            });

        await dbContext.SaveChangesAsync(cancellationToken);
        var updatedReport = await BuildDetailQuery().FirstAsync(x => x.Id == id, cancellationToken);

        return Ok(updatedReport.ToAdminDetail(storageOptions.Value.RequestPath));
    }

    private IQueryable<Report> BuildDetailQuery()
    {
        return dbContext.Reports
            .Include(x => x.Category)
            .Include(x => x.Attachments)
            .Include(x => x.StatusHistories)
            .Include(x => x.Assignments)
            .ThenInclude(x => x.Assignee);
    }
}
