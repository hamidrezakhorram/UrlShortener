using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Dtos;
using UrlShortener.Api.Dtos.Link;
using UrlShortener.Application.Features.Link.Commands.CreateShortLink;

namespace UrlShortener.Api.Controllers;
[ApiController]
[Route("api/link")]
public class LinkController : ControllerBase
{
    private readonly ISender _sender;
    public LinkController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("shortLink")]
    [Authorize]
    public async Task<IActionResult> Post([FromBody] CreateShortLinkRequestDto request)
    {
        try
        {  
            var userId =new Guid(User.FindFirst("sub")?.Value);
            var command = new CreateShortLinkCommand
            {
                UserId = userId,
                OriginalUrl = request.OriginalUrl,
                ExpiresAt = request.ExpiresAt,
            };
            var result = await _sender.Send(command);
            return Ok( new ResponseDto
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