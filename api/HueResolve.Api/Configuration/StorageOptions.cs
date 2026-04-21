namespace HueResolve.Api.Configuration;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string RootPath { get; set; } = "uploads";

    public string RequestPath { get; set; } = "uploads";
}
