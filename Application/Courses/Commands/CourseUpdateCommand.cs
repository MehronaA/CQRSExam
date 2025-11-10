using System;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Courses.Commands;

public class CourseUpdateCommand:ICommand<Result<string>>
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }

}

