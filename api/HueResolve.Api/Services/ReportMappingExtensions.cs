using HueResolve.Api.Contracts.Admin;
using HueResolve.Api.Contracts.Public;
using HueResolve.Api.Domain;

namespace HueResolve.Api.Services;

public static class ReportMappingExtensions
{
    public static PublicReportDetailResponse ToPublicDetail(this Report report, string uploadRequestPath)
    {
        return new PublicReportDetailResponse(
            report.TrackingCode,
            report.Title,
            report.Description,
            report.Status.ToString(),
            report.Category?.Name,
            report.ClassificationState.ToString(),
            report.NeedsReview,
            report.AiConfidence,
            report.AddressText,
            report.WardName,
            report.DistrictName,
            report.Latitude,
            report.Longitude,
            report.CreatedAtUtc,
            report.UpdatedAtUtc,
            report.Attachments
                .OrderBy(x => x.CreatedAtUtc)
                .Select(
                    x => new ReportAttachmentDto(
                        x.OriginalFileName,
                        $"/{uploadRequestPath.Trim('/')}/{x.RelativePath}",
                        x.ContentType,
                        x.SizeBytes))
                .ToList(),
            report.StatusHistories
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(
                    x => new ReportStatusHistoryDto(
                        x.Status.ToString(),
                        x.Note,
                        x.UpdatedByName,
                        x.IsSystemGenerated,
                        x.CreatedAtUtc))
                .ToList());
    }

    public static AdminReportSummaryDto ToAdminSummary(this Report report)
    {
        var latestAssignment = report.Assignments
            .OrderByDescending(x => x.AssignedAtUtc)
            .FirstOrDefault();

        return new AdminReportSummaryDto(
            report.Id,
            report.TrackingCode,
            report.Title,
            report.Status.ToString(),
            report.Category?.Name,
            report.ClassificationState.ToString(),
            report.NeedsReview,
            report.ReporterName,
            report.DistrictName,
            report.WardName,
            latestAssignment?.Assignee?.FullName,
            report.CreatedAtUtc,
            report.UpdatedAtUtc);
    }

    public static AdminReportDetailDto ToAdminDetail(this Report report, string uploadRequestPath)
    {
        return new AdminReportDetailDto(
            report.Id,
            report.TrackingCode,
            report.Title,
            report.Description,
            report.ReporterName,
            report.ReporterPhone,
            report.Status.ToString(),
            report.Category?.Name,
            report.ClassificationState.ToString(),
            report.NeedsReview,
            report.AiConfidence,
            report.AddressText,
            report.WardName,
            report.DistrictName,
            report.Latitude,
            report.Longitude,
            report.ResolutionNote,
            report.CreatedAtUtc,
            report.UpdatedAtUtc,
            report.Attachments
                .OrderBy(x => x.CreatedAtUtc)
                .Select(
                    x => new ReportAttachmentDto(
                        x.OriginalFileName,
                        $"/{uploadRequestPath.Trim('/')}/{x.RelativePath}",
                        x.ContentType,
                        x.SizeBytes))
                .ToList(),
            report.StatusHistories
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(
                    x => new ReportStatusHistoryDto(
                        x.Status.ToString(),
                        x.Note,
                        x.UpdatedByName,
                        x.IsSystemGenerated,
                        x.CreatedAtUtc))
                .ToList(),
            report.Assignments
                .OrderByDescending(x => x.AssignedAtUtc)
                .Select(
                    x => new AdminReportAssignmentDto(
                        x.AssigneeId,
                        x.Assignee?.FullName ?? "Chưa xác định",
                        x.Note,
                        x.AssignedAtUtc))
                .ToList());
    }
}
