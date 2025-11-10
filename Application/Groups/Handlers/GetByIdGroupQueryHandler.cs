using System;
using Application.Common.Results;
using Application.Groups.DTOs;
using Application.Groups.Mappers;
using Application.Groups.Queries;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Groups.Handlers;

public class GetByIdGroupQueryHandler(IGroupRepository groupRepository) : IQueryHandler<GroupGetByIdQuery, Result<GetGroupDTO>>
{
    public async Task<Result<GetGroupDTO>> HandleAsync(GroupGetByIdQuery query)
    {
        var group = await groupRepository.GetItemByIdAsync(query.Id);
        if (group == null)
            return Result<GetGroupDTO>.Fail("GRoup nit found", ErrorType.NotFound);

        var groupsToReturn = group.ToDto();

        return Result<GetGroupDTO>.Ok(groupsToReturn);

    }
}
