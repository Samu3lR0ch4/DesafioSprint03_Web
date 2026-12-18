
using System.Net;
using System.Net.Mail;

namespace DesafioSprint03_Web.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarEmailAsync(
            string destinatario,
            string assunto,
            string mensagem)
        {
            var host = _configuration["Smtp:Host"];
            var port = int.Parse(_configuration["Smtp:Port"]!);
            var email = _configuration["Smtp:Email"];
            var password = _configuration["Smtp:Password"];
            var fromName = _configuration["Smtp:FromName"];

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Configurações SMTP não encontradas.");
            }

            using var mail = new MailMessage();

            mail.From = new MailAddress(email, fromName);
            mail.To.Add(destinatario);
            mail.Subject = assunto;
            mail.Body = mensagem;
            mail.IsBodyHtml = true;

            using var smtp = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(email, password),
                EnableSsl = bool.Parse(
                    _configuration["Smtp:EnableSsl"] ?? "true")
            };

            await smtp.SendMailAsync(mail);
        }
    }
}
