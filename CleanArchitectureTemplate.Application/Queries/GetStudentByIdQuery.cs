using CleanArchitectureTemplate.Application.Dtos;
using MediatR;

namespace CleanArchitectureTemplate.Application.Queries
{
    public class GetStudentByIdQuery : IRequest<StudentDto>
    {
        public Guid Id { get; set; }
    }
}