using System;
using Application.Auth.DTOs;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Auth.Queries;

public class UserGetQuery:IQuery<PagedResult<List<GetUserDTO>>>
{
    public string? FullName { get; set; }
    public int? BirthYear { get; set; }
    public string? Email { get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
}
