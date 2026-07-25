using FluentValidation;

namespace Khata.Api.Application.Commands.Parties;

public class CreatePartyCommandValidator : AbstractValidator<CreatePartyCommand>
{
    public CreatePartyCommandValidator()
    {
        RuleFor(x => x.Request.ClientId).NotEmpty();
        RuleFor(x => x.Request.EntityId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}
