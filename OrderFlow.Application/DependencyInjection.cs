using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Application.Common.Behaviors;

namespace OrderFlow.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(assembly);
                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
            services.AddValidatorsFromAssembly(assembly);
            services.AddMemoryCache();
            return services;
        }
    }
}
