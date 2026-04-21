namespace HueResolve.Api.Domain;

public sealed class Report
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string TrackingCode { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ReporterName { get; set; } = string.Empty;

    public string ReporterPhone { get; set; } = string.Empty;

    public string AddressText { get; set; } = string.Empty;

    public string WardName { get; set; } = string.Empty;

    public string DistrictName { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public int? AdministrativeAreaId { get; set; }

    public AdministrativeArea? AdministrativeArea { get; set; }

    public double? AiConfidence { get; set; }

    public ClassificationState ClassificationState { get; set; } = ClassificationState.Pending;

    public bool NeedsReview { get; set; }

    public ReportStatus Status { get; set; } = ReportStatus.TiepNhan;

    public string? ResolutionNote { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<ReportAttachment> Attachments { get; set; } = new List<ReportAttachment>();

    public ICollection<ReportStatusHistory> StatusHistories { get; set; } = new List<ReportStatusHistory>();

    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}
