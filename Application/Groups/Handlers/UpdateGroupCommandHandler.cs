using System;
using Application.Common.Results;
using Application.Groups.Commands;
using Application.Groups.Mappers;
using Application.Interfaces;
using Domain.Interfaces;
using Microsoft.VisualBasic;

namespace Application.Groups.Handlers;

public class UpdateGroupCommandHandler(IGroupRepository groupRepository,
IUnitOfWork unitOfWork,
ICourseRepository courseRepository,
IValidator<GroupUpdateCommand> validator) : ICommandHandler<GroupUpdateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(GroupUpdateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return Result<string>.Fail(string.Join(";", validationResult.Errors.Select(s => s)), ErrorType.Validation);
        }
        var course = await courseRepository.GetItemByIdAsync(command.CourseId);
        if (course == null)
            return Result<string>.Fail("Course not found");
        var group = await groupRepository.GetItemByIdAsync(command.Id);
        if (group == null)
            return Result<string>.Fail("Group not found");
        command.MapFrom(group);
        await groupRepository.UpdateItemAsync(group);
        await unitOfWork.SaveChangesAsync();
        return Result<string>.Ok("Group updated!");
    }
}
