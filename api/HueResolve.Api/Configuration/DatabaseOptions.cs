namespace HueResolve.Api.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public string Provider { get; set; } = "SqlServer";

    public string DatabaseName { get; set; } = "HueResolveDev";

    public string ConnectionString { get; set; } =
        "Server=localhost;Database=HueResolve;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
}
