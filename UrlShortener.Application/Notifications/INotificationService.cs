namespace UrlShortener.Application.Notifications;

public interface INotificationService
{
   public Task SendVerificationCode(string email, string code);
}