using HueResolve.Api.Contracts.Public;
using HueResolve.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HueResolve.Api.Controllers.Public;

[ApiController]
[Route("api/public/map")]
public sealed class MapController(HueResolveDbContext dbContext) : ControllerBase
{
    [HttpGet("reports")]
    public async Task<ActionResult<IReadOnlyCollection<MapReportMarkerResponse>>> GetReportsAsync(
        [FromQuery] MapQueryParameters query,
        CancellationToken cancellationToken)
    {
        var reportsQuery = dbContext.Reports
            .AsNoTracking()
            .Include(x => x.Category)
            .AsQueryable();

        reportsQuery = ApplyFilters(reportsQuery, query);

        var reports = await reportsQuery
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(250)
            .Select(
                x => new MapReportMarkerResponse(
                    x.Id,
                    x.TrackingCode,
                    x.Title,
                    x.Category != null ? x.Category.Name : null,
                    x.Status.ToString(),
                    x.WardName,
                    x.DistrictName,
                    x.Latitude,
                    x.Longitude,
                    x.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(reports);
    }

    [HttpGet("hotspots")]
    public async Task<ActionResult<IReadOnlyCollection<HotspotResponse>>> GetHotspotsAsync(
        [FromQuery] MapQueryParameters query,
        CancellationToken cancellationToken)
    {
        var reportsQuery = dbContext.Reports
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.AdministrativeArea)
            .AsQueryable();

        reportsQuery = ApplyFilters(reportsQuery, query);

        var reports = await reportsQuery.ToListAsync(cancellationToken);
        var hotspots = reports
            .GroupBy(x => new { x.DistrictName, x.WardName })
            .Select(
                group =>
                {
                    var first = group.First();
                    var topCategory = group
                        .Where(x => x.Category is not null)
                        .GroupBy(x => x.Category!.Name)
                        .OrderByDescending(x => x.Count())
                        .Select(x => x.Key)
                        .FirstOrDefault();

                    return new HotspotResponse(
                        group.Key.DistrictName,
                        group.Key.WardName,
                        first.AdministrativeArea?.CenterLatitude ?? group.Average(x => x.Latitude),
                        first.AdministrativeArea?.CenterLongitude ?? group.Average(x => x.Longitude),
                        group.Count(),
                        topCategory);
                })
            .OrderByDescending(x => x.TotalReports)
            .ToList();

        return Ok(hotspots);
    }

    private static IQueryable<Domain.Report> ApplyFilters(IQueryable<Domain.Report> queryable, MapQueryParameters query)
    {
        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            queryable = queryable.Where(x => x.Category != null && x.Category.Code == query.Category);
        }

        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<Domain.ReportStatus>(query.Status, true, out var status))
        {
            queryable = queryable.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(query.District))
        {
            queryable = queryable.Where(x => x.DistrictName == query.District);
        }

        if (!string.IsNullOrWhiteSpace(query.Ward))
        {
            queryable = queryable.Where(x => x.WardName == query.Ward);
        }

        if (query.FromUtc.HasValue)
        {
            queryable = queryable.Where(x => x.CreatedAtUtc >= query.FromUtc.Value);
        }

        if (query.ToUtc.HasValue)
        {
            queryable = queryable.Where(x => x.CreatedAtUtc <= query.ToUtc.Value);
        }

        return queryable;
    }
}
