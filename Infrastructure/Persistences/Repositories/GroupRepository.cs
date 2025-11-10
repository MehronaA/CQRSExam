using System;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistences.Repositories;

public class GroupRepository(ApplicationDbContext context) : IGroupRepository
{
    public async Task CreateItemAsync(Group group)
    {
        await context.Groups.AddAsync(group);
    }

    public Task DeleteItemAsync(Group group)
    {
        context.Groups.Remove(group);
        return Task.CompletedTask;
    }

    public async Task<Group?> GetItemByIdAsync(int id)
    {
        return await context.Groups.FindAsync(id);

    }

    public async Task<List<Group>> GetItemsAsync()
    {
        return await context.Groups.ToListAsync();
    }

    public Task UpdateItemAsync(Group group)
    {
        context.Groups.Update(group);
        return Task.CompletedTask;
    }
}
