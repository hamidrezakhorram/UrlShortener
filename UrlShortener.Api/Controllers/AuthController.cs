using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Dtos;
using UrlShortener.Application.Features.Auth.Commands.ConfirmVerificationCode;
using UrlShortener.Application.Features.Auth.Commands.CreateRefreshToken;
using UrlShortener.Application.Features.Auth.Commands.Login;
using UrlShortener.Application.Features.Auth.Commands.Register;
using UrlShortener.Application.Features.Auth.Commands.SendVerificationCode;
using UrlShortener.Application.Features.Auth.Queries.GetUserInfo;

namespace UrlShortener.Api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken ct)
    {
        try
        {
            await _sender.Send(command, ct);
            return Ok(new ResponseDto
            {
                IsSuccess = true,
                Message = "Successfully registered"
            });
        }
        catch (Exception e)
        {
            return BadRequest(
                new ResponseDto
                {
                    IsSuccess = false,
                    Message = e.Message
                });
        }
      
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(command, ct);
            if (result is null)
            {
                return Unauthorized(new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Username or password is incorrect"
                });
            }
            return Ok(new ResponseDto
            {
                IsSuccess = true,
                Message = result
            });

        }
        catch (Exception e)
        {
            return BadRequest(
                new ResponseDto
                {
                    IsSuccess = false,
                    Message = e.Message
                });
        }
        
    }
    
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] CreateRefreshTokenCommand command, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(command, ct);
            if (result is null)
            {
                return Unauthorized(new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Username or password is incorrect"
                });
            }
            return Ok(new ResponseDto
            {
                IsSuccess = true,
                Message = "Successfully refreshed"
            });
        }
        catch (Exception e)
        {
            return BadRequest(
                new ResponseDto
                {
                    IsSuccess = false,
                    Message = e.Message
                });
        }
        
    }
    
    [HttpPost("send-verification-email")]
    public async Task<IActionResult> SendVerificationEmail([FromBody] SendVerificationCodeCommand command, CancellationToken ct)
    {
        try
        {
             var result = await _sender.Send(command, ct);
             if (result)
             {
                 return Ok(new ResponseDto
                 {
                     IsSuccess = true,
                     Message = "Email  sent successfully" 
                 });
             }

             return BadRequest(new ResponseDto
             {
                 IsSuccess = false,
                 Message = "User not registered or is already confirmed"
             });


        }
        catch (Exception e)
        {
            return BadRequest(
                new ResponseDto
                {
                    IsSuccess = false,
                    Message = e.Message
                });
        }
        
    }
    
    [HttpPost("confirm-verification-code")]
    public async Task<IActionResult> ConfirmVerificationCode([FromBody] ConfirmVerificationCodeCommand command, CancellationToken ct)
    {
        try
        {
            var result = await _sender.Send(command, ct);
            
            if (!result)
            {
                return BadRequest(new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid or expired code."
                });
            }
            return Ok(new ResponseDto
            {
                IsSuccess = true,
                Message = "Code verified successfully"
            });
            

        }
        catch (Exception e)
        {
            return BadRequest(
                new ResponseDto
                {
                    IsSuccess = false,
                    Message = e.Message
                });
        }
       
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> UserInfo(CancellationToken ct)
    {
        try
        {
            if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var id)) return Unauthorized();
            var command = new GetUserInfoQuery
            {
                UserId = id
            };
            var result = await _sender.Send(command, ct);
            if (result is null)
            {
                return Unauthorized(new ResponseDto
                {
                    IsSuccess = false,
                    Message = ""
                });
            }
            return Ok(new ResponseDto
            {
                IsSuccess = true,
                Message = result
            });

        }
        catch (Exception e)
        {
            return BadRequest(
                new ResponseDto
                {
                    IsSuccess = false,
                    Message = e.Message
                });
        }
       
    }
}