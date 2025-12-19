using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;

namespace AttendanceSystem.Services
{
    public class EmailService
    {
        public async Task SendOTPAsync(string userEmail, string otpCode)
        {
            var message = new MimeMessage();
            // Palitan ang email na ito ng iyong Gmail
            message.From.Add(new MailboxAddress("CDM Attendance System", "iyong-email@gmail.com"));
            message.To.Add(new MailboxAddress("Student", userEmail));
            message.Subject = "Verify Your Account - CDM Attendance";

            message.Body = new TextPart("html")
            {
                Text = $@"
                <div style='font-family: Arial, sans-serif; border: 1px solid #eee; padding: 20px;'>
                    <h2 style='color: #2d5a27;'>Welcome to CDM!</h2>
                    <p>Gamitin ang code na ito para ma-verify ang iyong account:</p>
                    <h1 style='background: #f4f4f4; padding: 10px; text-align: center; letter-spacing: 5px;'>{otpCode}</h1>
                    <p>Kung hindi ikaw ang nag-register, balewalain ang email na ito.</p>
                </div>"
            };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                
                // TANDAAN: Gamitin ang 16-digit 'App Password', hindi yung regular password mo.
                await client.AuthenticateAsync("akosishan13@gmail.com", "fnyd hnjj cqfo komb");

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}