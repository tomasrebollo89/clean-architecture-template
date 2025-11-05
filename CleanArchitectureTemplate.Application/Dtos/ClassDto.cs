namespace CleanArchitectureTemplate.Application.Dtos
{
    public record ClassDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public virtual List<StudentDto> Students { get; set; }
    }
}