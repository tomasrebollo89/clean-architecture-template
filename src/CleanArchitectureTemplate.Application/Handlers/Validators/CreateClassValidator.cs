using CleanArchitectureTemplate.Application.Commands;

namespace CleanArchitectureTemplate.Application.Handlers.Validators
{
    public static class CreateClassValidator
    {
        public static void Validate(this CreateClassCommand request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new ArgumentException("Class name cannot be empty.");
            }
        }
    }
}