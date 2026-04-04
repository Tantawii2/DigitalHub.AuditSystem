using DigitalHub.AuditSystem.Application.Abstractions.Background;
using DigitalHub.AuditSystem.Application.Abstractions.Persistence;
using DigitalHub.AuditSystem.Infrastructure.Data;
using DigitalHub.AuditSystem.Infrastructure.Persistence;
using DigitalHub.AuditSystem.Infrastructure.Persistence.Background;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Infrastructure
{
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddSingleton<IAuditQueue, InMemoryAuditQueue>();
        services.AddHostedService<AuditBackgroundService>();

        return services;
    }
}

}
