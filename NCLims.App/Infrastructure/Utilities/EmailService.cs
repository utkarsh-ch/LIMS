using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace NCLims.App.Infrastructure.Utilities;

public class EmailService : IEmailSender
{
    private string _apiKey = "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";

    public EmailService()
    {
    }

    public Task SendEmailAsync(string email, string subject, string message)
    {
        return Execute(_apiKey, subject, message, email);
    }

    public Task Execute(string apiKey, string subject, string message, string email)
    {
        var client = new SendGridClient(apiKey);
        var msg = new SendGridMessage()
        {
            From = new EmailAddress("support@nctl.com", "NCLims"),
            Subject = subject,
            PlainTextContent = message,
            HtmlContent = message
        };
        msg.AddTo(new EmailAddress(email));

        // Disable click tracking.
        // See https://sendgrid.com/docs/User_Guide/Settings/tracking.html
        msg.SetClickTracking(false, false);

        return client.SendEmailAsync(msg);
    }
}