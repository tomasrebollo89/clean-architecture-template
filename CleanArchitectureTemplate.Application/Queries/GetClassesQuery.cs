using CleanArchitectureTemplate.Application.Dtos;
using MediatR;

namespace CleanArchitectureTemplate.Application.Queries
{
    public record GetClassesQuery : IRequest<List<ClassDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
    }
}