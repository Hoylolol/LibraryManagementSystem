using Modules.Services;
using System.Data;
using System.Reflection;
using Modules.Interfaces;

using Microsoft.Extensions.DependencyInjection.Extensions;
using Modules.Intergrations;

namespace Presentation;

public static class Interface
{
    private static Assembly[] _assemblies = AppDomain.CurrentDomain.GetAssemblies();

    public static IServiceCollection AddAPIServices(this IServiceCollection services)
    {
        services.AddLogging(logging => logging.AddConsole());
        services.TryAddSingleton<IDbConnectionService, DbConnectionHandler>();
        services.TryAddSingleton<ICancellationTokenService, CancellationTokenService>();

        services.TryAddScoped(provider =>
        {
            var factory = provider.GetRequiredService<IDbConnectionService>();
            return factory.CreateConnection();
        });

        var Intergrations = _assemblies
        .SelectMany(a => a.GetTypes())
        .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Handler"));

        foreach (var handler in Intergrations)
        {
            // Assume convention: Interface name is "I" + class name without "Handler"
            var serviceInterface = handler.GetInterfaces()
                .FirstOrDefault(i => i.Name == "I" + handler.Name.Replace("Handler", "Service"));

            if (serviceInterface != null)
                services.TryAddScoped(serviceInterface, handler);
        }

        return services;
    }

    public static IEndpointRouteBuilder AddAPIEndpoints(this IEndpointRouteBuilder app)
    {
        var apiApp = app.MapGroup("api");

        var endpoints = _assemblies
        .SelectMany(a => a.GetTypes())
        .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Endpoint"));

        foreach (var endpoint in endpoints)
        {
            var registerMethod = endpoint.GetMethod("Register");

            if (registerMethod != null)
                registerMethod.Invoke(null, new object[] { apiApp });
        }

        return app;
    }
}