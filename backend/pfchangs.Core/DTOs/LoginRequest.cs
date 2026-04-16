namespace PFChangs.Core.DTOs;

public record LoginRequest(string Email, string Password);

public record ForgotPasswordRequest(string Email);

public record LoginResponse(string Token, string Email, string Role);
