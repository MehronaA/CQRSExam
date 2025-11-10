using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistences;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):DbContext(options)
{
    public DbSet<Group> Groups { get; set; }
    public DbSet<Course>Courses { get; set; }
    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.Entity<Group>()
        .HasOne(g => g.Course)
        .WithMany(c => c.Groups)
        .HasForeignKey(g => g.CourseId);
        base.OnModelCreating(modelBuilder);
    }
}
