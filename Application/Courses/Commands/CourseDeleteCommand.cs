using System;
using System.Text.Json.Serialization;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Courses.Commands;

public class CourseDeleteCommand(int id) :ICommand<Result<string>>
{

    public int Id { get; set; } = id;
}
