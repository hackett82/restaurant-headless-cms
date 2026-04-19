using Microsoft.Extensions.Configuration;
using PFChangs.Core.DTOs;
using PFChangs.Core.Services;

namespace PFChangs.Infrastructure.Services;

public class AuthConfigService : IAuthConfigService
{
    private readonly IConfiguration _config;

    public AuthConfigService(IConfiguration config) => _config = config;

    public AuthConfigDto GetConfig()
    {
        var localEnabled = _config.GetValue<bool>("Auth:LocalAuthEnabled");
        var tenantId = _config["Auth:Entra:TenantId"];
        var entraEnabled = !string.IsNullOrEmpty(tenantId);

        EntraConfigDto? entra = entraEnabled ? new EntraConfigDto(
            ClientId: _config["Auth:Entra:ClientId"] ?? string.Empty,
            TenantId: tenantId!,
            RedirectUri: _config["Auth:Entra:RedirectUri"] ?? "http://localhost:5173/auth/callback",
            Scopes: _config.GetSection("Auth:Entra:Scopes").Get<string[]>() ?? ["openid", "profile", "email"]
        ) : null;

        var provider = (localEnabled, entraEnabled) switch
        {
            (true, true) => "Both",
            (false, true) => "Entra",
            _ => "Local"
        };

        return new AuthConfigDto(localEnabled, provider, entra);
    }
}
