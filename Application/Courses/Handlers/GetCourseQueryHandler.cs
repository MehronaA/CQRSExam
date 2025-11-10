using System;
using System.Runtime.CompilerServices;
using Application.Common.Results;
using Application.Courses.DTOs;
using Application.Courses.Mappers;
using Application.Courses.Queries;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Courses.Handlers;

public class GetCourseQueryHandler(ICourseRepository courseRepository)
: IQueryHandler<CourseGetQuery, PagedResult<List<CourseGetDTO>>>
{
    public async Task<PagedResult<List<CourseGetDTO>>> HandleAsync(CourseGetQuery command)
    {
        var courses = await courseRepository.GetItemsAsync();

        if (!string.IsNullOrWhiteSpace(command.Name))
            courses.Where(c => c.Name.Contains(command.Name, StringComparison.CurrentCultureIgnoreCase));
        if (command.MinPrice.HasValue)
            courses.Where(c => c.Price >= command.MinPrice);
        if (command.MaxPrice.HasValue)
            courses.Where(c => c.Price >= command.MaxPrice);
        if (command.IsActive.HasValue)
            courses.Where(c => c.IsActive == command.IsActive);
        var totalCount = courses.Count();
        var items = courses
        .Skip((command.Page - 1) * command.Size)
        .Take(command.Size)
        .ToList();
        var result=items.ToDto();
        return PagedResult<List<CourseGetDTO>>.Ok(result, command.Page, command.Size, totalCount);
    }
}
