using Microsoft.Extensions.Logging;
using ProductsAPI.Application.DTOs.Auth;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Domain.Entities;
using ProductsAPI.Domain.Exceptions;

namespace ProductsAPI.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUnitOfWork uow, ITokenService tokenService, ILogger<AuthService> logger)
    {
        _uow = uow;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<TokenResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByEmailAsync(dto.Email, ct)
            ?? throw new UnauthorizedException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid credentials.");

        return await GenerateTokensForUser(user, ct);
    }

    public async Task<TokenResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        if (await _uow.Users.EmailExistsAsync(dto.Email, ct))
            throw new DomainValidationException(new[] { "Email is already registered." });

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("New user registered: {Email}", dto.Email);
        return await GenerateTokensForUser(user, ct);
    }

    public async Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByRefreshTokenAsync(dto.RefreshToken, ct)
            ?? throw new UnauthorizedException("Invalid or expired refresh token.");

        var existingToken = user.RefreshTokens.Single(t => t.Token == dto.RefreshToken);

        if (!existingToken.IsActive)
            throw new UnauthorizedException("Invalid or expired refresh token.");

        existingToken.RevokedOn = DateTime.UtcNow;

        var newRefreshToken = new RefreshToken
        {
            Token = _tokenService.GenerateRefreshToken(),
            CreatedOn = DateTime.UtcNow,
            ExpiresOn = DateTime.UtcNow.AddDays(7),
            UserId = user.Id
        };

        user.RefreshTokens.Add(newRefreshToken);
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        var accessToken = _tokenService.GenerateAccessToken(user);
        return new TokenResponseDto(accessToken, newRefreshToken.Token, DateTime.UtcNow.AddHours(1));
    }

    public async Task RevokeTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByRefreshTokenAsync(refreshToken, ct)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        var token = user.RefreshTokens.Single(t => t.Token == refreshToken);
        if (!token.IsActive)
            throw new UnauthorizedException("Token is already revoked.");

        token.RevokedOn = DateTime.UtcNow;
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private async Task<TokenResponseDto> GenerateTokensForUser(User user, CancellationToken ct)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshTokenValue = _tokenService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Token = refreshTokenValue,
            CreatedOn = DateTime.UtcNow,
            ExpiresOn = DateTime.UtcNow.AddDays(7),
            UserId = user.Id
        };

        user.RefreshTokens.Add(refreshToken);
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        return new TokenResponseDto(accessToken, refreshTokenValue, DateTime.UtcNow.AddHours(1));
    }
}
