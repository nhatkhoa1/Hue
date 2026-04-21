namespace HueResolve.Api.Services;

public sealed class TrackingCodeGenerator
{
    public string Generate()
    {
        return $"HR-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(0, 1_000_000):D6}";
    }
}
