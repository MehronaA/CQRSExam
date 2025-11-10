using System;
using Domain.Entities;

namespace Domain.Interfaces;

public interface ICourseRepository
{
    Task<List<Course>> GetItemsAsync();
    Task<Course?> GetItemByIdAsync(int id);
    Task CreateItemAsync(Course course);
    Task UpdateItemAsync(Course course);
    Task DeleteItemAsync(Course course);

}
