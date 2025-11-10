using System;
using Application.Common.Results;
using Application.Courses.Commands;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Courses.Handlers;

public class DeleteCourseCommandHandler(ICourseRepository courseRepository, IUnitOfWork unitOfWork,IGroupRepository groupRepository)
: ICommandHandler<CourseDeleteCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(CourseDeleteCommand command)
    {
        var course = await courseRepository.GetItemByIdAsync(command.Id);
        if (course == null)
            return Result<string>.Fail("Course not found");
        var group = await groupRepository.GetItemByIdAsync(command.Id);
        if (group != null && group.IsActive)
            return Result<string>.Fail("Course have active group!");
        await courseRepository.DeleteItemAsync(course);
        await unitOfWork.SaveChangesAsync();

        return Result<string>.Ok("Course deleted!");
    }
}
