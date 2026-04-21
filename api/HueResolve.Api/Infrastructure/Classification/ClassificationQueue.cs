using System.Threading.Channels;

namespace HueResolve.Api.Infrastructure.Classification;

public sealed class ClassificationQueue : IClassificationQueue
{
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>();

    public ValueTask QueueAsync(Guid reportId, CancellationToken cancellationToken)
    {
        return _channel.Writer.WriteAsync(reportId, cancellationToken);
    }

    public ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAsync(cancellationToken);
    }
}
