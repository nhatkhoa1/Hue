using HueResolve.Api.Contracts.Admin;
using HueResolve.Api.Data;
using HueResolve.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HueResolve.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/admin/dashboard")]
public sealed class DashboardController(HueResolveDbContext dbContext) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var reports = await dbContext.Reports
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Assignments)
            .ThenInclude(x => x.Assignee)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var statusCounts = reports
            .GroupBy(x => x.Status.ToString())
            .Select(x => new DashboardMetricDto(x.Key, x.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        var categoryCounts = reports
            .GroupBy(x => x.Category?.Name ?? "Chưa phân loại")
            .Select(x => new DashboardMetricDto(x.Key, x.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        var districtCounts = reports
            .GroupBy(x => new { x.DistrictName, x.WardName })
            .Select(x => new DistrictHeatDto(x.Key.DistrictName, x.Key.WardName, x.Count()))
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToList();

        var recentReports = reports
            .Take(8)
            .Select(x => x.ToAdminSummary())
            .ToList();

        return Ok(
            new DashboardSummaryResponse(
                statusCounts,
                categoryCounts,
                districtCounts,
                reports.Count(x => x.NeedsReview),
                recentReports));
    }
}
