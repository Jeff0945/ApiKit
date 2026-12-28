using Hangfire;

namespace ApiKit.Jobs;

public sealed class HangfireJobQueue(IBackgroundJobClient client) : IJobQueue
{
    public string Enqueue<TJob>(TJob job) where TJob : IBackgroundJob
    {
        return client.Enqueue<JobDispatcher<TJob>>(d => d.ExecuteAsync(job, CancellationToken.None));
    }

    public string Schedule<TJob>(TJob job, TimeSpan delay) where TJob : IBackgroundJob
    {
        return client.Schedule<JobDispatcher<TJob>>(d => d.ExecuteAsync(job, CancellationToken.None), delay);
    }
}