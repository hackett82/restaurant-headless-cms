using PFChangs.Core.DTOs;

namespace PFChangs.Core.Services;

public interface IAuthConfigService
{
    AuthConfigDto GetConfig();
}
