using System;
using CleanArchitectureTemplate.Domain.Entities;
using CleanArchitectureTemplate.Domain.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Repositories
{
    public class ClassesRepository : Repository<Class>, IClassesRepository
    {
        public ClassesRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
        }

        public Task<List<Class>> GetPagedAsync(int pageSize, int pageNumer, string searchTerm = null, CancellationToken cancellationToken = default)
            => Entities
                .Include(x => x.Students)
                .Skip((pageNumer - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
    }
}