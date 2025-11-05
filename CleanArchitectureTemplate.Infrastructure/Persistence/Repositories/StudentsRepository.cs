using CleanArchitectureTemplate.Domain.Entities;
using CleanArchitectureTemplate.Domain.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Repositories
{
    public class StudentsRepository : Repository<Student>, IStudentsRepository
    {
        public StudentsRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
        }

        public Task<List<Student>> GetPagedAsync(int pageSize, int pageNumer, string searchTerm = null, CancellationToken cancellationToken = default)
            => Entities
                .Include(x => x.Classes)
                .Skip((pageNumer - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
    }
}