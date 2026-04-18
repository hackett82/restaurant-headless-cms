using FluentValidation;

namespace PFChangs.Core.Requests;

public record UpdateSearchConfigRequest(
    bool PagesEnabled,
    bool PromotionsEnabled,
    bool LocationsEnabled,
    int MaxResultsPerCategory,
    int MinQueryLength
);

public class UpdateSearchConfigRequestValidator : AbstractValidator<UpdateSearchConfigRequest>
{
    public UpdateSearchConfigRequestValidator()
    {
        RuleFor(x => x.MaxResultsPerCategory).InclusiveBetween(1, 50);
        RuleFor(x => x.MinQueryLength).InclusiveBetween(1, 10);
    }
}
