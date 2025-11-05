using CleanArchitectureTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Configurations;

public class StudentsConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(e => e.FirstName).IsRequired();
        
        builder.Property(e => e.LastName).IsRequired();
        
        builder.Property(e => e.BirthDate).IsRequired();
        
        builder.HasMany(t => t.Classes)
            .WithMany(t => t.Students);
    }
}