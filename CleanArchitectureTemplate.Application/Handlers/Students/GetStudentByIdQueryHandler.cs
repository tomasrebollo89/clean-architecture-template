using CleanArchitectureTemplate.Application.Dtos;
using CleanArchitectureTemplate.Application.Queries;
using CleanArchitectureTemplate.Domain.Persistence;
using MediatR;

namespace CleanArchitectureTemplate.Application.Handlers.Students
{
    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, StudentDto>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetStudentByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<StudentDto> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await unitOfWork.StudentsRepository.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
            {
                return null;
            }

            return new StudentDto
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Classes = entity.Classes?.Select(cl => new ClassDto
                {
                    Id = cl.Id,
                    Name = cl.Name
                }).ToList()
            };
        }
    }
}