namespace UrlShortener.Application.Features.Link.Queries.GetLinkClickStatics;

public class LinkClickStaticDto
{
    public required Guid LinkId { get; set; }
    public required string ShortCode { get; set; }
    public required string OriginalUrl { get; set; }
    public required int TotalClickCount  { get; set; }
    public required int CurrentDayClickCount { get; set; }
    public required int CurrentWeekClickCount { get; set; }
    public required int CurrentMonthClickCount { get; set; }
    public required int CurrentYearClickCount { get; set; }
}