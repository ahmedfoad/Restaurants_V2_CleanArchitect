using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Authentication;

public sealed record AccessToken(string Value, DateTimeOffset ExpiresUtc);

public interface IJwtTokenService
{
    Task<AccessToken> CreateAsync(User user, CancellationToken ct = default);
}