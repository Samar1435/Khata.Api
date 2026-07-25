using FluentValidation;
using Khata.Api.Domain.Enums;

namespace Khata.Api.Application.Commands.StockMovements;

public class CreateStockMovementCommandValidator : AbstractValidator<CreateStockMovementCommand>
{
    public CreateStockMovementCommandValidator()
    {
        RuleFor(x => x.Request.ClientId).NotEmpty();
        RuleFor(x => x.Request.EntityId).NotEmpty();
        RuleFor(x => x.Request.ProductId).NotEmpty();
        RuleFor(x => x.Request.Quantity).GreaterThan(0);
        RuleFor(x => x.Request.MovementType).IsInEnum();
        RuleFor(x => x.Request.Note).MaximumLength(1000).When(x => x.Request.Note != null);
    }
}
