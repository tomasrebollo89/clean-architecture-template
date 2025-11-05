namespace CleanArchitectureTemplate.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly BirthDate { get; set; }
        public virtual ICollection<Class> Classes { get; set; }
    }
}
