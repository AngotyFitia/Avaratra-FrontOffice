using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Avaratra.FrontOffice.Services
{
    public class SmtpSettings
    {
        public string Server { get; set; } = string.Empty;
        public int Port { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _settings;

        public EmailService(IOptions<SmtpSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            using var smtpClient = new SmtpClient(_settings.Server)
            {
                Port = _settings.Port,
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);
            
            // pour que les destinataires ne puissent pas repondre, on mets une adresse inconnue
            mailMessage.ReplyToList.Add(new MailAddress("no-reply@tondomaine.com"));
            
            await smtpClient.SendMailAsync(mailMessage);
        }

       public static string GetConfirmationEmail(string userName, string confirmationLink)
        {
            return $@"
                <p><strong>Bienvenue dans Avaratra</strong></p>
                <p>Bonjour {userName},</p>

                <p>Merci de vous être inscrit à notre plateforme citoyenne dédiée à l’eau et au climat. 
                Avec Avaratra, vous pouvez signaler les problèmes rencontrés dans votre commune, 
                consulter les publications du Ministère de l'Environnement.</p>

                <p>Pour activer votre compte et commencer à participer, veuillez confirmer votre adresse email :</p>

                <p><a href='{confirmationLink}' style='background-color:#28a745;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;'>Confirmer mon compte</a></p>

                <p>Si vous n’êtes pas à l’origine de cette inscription, ignorez simplement cet email.</p>

                <p>À très bientôt,<br>L’équipe Avaratra</p>
                
                <p style='font-size:12px;color:gray;'>Ceci est un email automatique, merci de ne pas y répondre.</p>";
        }


        public static string GetRefusEmail(string userName, string Raison)
        {
            return $@"
            <p>Bonjour {userName},</p>

            <p>Nous n'avons pas accepté votre inscription sur Avaratra car...{Raison}";
        }

        public static string GetActivationCompte(string userName, string confirmationLink)
        {
            return $@"
            <p><strong>Bienvenue dans Avaratra</strong></p>
            <p>Bonjour {userName},</p>

            <p>Votre compte sur avaratra a été validé par l'administrateur de l'application.</p>

            <p>Pour accéder à la plateforme, cliquez ce lien si dessous: </p>

            <p><a href='{confirmationLink}' style='background-color:#28a745;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;'>Se connecter</a></p>

            <p>À très bientôt,<br>L’administrateur de Avaratra</p>
            
            <p style='font-size:12px;color:gray;'>Ceci est un email automatique, merci de ne pas y répondre.</p>";
        }
    }
}
