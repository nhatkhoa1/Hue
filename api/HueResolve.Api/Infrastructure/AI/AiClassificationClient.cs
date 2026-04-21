using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace HueResolve.Api.Infrastructure.AI;

public sealed class AiClassificationClient(HttpClient httpClient, ILogger<AiClassificationClient> logger)
    : IAiClassificationClient
{
    public async Task<AiClassificationResult> ClassifyAsync(string description, CancellationToken cancellationToken)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync("/classify", new { description }, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("AI service returned status code {StatusCode}.", response.StatusCode);
                return AiClassificationResult.Failed("AI service returned an unexpected status code.");
            }

            var payload = await response.Content.ReadFromJsonAsync<AiClassificationResponse>(cancellationToken: cancellationToken);
            if (payload is null || string.IsNullOrWhiteSpace(payload.Category))
            {
                return AiClassificationResult.Failed("AI service returned an empty payload.");
            }

            return new AiClassificationResult(true, payload.Category, payload.Confidence, null);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Unable to classify report with AI service.");
            return AiClassificationResult.Failed("Unable to reach AI service.");
        }
    }

    private sealed record AiClassificationResponse(string Category, double Confidence);
}
