using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace HueResolve.Api.Contracts.Public;

public sealed class CreateReportRequest : IValidatableObject
{
    [Required]
    [StringLength(160, MinimumLength = 8)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(4000, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string ReporterName { get; set; } = string.Empty;

    [Required]
    [StringLength(32, MinimumLength = 9)]
    public string ReporterPhone { get; set; } = string.Empty;

    [Required]
    [StringLength(255, MinimumLength = 5)]
    public string AddressText { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string WardName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string DistrictName { get; set; } = string.Empty;

    [Range(-90d, 90d)]
    public double Latitude { get; set; }

    [Range(-180d, 180d)]
    public double Longitude { get; set; }

    public List<IFormFile>? Attachments { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Attachments is { Count: > 5 })
        {
            yield return new ValidationResult("Tối đa 5 ảnh cho mỗi phản ánh.", [nameof(Attachments)]);
        }
    }
}
