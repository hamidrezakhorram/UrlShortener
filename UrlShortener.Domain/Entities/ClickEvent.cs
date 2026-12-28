namespace UrlShortener.Domain.Entities;

public class ClickEvent
{
    public Guid LinkId { get; set; }
    public DateTime OccurredAt { get; set; }
    
    public Link? Link { get; set; }
    
    private ClickEvent()
    {
    }

    public ClickEvent(Guid linkId)
    {
        LinkId = linkId;
        OccurredAt = DateTime.UtcNow;
    }
    
}