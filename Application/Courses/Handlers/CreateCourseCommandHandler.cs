using System;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using Application.Common.Results;
using Application.Courses.Commands;
using Application.Courses.Mappers;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Courses.Handlers;

public class CreateCourseCommandHandler(ICourseRepository courseRepository,
IUnitOfWork unitOfWork,
IValidator<CourseCreateCommand> validator) : ICommandHandler<CourseCreateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(CourseCreateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            var error = string.Join(";", validationResult.Errors.Select(e => e));
            return Result<string>.Fail(error, ErrorType.Validation);
        }
        var course = command.ToEntity();

        await courseRepository.CreateItemAsync(course);
        await unitOfWork.SaveChangesAsync();
        return Result<string>.Ok("Course created successfulley");
        
    }
}
