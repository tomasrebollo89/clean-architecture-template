using CleanArchitectureTemplate.Application.Commands;
using CleanArchitectureTemplate.Application.Handlers.Validators;
using CleanArchitectureTemplate.Domain.Entities;
using CleanArchitectureTemplate.Domain.Persistence;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanArchitectureTemplate.Application.Handlers.Classes
{
    public class CreateClassCommandHandler : IRequestHandler<CreateClassCommand, Guid>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILogger<CreateClassCommandHandler> logger;

        public CreateClassCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateClassCommandHandler> logger)
        {
            this.unitOfWork = unitOfWork;
            this.logger = logger;
        }
        public async Task<Guid> Handle(CreateClassCommand request, CancellationToken cancellationToken)
        {
            try
            {
                request.Validate();

                var newClass = new Class
                {
                    Name = request.Name
                };

                unitOfWork.ClassesRepository.Insert(newClass);

                await unitOfWork.SaveChangesAsync(cancellationToken);

                return newClass.Id;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while creating a new class.");
                throw;
            }
            
        }
    }
}