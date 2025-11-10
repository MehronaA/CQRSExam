using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistences.EntityConfigurations;

public class GroupConfigurations : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.ToTable("Groups");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id)
        .ValueGeneratedOnAdd();

        builder.Property(g => g.Name)
        .HasMaxLength(200);

        builder.Property(g => g.RequiredStudents)
        .IsRequired();

        builder.Property(g => g.StartedAt)
        .IsRequired();

        builder.Property(g => g.FinishedAt)
        .IsRequired();
        
    }
}
