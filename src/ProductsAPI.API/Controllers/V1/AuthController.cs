using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsAPI.Application.DTOs.Auth;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.Interfaces;

namespace ProductsAPI.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>Register a new user</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct = default)
    {
        var result = await _authService.RegisterAsync(dto, ct);
        return CreatedAtAction(nameof(Register), ApiResponse<TokenResponseDto>.Ok(result, "User registered successfully."));
    }

    /// <summary>Login and get access token</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct = default)
    {
        var result = await _authService.LoginAsync(dto, ct);
        return Ok(ApiResponse<TokenResponseDto>.Ok(result));
    }

    /// <summary>Refresh access token using refresh token</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto, CancellationToken ct = default)
    {
        var result = await _authService.RefreshTokenAsync(dto, ct);
        return Ok(ApiResponse<TokenResponseDto>.Ok(result));
    }

    /// <summary>Revoke a refresh token</summary>
    [HttpPost("revoke")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenDto dto, CancellationToken ct = default)
    {
        await _authService.RevokeTokenAsync(dto.RefreshToken, ct);
        return NoContent();
    }
}
