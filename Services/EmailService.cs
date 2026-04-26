using System.Net;
using System.Net.Mail;

namespace CoachingManagementSystem.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage);
        Task SendPendingFeesReminderAsync(string email, string studentName, List<string> pendingFees);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            try
            {
                var smtpServer = _configuration["Email:SmtpServer"];
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);
                var senderEmail = _configuration["Email:SenderEmail"];
                var senderPassword = _configuration["Email:SenderPassword"];

                using (var client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(senderEmail, senderPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(senderEmail),
                        Subject = subject,
                        Body = htmlMessage,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(email);

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }

        public async Task SendPendingFeesReminderAsync(string email, string studentName, List<string> pendingFees)
        {
            var subject = "Pending Fees Reminder - Coaching Management System";

            var htmlMessage = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; }}
                        .fee-list {{ margin: 20px 0; }}
                        .fee-item {{ background-color: #f5f5f5; padding: 10px; margin: 5px 0; }}
                        .footer {{ background-color: #f5f5f5; padding: 20px; text-align: center; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Pending Fees Reminder</h1>
                        </div>
                        <div class='content'>
                            <p>Dear {studentName},</p>
                            <p>This is a friendly reminder about your pending fees. Please clear them at the earliest.</p>
                            <div class='fee-list'>
                                <h3>Your Pending Fees:</h3>";

            foreach (var fee in pendingFees)
            {
                htmlMessage += $"<div class='fee-item'>{fee}</div>";
            }

            htmlMessage += $@"
                            </div>
                            <p>Please contact the office if you have any questions.</p>
                            <p>Best regards,<br/>Coaching Management System</p>
                        </div>
                        <div class='footer'>
                            <p>&copy; 2024 Coaching Institute. All rights reserved.</p>
                        </div>
                    </div>
                </body>
                </html>";

            await SendEmailAsync(email, subject, htmlMessage);
        }
    }
}