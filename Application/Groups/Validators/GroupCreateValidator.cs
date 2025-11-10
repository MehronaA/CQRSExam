using System;
using Application.Common.Validations;
using Application.Groups.Commands;
using Application.Interfaces;

namespace Application.Groups.Validators;

public class GroupCreateValidator : IValidator<GroupCreateCommand>
{
    public ValidationResult Validate(GroupCreateCommand instance)
    {
        var validationResult = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.Name))
            validationResult.AddError("Name is required.");
        if (instance.RequiredStudents < 5)
            validationResult.AddError("Not enough students in group.");
        if (instance.StartedAt == DateOnly.MinValue || instance.FinishedAt == DateOnly.MinValue)
            validationResult.AddError("Wrong date.");
        if (instance.StartedAt >= instance.FinishedAt)
            validationResult.AddError("Wrong start date or finish date.");
        return validationResult;
    }
}
