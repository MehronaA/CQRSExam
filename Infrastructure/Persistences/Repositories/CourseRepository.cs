using System;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistences.Repositories;

public class CourseRepository(ApplicationDbContext context) : ICourseRepository
{
    public async Task CreateItemAsync(Course course)
    {
        await context.Courses.AddAsync(course);
    }

    public Task DeleteItemAsync(Course course)
    {
        context.Courses.Remove(course);
        return Task.CompletedTask;
    }

    public async Task<Course?> GetItemByIdAsync(int id)
    {
        return await context.Courses.FindAsync(id);
    }

    public async Task<List<Course>> GetItemsAsync()
    {
        return await context.Courses.ToListAsync();
    }

    public Task UpdateItemAsync(Course course)
    {
        context.Courses.Update(course);
        return Task.CompletedTask;

    }
}
