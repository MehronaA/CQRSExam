using System;
using Application.Common.Results;
using Application.Groups.Commands;
using Application.Groups.DTOs;
using Application.Groups.Queries;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/groups")]
[Authorize(Roles ="Admin")]
public class GroupController(
ICommandHandler<GroupCreateCommand, Result<string>> createCommandHandler,
ICommandHandler<GroupDeleteCommand, Result<string>> deleteCommandHandler,
ICommandHandler<GroupUpdateCommand, Result<string>> updateCommandHandler,
IQueryHandler<GroupGetByIdQuery, Result<GetGroupDTO>> getByIdQueryHandler,
IQueryHandler<GroupGetQuery, PagedResult<List<GetGroupDTO>>> getQueryHandler
):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync([FromQuery] GroupGetQuery query)
    {
        var result = await getQueryHandler.HandleAsync(query);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var query = new GroupGetByIdQuery(id);
        var result = await getByIdQueryHandler.HandleAsync(query);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
    [HttpPost]
    public async Task<IActionResult> CreateAsync(GroupCreateCommand command)
    {
        var result = await createCommandHandler.HandleAsync(command);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, GroupUpdateCommand command)
    {
        command.Id = id;
        var result = await updateCommandHandler.HandleAsync(command);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var command = new GroupDeleteCommand(id);
        var result = await deleteCommandHandler.HandleAsync(command);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
    private IActionResult HandleError<T>(Result<T> result) 
    {
        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(new { error = result.Message }),
            ErrorType.Validation => BadRequest(new { error = result.Message }),
            ErrorType.Conflict => Conflict(new { error = result.Message }),
            ErrorType.Internal => StatusCode(500, new { error = result.Message }),
            _ => StatusCode(500, new { error = result.Message ?? "Unhandled error" })
        };
    }

}

