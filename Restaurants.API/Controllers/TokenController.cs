//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Restaurants.Application.Authentication;
//using Restaurants.Domain.Entities;

//namespace Restaurants.API.Controllers;

//[ApiController]
//[Route("api/identity")]
//public sealed class TokenController(
//    UserManager<User> userManager,
//    SignInManager<User> signInManager,
//    IJwtTokenService jwtTokenService) : ControllerBase
//{
//    [AllowAnonymous]
//    [HttpPost("token")]
//    public async Task<IActionResult> Token([FromBody] TokenRequest request, CancellationToken ct)
//    {
//        var user = await userManager.FindByEmailAsync(request.Email);
//        if (user is null)
//            return Unauthorized();

//        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
//        if (!result.Succeeded)
//            return Unauthorized();

//        var token = await jwtTokenService.CreateAsync(user, ct);
//        return Ok(new LoginResponse("Bearer", token.Value, token.ExpiresUtc));
        
//    }
//}

//public sealed record TokenRequest(string Email, string Password);
//public sealed record LoginResponse(string TokenType, string AccessToken, DateTimeOffset ExpiresUtc);

