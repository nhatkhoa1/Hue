namespace HueResolve.Api.Infrastructure.Classification;

public interface IClassificationQueue
{
    ValueTask QueueAsync(Guid reportId, CancellationToken cancellationToken);

    ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken);
}
