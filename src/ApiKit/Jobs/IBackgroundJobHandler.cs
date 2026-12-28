namespace ApiKit.Jobs;

public interface IBackgroundJobHandler<in TJob> where TJob : IBackgroundJob
{
    Task HandleAsync(TJob job, CancellationToken ct);
}