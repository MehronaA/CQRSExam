using System;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json.Serialization;
using Application.Common.Results;
using Application.Courses.DTOs;
using Application.Interfaces;

namespace Application.Courses.Queries;

public class CourseGetByIdQuery(int id):IQuery<Result<CourseGetDTO>>
{
    public int Id { get; set; } = id;
}
