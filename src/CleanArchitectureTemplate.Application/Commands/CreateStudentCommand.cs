using MediatR;

namespace CleanArchitectureTemplate.Application.Commands
{
    public record CreateStudentCommand : IRequest<Guid>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly BirthDate { get; set; }
    }
}