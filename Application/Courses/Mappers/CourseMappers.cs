using System;
using System.Runtime.CompilerServices;
using Application.Auth.Commands;
using Application.Courses.Commands;
using Application.Courses.DTOs;
using Domain.Entities;

namespace Application.Courses.Mappers;

public static class CourseMappers
{
    public static Course ToEntity(this CourseCreateCommand command)
    {
        return new Course
        {
            Name = command.Name,
            Description = command.Description,
            IsActive = command.IsActive,
            Price = command.Price
        };
    }

    public static List<CourseGetDTO> ToDto(this List<Course> courses)
    {
        return courses.Select(s => new CourseGetDTO
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            Price = s.Price,
            IsActive = s.IsActive
        }).ToList();
    }

    public static void MapFrom(this CourseUpdateCommand command, Course course)
    {
        course.Name = command.Name;
        course.Description = command.Description;
        course.Price = command.Price;
        course.IsActive = command.IsActive;
    }

    public static CourseGetDTO ToDto(this Course course)
    {
        return new CourseGetDTO
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
            Price = course.Price,
            IsActive = course.IsActive
        };
    }

}
