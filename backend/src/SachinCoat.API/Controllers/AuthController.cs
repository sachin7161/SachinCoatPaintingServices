using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(
        IAuthService authService)
    {
        _authService = authService;
    }

    // ============================================================
    // Register
    // ============================================================

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request)
    {
        var response =
            await _authService.RegisterAsync(request);

        return Ok(response);
    }

    // ============================================================
    // Login
    // ============================================================

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var response =
            await _authService.LoginAsync(request);

        return Ok(response);
    }

    // ============================================================
    // Refresh Token
    // ============================================================

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(
        RefreshTokenRequest request)
    {
        var response =
            await _authService.RefreshTokenAsync(request);

        return Ok(response);
    }

    // ============================================================
    // Logout
    // ============================================================

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        LogoutRequest request)
    {
        await _authService.LogoutAsync(request);

        return Ok(new
        {
            message = "Logout successful."
        });
    }

    [HttpGet("test-exception")]
    public IActionResult TestException()
    {
        throw new Exception(
            "This is a test exception.");
    }
}