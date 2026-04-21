namespace HueResolve.Api.Contracts.Public;

public sealed class MapQueryParameters
{
    public string? Category { get; set; }

    public string? Status { get; set; }

    public string? District { get; set; }

    public string? Ward { get; set; }

    public DateTime? FromUtc { get; set; }

    public DateTime? ToUtc { get; set; }
}
