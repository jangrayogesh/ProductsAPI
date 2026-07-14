namespace ProductsAPI.Application.DTOs.Auth;

public record TokenResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAt, string TokenType = "Bearer");
