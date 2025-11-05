using CleanArchitectureTemplate.Application.Dtos;
using CleanArchitectureTemplate.Application.Queries;
using CleanArchitectureTemplate.Domain.Persistence;
using MediatR;

namespace CleanArchitectureTemplate.Application.Handlers.Classes
{
    public class GetClassByIdQueryHandler : IRequestHandler<GetClassByIdQuery, ClassDto>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetClassByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ClassDto> Handle(GetClassByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await unitOfWork.ClassesRepository.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
            {
                return null;
            }

            return new ClassDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Students = entity.Students?.Select(s => new StudentDto
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName
                }).ToList()
            };
        }
    }
}