namespace HueResolve.Api.Domain;

public sealed class Category
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
