using System;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Groups.Commands;

public class GroupCreateCommand:ICommand<Result<string>>
{
    public string Name { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public int RequiredStudents { get; set; }
    public bool IsActive { get; set; }
    public DateOnly StartedAt { get; set; }
    public DateOnly FinishedAt { get; set; }
}
