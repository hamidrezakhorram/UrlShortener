using FluentValidation;

namespace UrlShortener.Application.Features.Auth.Commands.CreateRefreshToken;

public class CreateRefreshTokenCommandValidator : AbstractValidator<CreateRefreshTokenCommand>
{
    public CreateRefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .MaximumLength(8192);
    }
}