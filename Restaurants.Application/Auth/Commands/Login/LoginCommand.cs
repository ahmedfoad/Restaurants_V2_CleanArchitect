using MediatR;
using Microsoft.AspNetCore.Identity;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthTokens?>;

public sealed class LoginCommandHandler(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    IAuthTokenService tokens) : IRequestHandler<LoginCommand, AuthTokens?>
{
    public async Task<AuthTokens?> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return null;

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        return result.Succeeded ? await tokens.IssueAsync(user, ct) : null;
    }
}