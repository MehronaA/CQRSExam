using System;
using Application.Common.Results;
using Application.Courses.Commands;
using Application.Courses.DTOs;
using Application.Courses.Queries;
using Application.Groups.Queries;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses")]
[Authorize(Roles ="Admin")]

public class CourseController(
ICommandHandler<CourseCreateCommand, Result<string>> createCommandHandler,
ICommandHandler<CourseDeleteCommand, Result<string>> deleteCommandHandler,
ICommandHandler<CourseUpdateCommand, Result<string>> updateCommandHandler,
IQueryHandler<CourseGetByIdQuery, Result<CourseGetDTO>> getByIdQueryHandler,
IQueryHandler<CourseGetQuery, PagedResult<List<CourseGetDTO>>> getQueryHandler
):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync([FromQuery] CourseGetQuery query)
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
        var query = new CourseGetByIdQuery(id);
        var result = await getByIdQueryHandler.HandleAsync(query);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
    [HttpPost]
    public async Task<IActionResult> CreateAsync(CourseCreateCommand command)
    {
        var result = await createCommandHandler.HandleAsync(command);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, CourseUpdateCommand command)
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
        var command = new CourseDeleteCommand(id);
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
