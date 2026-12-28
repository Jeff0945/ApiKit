namespace ApiKit.Jobs;

public interface IJobQueue
{
    string Enqueue<TJob>(TJob job) where TJob : IBackgroundJob;
    string Schedule<TJob>(TJob job, TimeSpan delay) where TJob : IBackgroundJob;
}