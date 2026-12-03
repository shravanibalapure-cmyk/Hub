using Hub.Application.Common;
using Hub.Domain.Users;
using Hub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Hub")
            ?? throw new InvalidOperationException("Connection string 'Hub' is not configured.");

        services.AddDbContext<HubDbContext>(options => options
            .UseSqlite(connectionString, sqlite => sqlite.MigrationsAssembly(typeof(HubDbContext).Assembly.FullName))
            .AddInterceptors(new SqlitePragmaInterceptor()));
        services.AddScoped<IHubDbContext>(sp => sp.GetRequiredService<HubDbContext>());

        // Identity core only (UserManager + password hashing); JWT replaces cookie sign-in.
        services.AddIdentityCore<User>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 10;
                o.Password.RequireDigit = false;
                o.Password.RequireLowercase = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<HubDbContext>();

        return services;
    }
}
