using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Restaurants.Application.Authentication;
using Restaurants.Domain.Entities;
using System.Security.Claims;
using System.Text;

namespace Restaurants.Infrastructure.Authentication;


public sealed class JwtTokenService(
    IOptions<JwtOptions> options,
    UserManager<User> userManager,
    TimeProvider clock) : IJwtTokenService
{
    public async Task<AccessToken> CreateAsync(User user, CancellationToken ct = default)
    {
        var o = options.Value;
        var roles = await userManager.GetRolesAsync(user);
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(o.AccessTokenMinutes);

        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            .. roles.Select(r => new Claim("role", r))
        ];

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = o.Issuer,
            Audience = o.Audience,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            SigningCredentials = new(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(o.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        return new(new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }
}