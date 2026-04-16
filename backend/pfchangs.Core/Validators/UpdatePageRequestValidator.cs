using FluentValidation;

namespace PFChangs.Core.Validators;

public record UpdatePageRequest(
    string? HeroHeadline,
    string? HeroSubheading,
    string? HeroCTAPrimaryText,
    string? HeroCTAPrimaryUrl,
    string? HeroCTASecondaryText,
    string? HeroCTASecondaryUrl);

public class UpdatePageRequestValidator : AbstractValidator<UpdatePageRequest>
{
    public UpdatePageRequestValidator()
    {
        RuleFor(x => x.HeroCTAPrimaryUrl)
            .Must(url => url is null || Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out _))
            .WithMessage("HeroCTAPrimaryUrl must be a valid URL.");

        RuleFor(x => x.HeroCTASecondaryUrl)
            .Must(url => url is null || Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out _))
            .WithMessage("HeroCTASecondaryUrl must be a valid URL.");

        RuleFor(x => x.HeroHeadline)
            .MaximumLength(200)
            .When(x => x.HeroHeadline is not null);

        RuleFor(x => x.HeroSubheading)
            .MaximumLength(500)
            .When(x => x.HeroSubheading is not null);
    }
}
