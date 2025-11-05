using CleanArchitectureTemplate.Application.Commands;

namespace CleanArchitectureTemplate.Application.Handlers.Validators
{
    public static class CreateStudentValidator
    {
        public static void Validate(this CreateStudentCommand request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName))
            {
                throw new ArgumentException("Student first name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(request.LastName))
            {
                throw new ArgumentException("Student last name cannot be empty.");
            }

            if (request.BirthDate >= DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new ArgumentException("Student birth date must be in the past.");
            }
        }
    }
}