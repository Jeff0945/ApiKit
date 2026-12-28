using ApiKit.Jobs;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiKit.Bootstrap;

public static class BackgroundJobsExtensions
{
    public static IServiceCollection AddPersistentJobs(
        this IServiceCollection services,
        IConfiguration configuration,
        string connectionString)
    {
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));

        if (configuration.GetValue("Jobs:RunServer", true)) services.AddHangfireServer();

        services.AddSingleton<IJobQueue, HangfireJobQueue>();
        services.AddTransient(typeof(JobDispatcher<>));

        return services;
    }
}