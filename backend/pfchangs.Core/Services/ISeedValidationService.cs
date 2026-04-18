using PFChangs.Core.DTOs;

namespace PFChangs.Core.Services;

public interface ISeedValidationService
{
    Task<SeedStatusDto> GetStatusAsync();
    Task<SeedStatusDto> FillMissingAsync();
}
