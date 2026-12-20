using MediatR;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Auth.Commands.Refresh;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<AuthTokens?>;

public sealed class RefreshTokenCommandHandler(IAuthTokenService tokens)
    : IRequestHandler<RefreshTokenCommand, AuthTokens?>
{
    public Task<AuthTokens?> Handle(RefreshTokenCommand request, CancellationToken ct) =>
        tokens.RefreshAsync(request.RefreshToken, ct);
}