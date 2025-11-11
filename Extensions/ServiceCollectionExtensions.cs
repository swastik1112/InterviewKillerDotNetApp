using Microsoft.Extensions.DependencyInjection;
using InterviewKillerDotNetApp.Services;

namespace InterviewKillerDotNetApp.Extensions;

// Extension Method → Clean DI registration
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddSingleton<FileService>();      // One instance forever
        services.AddScoped<IUnitOfWork, UnitOfWork>(); // New per scope
        return services;
    }
}