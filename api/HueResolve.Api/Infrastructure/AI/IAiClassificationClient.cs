namespace HueResolve.Api.Infrastructure.AI;

public interface IAiClassificationClient
{
    Task<AiClassificationResult> ClassifyAsync(string description, CancellationToken cancellationToken);
}

public sealed record AiClassificationResult(
    bool Success,
    string? CategoryCode,
    double? Confidence,
    string? ErrorMessage)
{
    public static AiClassificationResult Failed(string message) => new(false, null, null, message);
}
