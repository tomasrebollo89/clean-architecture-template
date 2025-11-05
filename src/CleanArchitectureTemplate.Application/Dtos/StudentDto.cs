namespace CleanArchitectureTemplate.Application.Dtos
{
    public record StudentDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly BirthDate { get; set; }
        public virtual List<ClassDto> Classes { get; set; }
    }
}