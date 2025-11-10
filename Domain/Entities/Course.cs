using System;

namespace Domain.Entities;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }

    public List<Group> Groups { get; set; } = [];
}
