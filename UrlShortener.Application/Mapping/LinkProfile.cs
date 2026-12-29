using AutoMapper;
using UrlShortener.Application.Features.Link.Queries.GetLink;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Mapping;

public class LinkProfile : Profile
{
    public LinkProfile()
    {
        CreateMap<Link, GetLinkDto>();
    }
}