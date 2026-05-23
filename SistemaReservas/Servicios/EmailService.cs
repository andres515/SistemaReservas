using Microsoft.Extensions.Options;
using SistemaReservas.Models;
using System.Net;
using System.Net.Mail;

namespace SistemaReservas.Servicios
{
    public class EmailService
    {
        private readonly SMTP smtp;

        public EmailService(IOptions<SMTP> smtp)
        {
            this.smtp = smtp.Value;
        }

        public async Task EnviarCorreo(string destino,
            string asunto,
            string mensaje)
        {
            using (var cliente = new SmtpClient())
            {
                cliente.Host = smtp.Host;
                cliente.Port = smtp.Port;
                cliente.EnableSsl = true;
                cliente.Credentials =
                    new NetworkCredential(
                        smtp.UserName,
                        smtp.Password);

                var mail = new MailMessage();
                mail.From = new MailAddress(smtp.From);
                mail.To.Add(destino);
                mail.Subject = asunto;
                mail.Body = mensaje;
                mail.IsBodyHtml = true;

                await cliente.SendMailAsync(mail);
            }
        }
    }
}