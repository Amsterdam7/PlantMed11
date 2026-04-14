using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace PlantMed.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            var settings = _config.GetSection("EmailSettings");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                settings["SenderName"],
                settings["SenderEmail"]
            ));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "PlantMed — Password Reset Request";

            message.Body = new TextPart("html")
            {
                Text = $@"
                    <h2>Password Reset</h2>
                    <p>You requested to reset your PlantMed password.</p>
                    <p>This link expires in <strong>1 hour</strong>.</p>
                    <a href='{resetLink}'
                       style='background:#198754;color:white;padding:10px 20px;
                              text-decoration:none;border-radius:5px;'>
                        Reset Password
                    </a>
                    <p>If you did not request this, ignore this email.</p>
                "
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
    settings["SmtpHost"],
    int.Parse(settings["SmtpPort"]!),
    SecureSocketOptions.SslOnConnect

            );
            await smtp.AuthenticateAsync(
                settings["SenderEmail"],
                settings["AppPassword"]
            );
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}


