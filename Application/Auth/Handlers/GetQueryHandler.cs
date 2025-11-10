using System;
using Application.Auth.DTOs;
using Application.Auth.Mappers;
using Application.Auth.Queries;
using Application.Common.Results;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Auth.Handlers;

public class GetQueryHandler(IUserRepository userRepository) 
: IQueryHandler<UserGetQuery, PagedResult<List<GetUserDTO>>>
{
    public async Task<PagedResult<List<GetUserDTO>>> HandleAsync(UserGetQuery command)
    {
        var users = await userRepository.GetItemsAsync();

        if (!string.IsNullOrWhiteSpace(command.FullName))
            users.Where(u => u.FullName.ToLower().Contains(command.FullName.ToLower()));
        if (!string.IsNullOrWhiteSpace(command.Email))
            users.Where(u => u.Email.ToLower().Contains(command.Email.ToLower()));
        if (command.BirthYear != null)
            users.Where(u => u.BirthDate.Year == command.BirthYear);

        var totalCount = users.Count();

        var items = users
        .Skip((command.Page - 1) * command.Size)
        .Take(command.Size).ToList().ToDto();

        return PagedResult<List<GetUserDTO>>.Ok(items, command.Page, command.Size, totalCount);
    }
}
