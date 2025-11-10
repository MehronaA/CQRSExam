using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistences.EntityConfigurations;

public class CourseConfigurations : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
        .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
        .HasMaxLength(200)
        .IsRequired();

        builder.Property(c => c.Description)
        .HasMaxLength(500);

        builder.Property(c => c.Name)
        .HasMaxLength(200);

        builder.Property(c => c.Price)
        .IsRequired();

        

        
    }
}
