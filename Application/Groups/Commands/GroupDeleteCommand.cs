using System;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Groups.Commands;

public class GroupDeleteCommand(int id):ICommand<Result<string>>
{
    
    public int Id { get; set; } = id;
}
