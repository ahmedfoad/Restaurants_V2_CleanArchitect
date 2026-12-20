using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Restaurants.Infrastructure.Authentication;



 

public sealed class AuthTokenService(
    IOptions<JwtOptions> options,
    UserManager<User> userManager,
    RestaurantsDbContext db,
    TimeProvider clock) : IAuthTokenService
{
    private readonly JwtOptions _o = options.Value;

    public async Task<AuthTokens> IssueAsync(User user, CancellationToken ct = default)
    {
        var tokens = await BuildAsync(user, replacedHash: null);
        await db.SaveChangesAsync(ct);
        return tokens.Result;
    }

    public async Task<AuthTokens?> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow();
        var stored = await db.RefreshTokens.SingleOrDefaultAsync(t => t.TokenHash == Hash(refreshToken), ct);
        if (stored is null)
            return null;

        // reuse of a rotated/revoked token => assume theft, kill the whole family
        if (stored.RevokedUtc is not null)
        {
            await db.RefreshTokens
                .Where(t => t.UserId == stored.UserId && t.RevokedUtc == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedUtc, now), ct);
            return null;
        }

        if (stored.ExpiresUtc <= now)
            return null;

        var user = await userManager.FindByIdAsync(stored.UserId);
        if (user is null || await userManager.IsLockedOutAsync(user))
            return null;

        var (result, newHash) = await BuildAsync(user, stored.TokenHash);
        stored.RevokedUtc = now;
        stored.ReplacedByTokenHash = newHash;

        await db.SaveChangesAsync(ct);
        return result;
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken ct = default) =>
        await db.RefreshTokens
            .Where(t => t.TokenHash == Hash(refreshToken) && t.RevokedUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedUtc, clock.GetUtcNow()), ct);

    private async Task<(AuthTokens Result, string RefreshHash)> BuildAsync(User user, string? replacedHash)
    {
        var now = clock.GetUtcNow();
        var accessExpires = now.AddMinutes(_o.AccessTokenMinutes);
        var refreshExpires = now.AddDays(_o.RefreshTokenDays);
        var roles = await userManager.GetRolesAsync(user);

        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            .. roles.Select(r => new Claim("role", r))
        ];

        var accessToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _o.Issuer,
            Audience = _o.Audience,
            NotBefore = now.UtcDateTime,
            Expires = accessExpires.UtcDateTime,
            SigningCredentials = new(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_o.Key)),
                SecurityAlgorithms.HmacSha256)
        });

        var rawRefresh = Base64Url(RandomNumberGenerator.GetBytes(64));
        var refreshHash = Hash(rawRefresh);

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            CreatedUtc = now,
            ExpiresUtc = refreshExpires
        });

        return (new AuthTokens("Bearer", accessToken, accessExpires, rawRefresh, refreshExpires), refreshHash);
    }

    private static string Hash(string raw) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}