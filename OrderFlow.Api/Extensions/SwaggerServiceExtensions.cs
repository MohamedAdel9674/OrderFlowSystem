using Microsoft.OpenApi.Models;

namespace OrderFlow.Api.Extensions
{
    public static class SwaggerServiceExtensions
    {
        public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Order Flow API",
                    Version = "v1",
                    Description = "API for Order Flow System"
                });
            });
            return services;
        }
    }
}
