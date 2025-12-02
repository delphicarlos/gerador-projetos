using ChocoGenerator.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChocoGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto request)
    {
        var user = await _authService.RegisterAsync(request.Name, request.Email, request.Password);
        if (user == null)
        {
            return BadRequest("User already exists.");
        }

        return Ok(new { message = "User registered successfully" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var token = await _authService.LoginAsync(request.Email, request.Password);
        if (token == null)
        {
            return Unauthorized("Invalid credentials.");
        }

        return Ok(new { token });
    }
}

public record RegisterDto(string Name, string Email, string Password);
public record LoginDto(string Email, string Password);
