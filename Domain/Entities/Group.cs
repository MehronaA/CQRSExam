using System;

namespace Domain.Entities;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CourseId { get; set; }
    public int RequiredStudents { get; set; }
    public bool IsActive { get; set; }
    public DateOnly StartedAt { get; set; }
    public DateOnly FinishedAt { get; set; }

    public Course? Course { get; set; }

}
