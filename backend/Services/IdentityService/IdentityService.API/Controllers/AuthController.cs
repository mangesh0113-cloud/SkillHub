using IdentityService.Application.Dto;
using IdentityService.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace IdentityService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly RegisterUserService _registerUserService;
    private readonly LoginService _loginService;

    public AuthController(RegisterUserService registerUserService, LoginService loginService)
    {
        _registerUserService = registerUserService;
        _loginService = loginService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        var result = await _registerUserService.RegisterAsync(request);

        if (result.UserId == Guid.Empty)
        {
            return Conflict(new { result.Message });
        }

        return CreatedAtAction(null, new { id = result.UserId }, result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _loginService.LoginAsync(request);

        if (result == null)
        {
            return Unauthorized();
        }

        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var existing = await _loginService.RefreshAsync(request.RefreshToken);
        if (existing == null)
            return Unauthorized();

        return Ok(existing);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
    {
        await _loginService.LogoutAsync(request.RefreshToken);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userId = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var roles = HttpContext.User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value);

        return Ok(new { UserId = userId, Email = email, Roles = roles });
    }
}
