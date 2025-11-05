using CleanArchitectureTemplate.Domain.Entities;

namespace CleanArchitectureTemplate.Domain.Persistence.Repositories;

public interface IStudentsRepository : IRepository<Student>
{
    Task<List<Student>> GetPagedAsync(int pageSize, int pageNumer, string searchTerm = null, CancellationToken cancellationToken = default);
}