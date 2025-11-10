using System;
using Application.Auth.Commands;
using Application.Auth.DTOs;
using Application.Auth.Queries;
using Application.Common.Results;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/user")]
public class UserController(
ICommandHandler<LoginCommand, Result<string>> logingCommandHandler,
IQueryHandler<UserGetQuery,PagedResult<List<GetUserDTO>>> getQueryHandler,
 ICommandHandler<RegisterCommand, Result<string>> registerCommandHandler
) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(LoginCommand command)
    {
        var result = await logingCommandHandler.HandleAsync(command);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }
    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync(RegisterCommand command)
    {
        var result = await registerCommandHandler.HandleAsync(command);

        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Message);
    }
    [Authorize(Roles ="Admin")]

    [HttpGet]
    public async Task<IActionResult> GetItemsAsync([FromQuery] UserGetQuery query)
    {
        var result = await getQueryHandler.HandleAsync(query);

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
