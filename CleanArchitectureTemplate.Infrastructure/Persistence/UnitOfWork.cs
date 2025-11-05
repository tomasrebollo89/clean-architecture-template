using CleanArchitectureTemplate.Domain.Persistence;
using CleanArchitectureTemplate.Domain.Persistence.Repositories;
using CleanArchitectureTemplate.Infrastructure.Persistence.Repositories;

namespace CleanArchitectureTemplate.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext applicationDbContext;

        public IStudentsRepository StudentsRepository => new StudentsRepository(applicationDbContext);

        public IClassesRepository ClassesRepository => new ClassesRepository(applicationDbContext);

        public UnitOfWork(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;   
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
            => await applicationDbContext.SaveChangesAsync(cancellationToken);
        
    }
}