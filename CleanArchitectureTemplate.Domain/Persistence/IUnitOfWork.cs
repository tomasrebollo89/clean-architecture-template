using CleanArchitectureTemplate.Domain.Persistence.Repositories;

namespace CleanArchitectureTemplate.Domain.Persistence;

public interface IUnitOfWork
{
    IStudentsRepository StudentsRepository { get; }
    IClassesRepository ClassesRepository { get; }
    Task SaveChangesAsync(CancellationToken cancellationToken);
}