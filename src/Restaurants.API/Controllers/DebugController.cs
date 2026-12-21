//using Microsoft.AspNetCore.Authentication.BearerToken;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Options;

//namespace Restaurants.API.Controllers;



//public sealed record DecodeTokenRequest(string Token);

//[ApiController]
//[Route("api/[controller]")]
//public sealed class DebugController(
//    IOptionsMonitor<BearerTokenOptions> bearerOptions,
//    IWebHostEnvironment env) : ControllerBase
//{
//    [HttpPost("decode-token")]
//    public IActionResult DecodeToken([FromBody] DecodeTokenRequest request)
//    {
//        if (!env.IsDevelopment())
//            return NotFound();

//        var protector = bearerOptions.Get(IdentityConstants.BearerScheme).BearerTokenProtector;
//        var ticket = protector.Unprotect(request.Token);

//        if (ticket is null)
//            return BadRequest("Invalid token (wrong keys, tampered, or key ring changed).");

//        var expiresUtc = ticket.Properties.ExpiresUtc;

//        return Ok(new
//        {
//            ticket.AuthenticationScheme,
//            IssuedUtc = ticket.Properties.IssuedUtc,
//            ExpiresUtc = expiresUtc,
//            IsExpired = expiresUtc < DateTimeOffset.UtcNow,
//            Claims = ticket.Principal.Claims.Select(c => new { c.Type, c.Value })
//        });
//    }

//    [Authorize]
//    [HttpGet("me")]
//    public IActionResult Me()
//    {
//        if (!env.IsDevelopment())
//            return NotFound();
//        var test = User.Claims.Select(c => new { c.Type, c.Value });
//        return Ok(User.Claims.Select(c => new { c.Type, c.Value }));
//    }
//}