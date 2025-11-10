using System;
using System.Runtime.InteropServices;
using Application.Common.Results;
using Application.Groups.Commands;
using Application.Groups.Mappers;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Groups.Handlers;

public class CreateGroupCommandHandler(IGroupRepository groupRepository,
ICourseRepository courseRepository,
IValidator<GroupCreateCommand> validator,
IUnitOfWork unitOfWork) : ICommandHandler<GroupCreateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(GroupCreateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            var error = string.Join(";", validationResult.Errors.Select(e => e));
            return Result<string>.Fail(error, ErrorType.Validation);
        }
        var course = await courseRepository.GetItemByIdAsync(command.CourseId);
        if (course == null)
            return Result<string>.Fail("Course not found", ErrorType.NotFound);
        
        var group = command.ToEntity();
        await groupRepository.CreateItemAsync(group);
        await unitOfWork.SaveChangesAsync();
        return Result<string>.Ok("Group created!");
    }
}
