using CleanArchitectureTemplate.Application.Dtos;
using MediatR;

namespace CleanArchitectureTemplate.Application.Queries
{
    public class GetStudentsQuery: IRequest<List<StudentDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
    }
}