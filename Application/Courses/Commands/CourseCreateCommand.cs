using System;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Courses.Commands;

public class CourseCreateCommand:ICommand<Result<string>>
{
    public string Name { get; set; }= string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}
