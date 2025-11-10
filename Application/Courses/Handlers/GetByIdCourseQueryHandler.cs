using System;
using Application.Common.Results;
using Application.Courses.DTOs;
using Application.Courses.Mappers;
using Application.Courses.Queries;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Courses.Handlers;

public class GetByIdCourseQueryHandler(ICourseRepository courseRepository) : IQueryHandler<CourseGetByIdQuery, Result<CourseGetDTO>>
{
    public async Task<Result<CourseGetDTO>> HandleAsync(CourseGetByIdQuery query)
    {
        var course = await courseRepository.GetItemByIdAsync(query.Id);
        if (course == null)
            return Result<CourseGetDTO>.Fail("Course not found", ErrorType.NotFound);

        var map = course.ToDto();
        return Result<CourseGetDTO>.Ok(map);
    }
}
