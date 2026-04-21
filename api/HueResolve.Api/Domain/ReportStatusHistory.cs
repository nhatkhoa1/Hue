namespace HueResolve.Api.Domain;

public sealed class ReportStatusHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ReportId { get; set; }

    public Report? Report { get; set; }

    public ReportStatus Status { get; set; }

    public string? Note { get; set; }

    public string UpdatedByName { get; set; } = string.Empty;

    public bool IsSystemGenerated { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
