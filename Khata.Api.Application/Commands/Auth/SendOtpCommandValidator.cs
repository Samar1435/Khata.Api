using FluentValidation;

namespace Khata.Api.Application.Commands.Auth;

public class SendOtpCommandValidator : AbstractValidator<SendOtpCommand>
{
    public SendOtpCommandValidator()
    {
        RuleFor(x => x.Request.PhoneNumber)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(15);
    }
}
