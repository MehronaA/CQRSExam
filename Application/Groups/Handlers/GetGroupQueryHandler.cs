using System;
using Application.Common.Results;
using Application.Groups.DTOs;
using Application.Groups.Mappers;
using Application.Groups.Queries;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Groups.Handlers;

public class GetGroupQueryHandler(IGroupRepository groupRepository) : IQueryHandler<GroupGetQuery, PagedResult<List<GetGroupDTO>>>
{
    public async Task<PagedResult<List<GetGroupDTO>>> HandleAsync(GroupGetQuery query)
    {
        var groups = await groupRepository.GetItemsAsync();

        if (query.CourseId.HasValue)
            groups.Where(g => g.CourseId == query.CourseId);
        if (!string.IsNullOrWhiteSpace(query.Name))
            groups.Where(g => g.Name.Contains(query.Name, StringComparison.CurrentCultureIgnoreCase));
        if (query.IsActive.HasValue)
            groups.Where(g => g.IsActive == query.IsActive);
        if (query.StartAfter.HasValue)
            groups.Where(g => g.StartedAt >= query.StartAfter);
        if (query.FinishBefore.HasValue)
            groups.Where(g => g.FinishedAt <= query.FinishBefore);

        var totalCount = groups.Count();
        var items = groups
        .Skip((query.Page - 1) * query.Size)
        .Take(query.Size)
        .ToList().ToDto();
        return PagedResult<List<GetGroupDTO>>.Ok(items, query.Page, query.Size, totalCount);
        
        
    }
}
