using MailKit.Net.Smtp;
using MimeKit;

namespace MVC.Services
{
    public class EmailService
    {
        public void SendEmail(
            string toEmail,
            string subject,
            string body)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse("tailoranup072@gmail.com"));
            email.To.Add(MailboxAddress.Parse(toEmail));

            email.Subject = subject;

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                {
                    Text = body
                };

            using var smtp = new SmtpClient();

            smtp.Connect("smtp.gmail.com",587,MailKit.Security.SecureSocketOptions.StartTls);

            smtp.Authenticate("tailoranup072@gmail.com","eykm dsbq xogh rcqb");

            smtp.Send(email);

            smtp.Disconnect(true);
        }
    }
}