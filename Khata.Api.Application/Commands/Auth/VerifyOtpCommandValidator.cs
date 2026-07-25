using FluentValidation;
using Khata.Api.Domain.Constants;

namespace Khata.Api.Application.Commands.Auth;

public class VerifyOtpCommandValidator : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpCommandValidator()
    {
        RuleFor(x => x.Request.PhoneNumber).NotEmpty().MinimumLength(10).MaximumLength(15);
        RuleFor(x => x.Request.OtpCode).NotEmpty().Length(AuthConstants.OtpLength);
    }
}
