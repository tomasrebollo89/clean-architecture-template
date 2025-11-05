using CleanArchitectureTemplate.Domain.Persistence;
using CleanArchitectureTemplate.Domain.Persistence.Repositories;
using CleanArchitectureTemplate.Infrastructure.Persistence;
using CleanArchitectureTemplate.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureTemplate.Infrastructure
{
    public static class DependencyInjection
    {
        public static void ConfigurePersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IStudentsRepository, StudentsRepository>();
            services.AddScoped<IClassesRepository, ClassesRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
    }
}