using SmsBoomber.Models;

namespace SmsBoomber.Services;

public interface ILocalEndpointService
{
    IReadOnlyList<string> Endpoints { get; }

    Task<BatchProgress> SendBatchAsync(
        string identifier,
        IProgress<BatchProgress>? progress = null,
        CancellationToken cancellationToken = default);
}
