using System;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Groups.Commands;

public class GroupUpdateCommand:ICommand<Result<string>>
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CourseId { get; set; }
    public int RequiredStudents { get; set; }
    public bool IsActive { get; set; }
    public DateOnly StartedAt { get; set; }
    public DateOnly FinishedAt { get; set; }

}
