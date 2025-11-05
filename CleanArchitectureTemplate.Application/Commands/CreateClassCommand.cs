using MediatR;

namespace CleanArchitectureTemplate.Application.Commands
{
    public record CreateClassCommand : IRequest<Guid>
    {
        public string Name { get; set; }
    }
}