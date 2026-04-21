namespace HueResolve.Api.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "HueResolve.Api";

    public string Audience { get; set; } = "HueResolve.Client";

    public string SecretKey { get; set; } = "ReplaceThisWithASecureKeyAtLeast32Characters";

    public int ExpirationMinutes { get; set; } = 480;
}
