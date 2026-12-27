
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using UrlShortener.Application.Notifications;

namespace UrlShortener.Infrastructure.Notification;

public class EmailService : INotificationService 
{
    
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    
    public async Task SendVerificationCode(string email, string code)
    {
        var subject = "UrlShortener - Verification Code";
        var body = $"""
                    Your verification code is :
                    
                    {code}
                    
                    keep it safe

                    """;
        await SendEmail(email, subject, body);
    }
    
    private async Task SendEmail(string to, string subject, string body)
    {
        var from = _configuration.GetValue<string>("EMAIL_CONFIGURATIONS:EMAIL");
        var password = _configuration.GetValue<string>("EMAIL_CONFIGURATIONS:PASSWORD");
        var host =  _configuration.GetValue<string>("EMAIL_CONFIGURATIONS:HOST");
        var port = _configuration.GetValue<int>("EMAIL_CONFIGURATIONS:PORT");
        
        var smtpClient = new SmtpClient(host, port);
        smtpClient.EnableSsl = true;
        smtpClient.UseDefaultCredentials = false;
        smtpClient.Credentials = new System.Net.NetworkCredential(from, password);
        
        var message = new MailMessage(from, to, subject, body);
        await smtpClient.SendMailAsync(message);
        
    }
}