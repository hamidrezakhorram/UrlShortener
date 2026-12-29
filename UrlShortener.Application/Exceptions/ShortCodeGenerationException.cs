namespace UrlShortener.Application.Exceptions;

public class ShortCodeGenerationException : Exception
{
    public ShortCodeGenerationException(string message) : base(message) { }
}