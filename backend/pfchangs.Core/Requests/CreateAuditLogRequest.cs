using FluentValidation;

namespace PFChangs.Core.Requests;

public record CreateAuditLogRequest(
    string Action,
    string EntityType,
    string? EntityId,
    string? Detail
);

public class CreateAuditLogRequestValidator : AbstractValidator<CreateAuditLogRequest>
{
    public CreateAuditLogRequestValidator()
    {
        RuleFor(x => x.Action).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EntityType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EntityId).MaximumLength(100).When(x => x.EntityId is not null);
        RuleFor(x => x.Detail).MaximumLength(1000).When(x => x.Detail is not null);
    }
}
