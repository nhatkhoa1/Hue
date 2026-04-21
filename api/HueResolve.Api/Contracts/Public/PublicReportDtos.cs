namespace HueResolve.Api.Contracts.Public;

public sealed record CreateReportResponse(
    Guid Id,
    string TrackingCode,
    string Status,
    string ClassificationState,
    bool NeedsReview,
    DateTime CreatedAtUtc);

public sealed record ReportAttachmentDto(
    string FileName,
    string Url,
    string ContentType,
    long SizeBytes);

public sealed record ReportStatusHistoryDto(
    string Status,
    string? Note,
    string UpdatedByName,
    bool IsSystemGenerated,
    DateTime CreatedAtUtc);

public sealed record PublicReportDetailResponse(
    string TrackingCode,
    string Title,
    string Description,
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
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    List<ReportAttachmentDto> Attachments,
    List<ReportStatusHistoryDto> StatusHistories);

public sealed record MapReportMarkerResponse(
    Guid Id,
    string TrackingCode,
    string Title,
    string? CategoryName,
    string Status,
    string WardName,
    string DistrictName,
    double Latitude,
    double Longitude,
    DateTime CreatedAtUtc);

public sealed record HotspotResponse(
    string DistrictName,
    string WardName,
    double Latitude,
    double Longitude,
    int TotalReports,
    string? TopCategory);
