using System;
using Application.Common.Results;
using Application.Groups.DTOs;
using Application.Interfaces;

namespace Application.Groups.Queries;

public class GroupGetQuery:IQuery<PagedResult<List<GetGroupDTO>>>
{
    public int? CourseId { get; set; }
    public string? Name { get; set; }
    public DateOnly? StartAfter { get; set; }
    public DateOnly? FinishBefore { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
}
