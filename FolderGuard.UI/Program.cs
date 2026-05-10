using FolderGuard.Business.Helpers;
using FolderGuard.Business.Interfaces;
using FolderGuard.Business.Services;
using FolderGuard.UI.Forms;
using System;
using System.IO;
using System.Windows.Forms;

namespace FolderGuard.UI
{
    /// <summary>
    /// Punto de entrada. Composition Root: aquí se ensamblan todas las dependencias.
    /// Principio de inversión de dependencias (SOLID-D): la UI depende de interfaces.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ── Composition Root ─────────────────────────────────────────
            // Solo en este lugar se instancian las implementaciones concretas.
            // El resto del sistema depende de IAuthenticationService, etc.

            var repo          = new ConfigRepository();
            var authService   = new AuthenticationService(repo);
            var folderService = new FolderProtectionService(repo, authService);

            // Cargar settings SMTP cifradas desde el repositorio
            SmtpSettings smtpSettings = repo.LoadSmtpSettings();
            IEmailService emailService = new EmailService(smtpSettings);

            var recoveryService = new RecoveryService(authService, emailService, repo);

            // ── Selección de formulario inicial ──────────────────────────
            Form startForm;
            if (!authService.IsConfigured())
            {
                startForm = new SetupForm(authService, repo);
            }
            else
            {
                startForm = new LoginForm(authService, folderService, recoveryService);
            }

            Application.Run(startForm);
        }
    }
}
