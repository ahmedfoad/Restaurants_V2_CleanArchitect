using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Domain.Entities;

public sealed class RefreshToken
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string UserId { get; init; }
    public required string TokenHash { get; init; }
    public required DateTimeOffset CreatedUtc { get; init; }
    public required DateTimeOffset ExpiresUtc { get; init; }
    public DateTimeOffset? RevokedUtc { get; set; }
    public string? ReplacedByTokenHash { get; set; }
}