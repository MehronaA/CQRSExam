using System;
using Application.Common.Results;
using Application.Groups.Commands;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Groups.Handlers;

public class DeleteGroupCommandHandler(IGroupRepository groupRepository,
IUnitOfWork unitOfWork) : ICommandHandler<GroupDeleteCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(GroupDeleteCommand command)
    {
        var group = await groupRepository.GetItemByIdAsync(command.Id);
        if (group == null)
            return Result<string>.Fail("Group not found", ErrorType.NotFound);
        if (group.IsActive)
            return Result<string>.Fail("Cannot delete active group ");
        await groupRepository.DeleteItemAsync(group);
        await unitOfWork.SaveChangesAsync();
        return Result<string>.Ok("Group Deleted!");
    }
}
