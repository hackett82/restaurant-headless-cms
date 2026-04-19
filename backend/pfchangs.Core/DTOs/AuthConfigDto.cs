namespace PFChangs.Core.DTOs;

public record EntraConfigDto(
    string ClientId,
    string TenantId,
    string RedirectUri,
    string[] Scopes);

public record AuthConfigDto(
    bool LocalAuthEnabled,
    string Provider,
    EntraConfigDto? Entra);
