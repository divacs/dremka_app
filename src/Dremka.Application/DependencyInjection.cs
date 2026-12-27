using Microsoft.Extensions.DependencyInjection;

namespace Dremka.Application;

public static class DependencyInjection
{
    /// <summary>Svaka funkcija ovde dodaje jedan red, npr. <c>services.AddSleepFeature()</c>.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services) => services;
}
