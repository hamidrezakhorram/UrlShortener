using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Dtos;
using UrlShortener.Api.Dtos.Link;
using UrlShortener.Application.Features.Link.Commands.CreateShortLink;
using UrlShortener.Application.Features.Link.Queries.GetLink;
using UrlShortener.Application.Features.Link.Queries.GetLinkClickStatics;

namespace UrlShortener.Api.Controllers;
[ApiController]
public class LinkController : ControllerBase
{
    private readonly ISender _sender;
    public LinkController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("api/link/shortLink")]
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

    [Authorize]
    [HttpGet("api/link/statics")]
    public async Task<IActionResult> GetStatics()
    {
        var userId =new Guid(User.FindFirst("sub")?.Value);
        var query = new GetLinkStaticsQuery
        {
            UserId = userId,
        };
        var result = await _sender.Send(query);
        return Ok(new ResponseDto
        {
            IsSuccess = true,
            Message = result
        });
    }


    [HttpGet("{shortUrl}")]
    public async Task<IActionResult> Get(string shortUrl)
    {
        var query = new GetLinkQuery
        {
            ShortCode = shortUrl
        };
        var result = await _sender.Send(query);
        if (result == null)
        {
            return NotFound();
        }
        return Redirect(result.OriginalUrl);
    }
}