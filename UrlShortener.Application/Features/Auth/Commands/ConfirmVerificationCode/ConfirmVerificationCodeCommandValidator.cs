using FluentValidation;

namespace UrlShortener.Application.Features.Auth.Commands.ConfirmVerificationCode;

public class ConfirmVerificationCodeCommandValidator : AbstractValidator<ConfirmVerificationCodeCommand>
{
    public ConfirmVerificationCodeCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().MaximumLength(256).EmailAddress();
        RuleFor(x => x.Code).NotEmpty().Matches(@"\A[0-9]{6}\z");
    }
}