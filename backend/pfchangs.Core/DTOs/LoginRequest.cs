namespace PFChangs.Core.DTOs;

public record LoginRequest(string Email, string Password);

public record ForgotPasswordRequest(string Email);

public record AuthUserDto(
    string Id,
    string Email,
    string Name,
    string Role,
    string? PunchhUserId,
    string AuthProvider);

public record LocalSessionDto(
    AuthUserDto User,
    string Token,
    string RefreshToken);
