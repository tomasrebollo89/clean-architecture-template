using CleanArchitectureTemplate.Application.Commands;
using CleanArchitectureTemplate.Application.Handlers.Validators;
using CleanArchitectureTemplate.Domain.Entities;
using CleanArchitectureTemplate.Domain.Persistence;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanArchitectureTemplate.Application.Handlers.Students
{
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, Guid>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILogger<CreateStudentCommandHandler> logger;

        public CreateStudentCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateStudentCommandHandler> logger)
        {
            this.unitOfWork = unitOfWork;
            this.logger = logger;
        }

        public async Task<Guid> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                request.Validate();

                var newStudent = new Student
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    BirthDate = request.BirthDate
                };

                unitOfWork.StudentsRepository.Insert(newStudent);

                await unitOfWork.SaveChangesAsync(cancellationToken);

                return newStudent.Id;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while creating a new student.");
                throw;
            }
            
        }
    }
}