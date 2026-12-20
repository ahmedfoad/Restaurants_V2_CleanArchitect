using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Domain.Repositories;

public sealed record AuthTokens(
    string TokenType,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresUtc);
public interface IAuthTokenService
{
    Task<AuthTokens> IssueAsync(User user, CancellationToken ct = default);
    Task<AuthTokens?> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task RevokeAsync(string refreshToken, CancellationToken ct = default);
}