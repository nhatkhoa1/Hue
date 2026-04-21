namespace HueResolve.Api.Configuration;

public sealed class AiServiceOptions
{
    public const string SectionName = "AiService";

    public string BaseUrl { get; set; } = "http://localhost:8000";

    public int TimeoutSeconds { get; set; } = 20;

    public double LowConfidenceThreshold { get; set; } = 0.60d;
}
