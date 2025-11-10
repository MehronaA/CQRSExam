using System;
using Domain.Entities;
namespace Domain.Interfaces;

public interface IGroupRepository
{
    Task<List<Group>> GetItemsAsync();
    Task<Group?> GetItemByIdAsync(int id);
    Task CreateItemAsync(Group group);
    Task UpdateItemAsync(Group group);
    Task DeleteItemAsync(Group group);
}
