using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Application.Abstractions.Caching;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Infrastructure.BackgroundJobs;
using OrderFlow.Infrastructure.Caching;
using OrderFlow.Infrastructure.Data;
namespace OrderFlow.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<OrderFlowDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<OrderFlowDbContext>());
            services.AddSingleton<ICacheService, RedisCacheService>();
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("Redis");
            });
            var sqlConnection = configuration.GetConnectionString("DefaultConnection")
                 ?? throw new InvalidOperationException("SQL Connection string is missing in appsettings.json.");

            var redisConnection = configuration.GetConnectionString("Redis")
                 ?? throw new InvalidOperationException("Redis Connection string is missing in appsettings.json.");

            services.AddHealthChecks()
                .AddSqlServer(connectionString: sqlConnection, name: "SQL Server")
                .AddRedis(redisConnectionString: redisConnection, name: "Redis");
            services.AddHostedService<OrderProcessingBackgroundService>();
            return services;
        }
    }
}
