using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Auth.Commands.Register;

public sealed record RegisterCommand(string Email, string Password) : IRequest<IdentityResult>;

public sealed class RegisterCommandHandler(UserManager<User> userManager)
    : IRequestHandler<RegisterCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(RegisterCommand request, CancellationToken ct)
    {
        var user = new User { UserName = request.Email, Email = request.Email };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return result;

        return await userManager.AddToRoleAsync(user, UserRoles.User);
    }
}

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}