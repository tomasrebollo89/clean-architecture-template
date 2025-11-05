using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureTemplate.Application
{
    public static class DependencyInjection
    {
        public static void ConfigureApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg => 
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        }
    }
}

