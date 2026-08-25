using AppVentasAPI.Data.Context;
using AppVentasAPI.Interfaces;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace AppVentasAPI.Integrations.Email
{
    public class EmailService : IEmailService
    {
        private readonly CoreDBContext _context;
        private readonly EmailSettings _settings;
        private readonly string _user;
        private readonly string _password;

        public EmailService(CoreDBContext context, IOptions<EmailSettings> settings)
        {
            _context = context;
            _settings = settings.Value;
            _user = _settings.From.User;
            _password = _settings.From.Password;
        }

        public void EnviarCorreo(string to, string cc, string bcc, string asunto, string cuerpoHtml)
        {
            EnviarCorreo(to, cc, bcc, asunto, cuerpoHtml, _user, _password);
        }

        public void EnviarCorreo(
            string to,
            string cc,
            string bcc,
            string asunto,
            string cuerpoHtml,
            string user,
            string password)
        {
            using (SmtpClient smtpClient = new SmtpClient(_settings.Host))
            {
                smtpClient.Port = _settings.Port;
                smtpClient.Credentials = new NetworkCredential(user, password);
                smtpClient.EnableSsl = _settings.EnableSsl;

                using (MailMessage mailMessage = new MailMessage())
                {
                    mailMessage.From = new MailAddress(user);

                    if (!string.IsNullOrEmpty(to))
                    {
                        foreach (var destinatario in to.Split(';', StringSplitOptions.RemoveEmptyEntries))
                            mailMessage.To.Add(destinatario.Trim());
                    }

                    if (!string.IsNullOrEmpty(cc))
                    {
                        foreach (var copia in cc.Split(';', StringSplitOptions.RemoveEmptyEntries))
                            mailMessage.CC.Add(copia.Trim());
                    }

                    if (!string.IsNullOrEmpty(bcc))
                    {
                        foreach (var oculta in bcc.Split(';', StringSplitOptions.RemoveEmptyEntries))
                            mailMessage.Bcc.Add(oculta.Trim());
                    }

                    mailMessage.Subject = asunto;
                    mailMessage.Body = cuerpoHtml;
                    mailMessage.IsBodyHtml = true;

                    smtpClient.Send(mailMessage);
                }
            }
        }

        public void EnviarCorreoPdf(string to, string cc, string bcc, string asunto, string cuerpoHtml, byte[] pdfBytes, string fileName)
        {
            using (SmtpClient smtpClient = new SmtpClient(_settings.Host))
            {
                smtpClient.Port = _settings.Port;
                smtpClient.Credentials = new NetworkCredential(_user, _password);
                smtpClient.EnableSsl = _settings.EnableSsl;

                using (MailMessage mailMessage = new MailMessage())
                {
                    mailMessage.From = new MailAddress(_user);

                    if (!string.IsNullOrEmpty(to))
                    {
                        foreach (var destinatario in to.Split(';', StringSplitOptions.RemoveEmptyEntries))
                            mailMessage.To.Add(destinatario.Trim());
                    }

                    if (!string.IsNullOrEmpty(cc))
                    {
                        foreach (var copia in cc.Split(';', StringSplitOptions.RemoveEmptyEntries))
                            mailMessage.CC.Add(copia.Trim());
                    }

                    if (!string.IsNullOrEmpty(bcc))
                    {
                        foreach (var oculta in bcc.Split(';', StringSplitOptions.RemoveEmptyEntries))
                            mailMessage.Bcc.Add(oculta.Trim());
                    }

                    mailMessage.Subject = asunto;
                    mailMessage.Body = cuerpoHtml;
                    mailMessage.IsBodyHtml = true;

                    using (var pdfStream = new MemoryStream(pdfBytes))
                    {
                        var attachment = new Attachment(pdfStream, fileName, "application/pdf");
                        mailMessage.Attachments.Add(attachment);

                        smtpClient.Send(mailMessage);
                    }
                }
            }
        }
    }
}
