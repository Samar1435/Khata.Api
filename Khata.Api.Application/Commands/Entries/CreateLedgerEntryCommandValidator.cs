using FluentValidation;

namespace Khata.Api.Application.Commands.Entries;

public class CreateLedgerEntryCommandValidator : AbstractValidator<CreateLedgerEntryCommand>
{
    public CreateLedgerEntryCommandValidator()
    {
        RuleFor(x => x.Request.ClientId).NotEmpty();
        RuleFor(x => x.Request.EntityId).NotEmpty();
        RuleFor(x => x.Request.PartyId).NotEmpty();
        RuleFor(x => x.Request.Amount).GreaterThan(0);
    }
}
