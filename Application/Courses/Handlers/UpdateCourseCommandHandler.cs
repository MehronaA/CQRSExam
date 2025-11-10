using System;
using Application.Common.Results;
using Application.Common.Validations;
using Application.Courses.Commands;
using Application.Courses.Mappers;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Courses.Handlers;

public class UpdateCourseCommandHandler(ICourseRepository courseRepository,
IUnitOfWork unitOfWork,
IValidator<CourseUpdateCommand> validator)
: ICommandHandler<CourseUpdateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(CourseUpdateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return Result<string>.Fail(string.Join(";", validationResult.Errors.Select(s => s)), ErrorType.Validation);
        }
        var course = await courseRepository.GetItemByIdAsync(command.Id);
        if (course == null)
            return Result<string>.Fail("Course not found", ErrorType.NotFound);

        command.MapFrom(course);

        await courseRepository.UpdateItemAsync(course);
        await unitOfWork.SaveChangesAsync();
        return Result<string>.Ok("Course updated!");
        

    }
}
