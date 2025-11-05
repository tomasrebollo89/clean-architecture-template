using CleanArchitectureTemplate.Application.Dtos;
using CleanArchitectureTemplate.Application.Queries;
using CleanArchitectureTemplate.Domain.Persistence;
using MediatR;

namespace CleanArchitectureTemplate.Application.Handlers.Students
{
    public class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, IEnumerable<StudentDto>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetStudentsQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<StudentDto>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await unitOfWork.StudentsRepository.GetPagedAsync(request.PageSize, request.PageNumber, request.SearchTerm, cancellationToken);

            return students.Select(c => new StudentDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Classes = c.Classes?.Select(cl => new ClassDto
                {
                    Id = cl.Id,
                    Name = cl.Name
                }).ToList()
            });
        }
    }
}