namespace HueResolve.Api.Domain;

public sealed class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ReportId { get; set; }

    public Report? Report { get; set; }

    public Guid AssigneeId { get; set; }

    public User? Assignee { get; set; }

    public string? Note { get; set; }

    public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;
}
