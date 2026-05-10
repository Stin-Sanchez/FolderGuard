using System;
using System.Net;
using System.Net.Mail;
using FolderGuard.Business.Interfaces;

namespace FolderGuard.Business.Services
{
    /// <summary>
    /// Servicio de email usando SMTP configurable.
    /// Implementa IEmailService (Strategy Pattern - SOLID-O/D).
    /// Puedes crear GmailEmailService, OutlookEmailService etc. sin tocar la lógica.
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _settings;

        public EmailService(SmtpSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public void SendRecoveryCode(string toEmail, string code)
        {
            using var client = BuildSmtpClient();
            using var mail   = BuildMailMessage(toEmail, code);
            client.Send(mail);
        }

        private SmtpClient BuildSmtpClient()
        {
            return new SmtpClient(_settings.Host, _settings.Port)
            {
                Credentials    = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl      = _settings.UseSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout        = 15_000
            };
        }

        private MailMessage BuildMailMessage(string toEmail, string code)
        {
            var body = $@"
<html>
<body style=""font-family:Arial,sans-serif;max-width:480px;margin:auto;"">
  <div style=""background:#1a1a2e;padding:24px;border-radius:8px;"">
    <h2 style=""color:#e94560;margin:0 0 8px;"">🔒 FolderGuard</h2>
    <p style=""color:#aaa;margin:0 0 24px;font-size:13px;"">Recuperación de acceso</p>
    <div style=""background:#16213e;padding:20px;border-radius:6px;text-align:center;"">
      <p style=""color:#ccc;margin:0 0 12px;font-size:14px;"">Tu código de verificación es:</p>
      <div style=""font-size:36px;font-weight:bold;letter-spacing:12px;color:#e94560;padding:12px 0;"">{code}</div>
      <p style=""color:#888;margin:12px 0 0;font-size:12px;"">Válido por 15 minutos</p>
    </div>
    <p style=""color:#666;font-size:11px;margin:20px 0 0;"">
      Si no solicitaste este código, ignora este mensaje.
      Nadie con acceso legítimo te pedirá este código por teléfono o chat.
    </p>
  </div>
</body>
</html>";

            return new MailMessage
            {
                From       = new MailAddress(_settings.FromAddress, "FolderGuard Security"),
                To         = { toEmail },
                Subject    = $"[FolderGuard] Código de recuperación: {code}",
                Body       = body,
                IsBodyHtml = true
            };
        }
    }

    /// <summary>
    /// Configuración SMTP. Se puede cargar de app.config o de UI (SOLID-D).
    /// </summary>
    public class SmtpSettings
    {
        public string Host        { get; set; } = "smtp.gmail.com";
        public int    Port        { get; set; } = 587;
        public string ? Username    { get; set; }
        public string ? Password    { get; set; }
        public string ? FromAddress { get; set; }
        public bool   UseSsl      { get; set; } = true;

        /// <summary>
        /// Preset para Gmail. El Password debe ser una "Contraseña de aplicación" de Google.
        /// Ver: https://myaccount.google.com/apppasswords
        /// </summary>
        public static SmtpSettings ForGmail(string gmailAddress, string appPassword)
        {
            return new SmtpSettings
            {
                Host        = "smtp.gmail.com",
                Port        = 587,
                Username    = gmailAddress,
                Password    = appPassword,
                FromAddress = gmailAddress,
                UseSsl      = true
            };
        }

        /// <summary>Preset para Outlook / Hotmail.</summary>
        public static SmtpSettings ForOutlook(string outlookAddress, string password)
        {
            return new SmtpSettings
            {
                Host        = "smtp-mail.outlook.com",
                Port        = 587,
                Username    = outlookAddress,
                Password    = password,
                FromAddress = outlookAddress,
                UseSsl      = true
            };
        }
    }
}
