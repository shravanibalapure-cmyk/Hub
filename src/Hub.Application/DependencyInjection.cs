using Hub.Application.Auth;
using Hub.Application.Collaboration;
using Hub.Application.FollowThrough;
using Hub.Application.Incidents;
using Hub.Application.Insights;
using Hub.Application.Services;
using Hub.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Hub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<ServiceCatalogService>();
        services.AddScoped<IncidentsService>();
        services.AddScoped<CollaborationService>();
        services.AddScoped<FollowThroughService>();
        services.AddScoped<InsightsService>();
        return services;
    }
}
