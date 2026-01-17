using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using UserManagement.Domain.Interfaces;

namespace UserManagement.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var smtpSettings = _configuration.GetSection("SmtpSettings");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(smtpSettings["SenderName"], smtpSettings["SenderEmail"]));
        message.To.Add(new MailboxAddress("", to));
        message.Subject = subject;

        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using var client = new SmtpClient();
        try
        {
            // For hackathon/test purposes, we skip certificate validation if using a mock server
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;

            await client.ConnectAsync(
                smtpSettings["Host"],
                int.Parse(smtpSettings["Port"] ?? "587"),
                false);

            await client.AuthenticateAsync(smtpSettings["Username"], smtpSettings["Password"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            // In a production environment, you might want to log this but not fail the transaction
            Console.WriteLine($"Failed to send email: {ex.Message}");
        }
    }
}
