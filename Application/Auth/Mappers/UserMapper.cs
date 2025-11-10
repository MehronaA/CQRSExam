using System;
using Application.Auth.Commands;
using Application.Auth.DTOs;
using Domain.Entities;
using Domain.Enums;

namespace Application.Auth.Mappers;

public static class UserMapper
{
    public static User ToEntity(this RegisterCommand command, string passwordHash)
    {
        return new User()
        {
            Email = command.Email,
            Role = Role.User,
            PasswordHash = passwordHash,
        };
    }
    public static List<GetUserDTO> ToDto(this List<User> users)
    {
        return users.Select(u => new GetUserDTO
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role,
            BirthDate = u.BirthDate
        }).ToList();
    }
}

