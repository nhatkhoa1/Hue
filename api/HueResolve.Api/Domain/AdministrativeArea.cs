namespace HueResolve.Api.Domain;

public sealed class AdministrativeArea
{
    public int Id { get; set; }

    public string DistrictName { get; set; } = string.Empty;

    public string WardName { get; set; } = string.Empty;

    public double CenterLatitude { get; set; }

    public double CenterLongitude { get; set; }

    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
