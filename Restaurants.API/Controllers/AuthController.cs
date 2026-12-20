using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Auth.Commands.Login;
using Restaurants.Application.Auth.Commands.Logout;
using Restaurants.Application.Auth.Commands.Refresh;
using Restaurants.Application.Auth.Commands.Register;
using Restaurants.Domain.Repositories;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/identity")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand command)
    {
        var result = await mediator.Send(command);
        if (result.Succeeded)
            return NoContent();

        foreach (var e in result.Errors)
            ModelState.AddModelError(e.Code, e.Description);

        return ValidationProblem(ModelState);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthTokens>> Login(LoginCommand command)
    {
        var tokens = await mediator.Send(command);
        return tokens is null ? Unauthorized() : Ok(tokens);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthTokens>> Refresh(RefreshTokenCommand command)
    {
        var tokens = await mediator.Send(command);
        return tokens is null ? Unauthorized() : Ok(tokens);
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutCommand command)
    {
        await mediator.Send(command);
        return NoContent();
    }
}