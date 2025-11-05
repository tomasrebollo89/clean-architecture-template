using CleanArchitectureTemplate.Application.Dtos;
using MediatR;

namespace CleanArchitectureTemplate.Application.Queries
{
    public record GetClassByIdQuery : IRequest<ClassDto>
    {
        public Guid Id { get; set; }
    }
}