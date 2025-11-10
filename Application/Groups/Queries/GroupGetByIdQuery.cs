using System;
using Application.Common.Results;
using Application.Groups.DTOs;
using Application.Interfaces;

namespace Application.Groups.Queries;

public class GroupGetByIdQuery(int id):IQuery<Result<GetGroupDTO>>
{
    
    public int Id { get; set; } = id;
}
