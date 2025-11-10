using System;
using Application.Groups.Commands;
using Application.Groups.DTOs;
using Domain.Entities;

namespace Application.Groups.Mappers;

public static class GroupMappers
{
    public static Group ToEntity(this GroupCreateCommand command)
    {
        return new Group
        {
            Name = command.Name,
            CourseId = command.CourseId,
            RequiredStudents = command.RequiredStudents,
            IsActive = command.IsActive,
            StartedAt = command.StartedAt,
            FinishedAt = command.FinishedAt
        };
    }

    public static GetGroupDTO ToDto(this Group group)
    {
        return new GetGroupDTO
        {
            Id = group.Id,
            Name = group.Name,
            CourseId = group.CourseId,
            IsActive = group.IsActive,
            RequiredStudents = group.RequiredStudents,
            StartedAt = group.StartedAt,
            FinishedAt = group.FinishedAt
        };
    }
    public static List<GetGroupDTO> ToDto(this List<Group> groups)
    {
        return groups.Select(g => new GetGroupDTO
        {
            Id = g.Id,
            Name = g.Name,
            RequiredStudents = g.RequiredStudents,
            IsActive = g.IsActive,
            StartedAt = g.StartedAt,
            FinishedAt = g.FinishedAt
        }).ToList();
    }

    public static void MapFrom(this GroupUpdateCommand command, Group group)
    {
        group.Name = command.Name;
        group.CourseId = command.CourseId;
        group.RequiredStudents = command.RequiredStudents;
        group.IsActive = command.IsActive;
        group.StartedAt = command.StartedAt;
    }

   

}
