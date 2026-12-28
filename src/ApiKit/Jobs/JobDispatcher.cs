namespace ApiKit.Jobs;

public sealed class JobDispatcher<TJob>(IBackgroundJobHandler<TJob> handler) where TJob : IBackgroundJob
{
    public Task ExecuteAsync(TJob job, CancellationToken ct)
    {
        return handler.HandleAsync(job, ct);
    }
}