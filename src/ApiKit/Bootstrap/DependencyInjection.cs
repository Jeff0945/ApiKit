using System.Reflection;
using ApiKit.Abstractions;
using ApiKit.Jobs;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ApiKit.Bootstrap;

public static class DependencyInjection
{
    private static readonly HashSet<Type> MarkerInterfaces =
    [
        typeof(IScopedService),
        typeof(ITransientService),
        typeof(ISingletonService)
    ];

    public static IServiceCollection AddApiKitCore(this IServiceCollection services, Assembly appAssembly)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddValidatorsFromAssembly(appAssembly);

        var types = appAssembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false });

        foreach (var type in types)
        {
            RegisterMarkerService(services, type, appAssembly);
            RegisterJobHandlers(services, type);
        }

        return services;
    }

    private static void RegisterMarkerService(IServiceCollection services, Type type, Assembly appAssembly)
    {
        var lifetime = ResolveLifetime(type);
        if (lifetime is null) return;

        // Register concrete type so services can be injected directly without mandatory interfaces
        services.Add(new ServiceDescriptor(type, type, lifetime.Value));

        // Also register same-assembly interfaces sharing the same scoped/singleton instance
        var interfaces = type.GetInterfaces()
            .Where(i => !MarkerInterfaces.Contains(i) && i.Assembly == appAssembly);

        foreach (var iface in interfaces)
            services.Add(new ServiceDescriptor(
                iface,
                sp => sp.GetRequiredService(type),
                lifetime.Value));
    }

    private static void RegisterJobHandlers(IServiceCollection services, Type type)
    {
        var handlerInterfaces = type.GetInterfaces()
            .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IBackgroundJobHandler<>));

        foreach (var handlerInterface in handlerInterfaces) services.AddScoped(handlerInterface, type);
    }

    private static ServiceLifetime? ResolveLifetime(Type type)
    {
        if (typeof(IScopedService).IsAssignableFrom(type)) return ServiceLifetime.Scoped;
        if (typeof(ITransientService).IsAssignableFrom(type)) return ServiceLifetime.Transient;
        if (typeof(ISingletonService).IsAssignableFrom(type)) return ServiceLifetime.Singleton;
        return null;
    }
}