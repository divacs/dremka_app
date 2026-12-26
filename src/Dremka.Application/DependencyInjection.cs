using System.Reflection;
using Dremka.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Dremka.Application;

public static class DependencyInjection
{
    private static readonly Type[] HandlerInterfaces = [typeof(ICommandHandler<,>), typeof(IQueryHandler<,>)];

    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddHandlersFrom(typeof(DependencyInjection).Assembly);

    /// <summary>Pronalazi sve handlere u assembly-ju i registruje ih pod njihovim interfejsom.</summary>
    public static IServiceCollection AddHandlersFrom(this IServiceCollection services, Assembly assembly)
    {
        var handlerTypes = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false });

        foreach (var handlerType in handlerTypes)
        {
            var contracts = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && HandlerInterfaces.Contains(i.GetGenericTypeDefinition()));

            foreach (var contract in contracts)
            {
                // Scoped: jedan primerak po HTTP zahtevu, isto kao DbContext koji dolazi u tasku 02.
                services.AddScoped(contract, handlerType);
            }
        }

        return services;
    }
}
