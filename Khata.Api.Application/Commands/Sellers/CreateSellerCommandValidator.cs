using FluentValidation;
using Khata.Api.Application.Commands.Sellers;

namespace Khata.Api.Application.Commands.Sellers;

public class CreateSellerCommandValidator : AbstractValidator<CreateSellerCommand>
{
    public CreateSellerCommandValidator()
    {
        RuleFor(x => x.Request.ClientId).NotEmpty();
        RuleFor(x => x.Request.EntityId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Role).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Request.PhoneNumber).MaximumLength(20).When(x => x.Request.PhoneNumber != null);
    }
}
