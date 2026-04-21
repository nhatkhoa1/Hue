using System.ComponentModel.DataAnnotations;

namespace HueResolve.Api.Contracts.Admin;

public sealed class AdminReportFilterQuery
{
    public string? Search { get; set; }

    public string? Status { get; set; }

    public string? Category { get; set; }

    public bool? NeedsReview { get; set; }
}

public sealed record AdminReportSummaryDto(
    Guid Id,
    string TrackingCode,
    string Title,
    string Status,
    string? CategoryName,
    string ClassificationState,
    bool NeedsReview,
    string ReporterName,
    string DistrictName,
    string WardName,
    string? AssigneeName,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record AdminReportAssignmentDto(
    Guid AssigneeId,
    string AssigneeName,
    string? Note,
    DateTime AssignedAtUtc);

public sealed record AdminReportDetailDto(
    Guid Id,
    string TrackingCode,
    string Title,
    string Description,
    string ReporterName,
    string ReporterPhone,
    string Status,
    string? CategoryName,
    string ClassificationState,
    bool NeedsReview,
    double? AiConfidence,
    string AddressText,
    string WardName,
    string DistrictName,
    double Latitude,
    double Longitude,
    string? ResolutionNote,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    List<Contracts.Public.ReportAttachmentDto> Attachments,
    List<Contracts.Public.ReportStatusHistoryDto> StatusHistories,
    List<AdminReportAssignmentDto> Assignments);

public sealed class UpdateReportStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Note { get; set; }
}

public sealed class AssignReportRequest
{
    public Guid? AssigneeId { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }
}

public sealed record DashboardMetricDto(string Label, int Count);

public sealed record DistrictHeatDto(string DistrictName, string WardName, int Count);

public sealed record DashboardSummaryResponse(
    List<DashboardMetricDto> StatusCounts,
    List<DashboardMetricDto> CategoryCounts,
    List<DistrictHeatDto> DistrictCounts,
    int PendingReviewCount,
    List<AdminReportSummaryDto> RecentReports);
