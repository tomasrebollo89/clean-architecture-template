using CleanArchitectureTemplate.Application.Dtos;
using CleanArchitectureTemplate.Application.Queries;
using CleanArchitectureTemplate.Domain.Persistence;
using MediatR;

namespace CleanArchitectureTemplate.Application.Handlers.Classes
{
    public class GetClassesQueryHandler : IRequestHandler<GetClassesQuery, IEnumerable<ClassDto>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetClassesQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        
        public async Task<IEnumerable<ClassDto>> Handle(GetClassesQuery request, CancellationToken cancellationToken)
        {
            var classes = await unitOfWork.ClassesRepository.GetPagedAsync(request.PageSize, request.PageNumber, request.SearchTerm, cancellationToken);

            return classes?.Select(c => new ClassDto
            {
                Id = c.Id,
                Name = c.Name,
                Students = c.Students?.Select(s => new StudentDto
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName
                }).ToList()
            });
        }
    }
}