using CleanArchitectureTemplate.Domain.Entities;

namespace CleanArchitectureTemplate.Domain.Persistence.Repositories;

public interface IClassesRepository : IRepository<Class>
{
    Task<List<Class>> GetPagedAsync(int pageSize, int pageNumer, string searchTerm = null, CancellationToken cancellationToken = default);
    Task<Class> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
