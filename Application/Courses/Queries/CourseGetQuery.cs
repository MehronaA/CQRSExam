using System;
using Application.Common.Results;
using Application.Courses.DTOs;
using Application.Interfaces;

namespace Application.Courses.Queries;

public class CourseGetQuery:IQuery<PagedResult<List<CourseGetDTO>>>
{
    public string? Name { get; set; } 
    public decimal? MaxPrice { get; set; }
    public decimal? MinPrice { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
}
