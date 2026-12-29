using FluentValidation;

namespace UrlShortener.Application.Features.Link.Commands.CreateShortLink;

public class CreateShortLinkCommandValidator : AbstractValidator<CreateShortLinkCommand>
{
    public CreateShortLinkCommandValidator()
    {
        RuleFor(x => x.OriginalUrl)
            .NotEmpty()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri)
                         && (uri.Scheme == Uri.UriSchemeHttp ||
                             uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("A valid HTTP or HTTPS URL is required.");
    }
    
   
}