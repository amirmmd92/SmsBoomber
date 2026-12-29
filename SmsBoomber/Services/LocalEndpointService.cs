using SmsBoomber.Models;
using System.Diagnostics;
using System.Net.Http.Json;

namespace SmsBoomber.Services;

public sealed class LocalEndpointService : ILocalEndpointService
{
    

    private sealed record EndpointSpec(
        string Url,
        Func<string, HttpContent?> BuildContent);

    // Single shared HttpClient for the app lifetime to prevent socket exhaustion.
    private static readonly HttpClient SharedClient = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    // Configure authorized/local endpoints here; distinct URLs ensure each endpoint runs once per trigger.
    private static readonly IReadOnlyList<EndpointSpec> ConfiguredEndpoints = new EndpointSpec[]
    {
                

    }
    .DistinctBy(e => e.Url, StringComparer.OrdinalIgnoreCase)
    .ToArray();

    private static readonly IReadOnlyList<string> EndpointUrls =
        ConfiguredEndpoints.Select(e => e.Url).ToArray();

    static LocalEndpointService()
    {
        SharedClient.DefaultRequestHeaders.UserAgent.ParseAdd("SmsBoomber-Client/1.0");
    }

    public IReadOnlyList<string> Endpoints => EndpointUrls;


    public async Task<BatchProgress> SendBatchAsync(
        string identifier,
        IProgress<BatchProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var endpoints = ConfiguredEndpoints;
        int endpointCount = endpoints.Count;
        if (endpointCount == 0)
            throw new InvalidOperationException("No configured endpoints.");

        const int workerCount = 4;

        int completed = 0;
        int succeeded = 0;
        long index = -1;

        var workers = new Task[workerCount];

        for (int w = 0; w < workerCount; w++)
        {
            workers[w] = Task.Run(async () =>
            {
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    long i = Interlocked.Increment(ref index);
                    var spec = endpoints[(int)(i % endpointCount)];

                    bool success = await SendSingleAsync(
                        spec,
                        identifier,
                        cancellationToken);

                    int currentCompleted = Interlocked.Increment(ref completed);

                    int currentSucceeded = success
                        ? Interlocked.Increment(ref succeeded)
                        : Volatile.Read(ref succeeded);

                    
                    progress?.Report(
                        new BatchProgress(currentCompleted, currentSucceeded, 0));
                }
            }, cancellationToken);
        }

        
        await Task.WhenAll(workers);

        return new BatchProgress(
            Volatile.Read(ref completed),
            Volatile.Read(ref succeeded),
            0);
    }


    private static async Task<bool> SendSingleAsync(
        EndpointSpec spec,
        string phoneNumber,
        CancellationToken cancellationToken)
    {
        try
        {
            using var content = spec.BuildContent(phoneNumber);

            using var timeoutCts =
                CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken);

            timeoutCts.CancelAfter(
                TimeSpan.FromSeconds(15));

            using var response = await SharedClient.PostAsync(
                spec.Url,
                content,
                timeoutCts.Token);

            return response.IsSuccessStatusCode;
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            Debug.WriteLine(
                $"Request timeout: {spec.Url}");

            return false;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"Request failed for {spec.Url}: {ex.Message}");

            return false;
        }
    }

}
