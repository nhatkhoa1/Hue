using System.ComponentModel.DataAnnotations;

namespace HueResolve.Api.Contracts.Public;

public sealed class TrackReportRequest
{
    [Required]
    [StringLength(32, MinimumLength = 10)]
    public string TrackingCode { get; set; } = string.Empty;

    [Required]
    [StringLength(32, MinimumLength = 9)]
    public string Phone { get; set; } = string.Empty;
}
