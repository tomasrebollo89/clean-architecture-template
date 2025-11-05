using CleanArchitectureTemplate.Domain.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Infrastructure.Persistence
{
    public abstract class Repository<T> : IRepository<T> where T : class
    {
        private ApplicationDbContext DbContext;
        protected DbSet<T> Entities;

        protected Repository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext;
            Entities = DbContext.Set<T>();
        }

        public void Insert(T entity)
            => Entities.Add(entity);

        public void Update(T entity)
            => Entities.Update(entity);

        public void Delete(T entity)
            => Entities.Remove(entity);
    }
}