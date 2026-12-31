using NSubstitute;
using NSubstitute.ExceptionExtensions;
using UrlShortener.Application.Features.Auth.Commands.Register;
using UrlShortener.Application.Security;

namespace UrlShortener.UnitTests.Application.Features.Auth;

public class RegisterCommandHandlerTests
{
    private readonly IIdentityService _identity;
    private readonly RegisterCommandHandler _handler;

    public RegisterCommandHandlerTests()
    {
        _identity = NSubstitute.Substitute.For<IIdentityService>();
        _handler = new RegisterCommandHandler(_identity);
    }
    
    [Fact]
    public async void Handler_Register_Successfully()
    {
        const string email = "test@gmial.com";
        const string password = "123456@Test";
        
        var command = new RegisterCommand
        {
            Email = email,
            Password = password
        };
        var userId = Guid.CreateVersion7();
        _identity.Register(email, password).Returns(userId);
        
        
        
        
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.True(result);
        await _identity.Received().Register(email, password);
    }

    [Fact]
    public async void Handler_RegisterEmailOrUserNameIsRepeated_ThrowsInvalidOperationException()
    {
        const string email = "test@gmial.com";
        const string password = "123456@Test";
        
        var command = new RegisterCommand
        {
            Email = email,
            Password = password
        };
        _identity.Register(email, password).Throws(new InvalidOperationException());
        
        
        
       await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async void Handler_RegisterWithWeakPassword_ThrowsInvalidOperationException()
    {
        const string email = "test@gmial.com";
        const string password = "1234";
        
        var command = new RegisterCommand
        {
            Email = email,
            Password = password
        };
        _identity.Register(email, password).Throws(new InvalidOperationException());
        
        
        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
    }
}