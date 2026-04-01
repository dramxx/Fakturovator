using MailKit.Net.Smtp;
using MimeKit;

namespace Fakturovator.API.Services;

public interface IEmailService
{
    Task SendRegistrationConfirmationAsync(string email);
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _configuration;

    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task SendRegistrationConfirmationAsync(string email)
    {
        try
        {
            var smtpHost = _configuration["SMTP_HOST"];
            var smtpPort = int.Parse(_configuration["SMTP_PORT"] ?? "587");
            var smtpUser = _configuration["SMTP_USER"];
            var smtpPass = _configuration["SMTP_PASSWORD"];
            var fromEmail = _configuration["SMTP_FROM"] ?? smtpUser;
            var fromName = _configuration["SMTP_FROM_NAME"] ?? "Fakturovator";

            if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUser) || string.IsNullOrEmpty(smtpPass))
            {
                _logger.LogWarning("SMTP not configured - skipping registration email");
                return;
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Welcome to Fakturovator";

            message.Body = new TextPart("html")
            {
                Text = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #2196F3; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f9f9f9; }}
        .footer {{ padding: 20px; text-align: center; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Welcome to Fakturovator!</h1>
        </div>
        <div class='content'>
            <p>Hello,</p>
            <p>Your account has been successfully created. You can now start managing your invoices, companies, and clients.</p>
            <p>Get started by logging in and adding your first company or client.</p>
        </div>
        <div class='footer'>
            <p>Fakturovator - Invoices. Simply.</p>
        </div>
    </div>
</body>
</html>"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpHost, smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(smtpUser, smtpPass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation("Registration confirmation email sent to {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send registration email to {Email}", email);
        }
    }
}