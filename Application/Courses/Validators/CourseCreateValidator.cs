using System;
using Application.Common.Validations;
using Application.Courses.Commands;
using Application.Interfaces;

namespace Application.Courses.Validators;

public class CourseCreateValidator : IValidator<CourseCreateCommand>
{
    public ValidationResult Validate(CourseCreateCommand instance)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.Name))
            result.AddError("Name is required");
        if (instance.Name.Trim().Length > 200)
            result.AddError("Name is too long");
        if (instance.Name.Trim().Length < 2)
            result.AddError("Name is too short");
        if (instance.Description.Trim().Length > 500)
            result.AddError("Description is too long");
        if (instance.Price < 0)
            result.AddError("Price cannot be negative");
    
        return result;
    }
}
