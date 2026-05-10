using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using FolderGuard.Business.Helpers;
using FolderGuard.Business.Interfaces;

namespace FolderGuard.UI.Forms
{
    /// <summary>
    /// Formulario de configuración inicial del PIN y email de recuperación.
    /// Refactorizado para mejorar UX y adaptabilidad (DPI/Escalado).
    /// </summary>
    public class SetupForm : BaseForm
    {
        private readonly IAuthenticationService _authService;
        private readonly ConfigRepository       _repo;

        private TextBox _txtPin = null!;
        private TextBox _txtPinConfirm = null!;
        private TextBox _txtEmail = null!;
        private TextBox _txtSmtpUser = null!;
        private TextBox _txtSmtpPass = null!;
        private TextBox _txtSmtpHost = null!;
        private NumericUpDown _nudPort = null!;
        private Button _btnSave = null!;
        private Label  _lblError = null!;
        private FlowLayoutPanel _mainContainer = null!;

        public SetupForm(IAuthenticationService authService, ConfigRepository repo)
        {
            _authService = authService;
            _repo        = repo;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text            = "FolderGuard — Configuración inicial";
            ClientSize      = new Size(480, 680); 
            MinimumSize     = new Size(450, 600);
            AutoScroll      = true;

            // Contenedor principal con Scroll y Layout Automático
            _mainContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(35),
                AutoScroll = true,
                BackColor = BgDark
            };
            Controls.Add(_mainContainer);

            // ── Cabecera ────────────────────────────────────────────
            if (AppLogo != null)
            {
                var picLogo = new PictureBox
                {
                    Image = AppLogo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(100, 100),
                    Margin = new Padding(0, 0, 0, 15)
                };
                _mainContainer.Controls.Add(picLogo);
            
                var lblTitle = new Label
                {
                    Text = "FolderGuard",
                    Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                    ForeColor = AccentRed,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 5)
                };
                _mainContainer.Controls.Add(lblTitle);
            }
            else
            {
                var lblLogo = new Label
                {
                    Text = "🔒 FolderGuard",
                    Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                    ForeColor = AccentRed,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 5)
                };
                _mainContainer.Controls.Add(lblLogo);
            }

            var lblDesc = new Label { 
                Text = "Bienvenido. Configura tu seguridad inicial.", 
                ForeColor = TextMuted,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 25),
                Font = new Font("Segoe UI", 10f)
            };
            _mainContainer.Controls.Add(lblDesc);

            // ── Sección: Seguridad ─────────────────────────────────
            AddSectionHeader("SEGURIDAD DE ACCESO");
            
            _mainContainer.Controls.Add(MakeLabelSimple("PIN de acceso (mín. 4 caracteres)"));
            _txtPin = MakeInputFluid(true);
            _mainContainer.Controls.Add(_txtPin);

            _mainContainer.Controls.Add(MakeLabelSimple("Confirmar PIN"));
            _txtPinConfirm = MakeInputFluid(true);
            _mainContainer.Controls.Add(_txtPinConfirm);

            _mainContainer.Controls.Add(MakeLabelSimple("Email de recuperación"));
            _txtEmail = MakeInputFluid();
            _mainContainer.Controls.Add(_txtEmail);

            _mainContainer.Controls.Add(new Control { Height = 15 }); // Espaciador

            // ── Sección: SMTP ─────────────────────────────
            AddSectionHeader("CONFIGURACIÓN DE NOTIFICACIONES (SMTP)");

            _mainContainer.Controls.Add(MakeLabelSimple("Servidor SMTP"));
            _txtSmtpHost = MakeInputFluid();
            _txtSmtpHost.Text = "smtp.gmail.com";
            _mainContainer.Controls.Add(_txtSmtpHost);

            _mainContainer.Controls.Add(MakeLabelSimple("Puerto"));
            _nudPort = new NumericUpDown
            {
                Width = 120,
                Height = 32,
                Minimum = 1, Maximum = 65535, Value = 587,
                BackColor = BgInput, ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 12)
            };
            _mainContainer.Controls.Add(_nudPort);

            _mainContainer.Controls.Add(MakeLabelSimple("Usuario SMTP (tu email)"));
            _txtSmtpUser = MakeInputFluid();
            _mainContainer.Controls.Add(_txtSmtpUser);

            _mainContainer.Controls.Add(MakeLabelSimple("Contraseña / App Password"));
            _txtSmtpPass = MakeInputFluid(true);
            _mainContainer.Controls.Add(_txtSmtpPass);

            // ── Footer: Botón y Errores ──────────────────────────────
            _lblError = new Label { 
                ForeColor = Color.FromArgb(255, 100, 100), 
                AutoSize = true, 
                Margin = new Padding(0, 0, 0, 0), // Sin margen para que el botón suba
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                Text = ""
            };
            _mainContainer.Controls.Add(_lblError);

            _btnSave = MakeButton("COMENZAR AHORA  →", 0, 0, 260, 42); // Un poco más alto para mejor click-target
            _btnSave.Margin = new Padding(75, 10, 0, 80); // Mayor margen inferior (80px) para "respiración" visual
            _btnSave.Click += OnSave;
            _mainContainer.Controls.Add(_btnSave);
        }

        private void AddSectionHeader(string title)
        {
            var lbl = new Label {
                Text = title,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = AccentRed,
                Margin = new Padding(0, 10, 0, 5),
                AutoSize = true
            };
            _mainContainer.Controls.Add(lbl);
            
            var line = new Panel { 
                BackColor = BorderColor, 
                Size = new Size(410, 1),
                Margin = new Padding(0, 0, 0, 15)
            };
            _mainContainer.Controls.Add(line);
        }

        private Label MakeLabelSimple(string text)
        {
            return new Label { 
                Text = text, 
                AutoSize = true, 
                Margin = new Padding(0, 5, 0, 2),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = TextPrimary
            };
        }

        private TextBox MakeInputFluid(bool password = false)
        {
            var tb = MakeInput(0, 0, 410, password); 
            tb.Margin = new Padding(0, 0, 0, 12);
            return tb;
        }

        private async void OnSave(object sender, EventArgs e)
        {
            if (_btnSave.Enabled == false) return;

            _lblError.Text = "";
            string originalText = _btnSave.Text;

            try
            {
                if (string.IsNullOrWhiteSpace(_txtPin.Text) || _txtPin.Text.Length < 4)
                    throw new Exception("El PIN debe tener al menos 4 caracteres.");

                if (_txtPin.Text != _txtPinConfirm.Text)
                    throw new Exception("Los PINs no coinciden.");

                if (string.IsNullOrWhiteSpace(_txtEmail.Text))
                    throw new Exception("Ingresa un email de recuperación.");

                if (string.IsNullOrWhiteSpace(_txtSmtpUser.Text) || string.IsNullOrWhiteSpace(_txtSmtpPass.Text))
                    throw new Exception("Completa la configuración SMTP.");

                // UX: Estado de carga
                _btnSave.Enabled = false;
                _btnSave.Text = "CONFIGURANDO...";
                _btnSave.BackColor = Color.FromArgb(60, 60, 80);
                Cursor = Cursors.WaitCursor;

                // Pequeño delay para feedback visual
                await Task.Delay(600);

                // Guardar PIN + email via AuthService
                _authService.SetupPin(_txtPin.Text, _txtEmail.Text);

                // Persistir settings SMTP en config adicional
                SaveSmtpSettings();

                MessageBox.Show(
                    "✅ FolderGuard configurado correctamente.\nAhora puedes proteger tus carpetas.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reemplazar esta ventana por la principal
                var main = new MainForm(
                    BuildServices(),
                    BuildAuthService(),
                    BuildRecoveryService());
                main.Show();
                Hide();
                main.FormClosed += (s, ev) => Close();
            }
            catch (Exception ex)
            {
                _lblError.Text = "⚠ " + ex.Message;
                _btnSave.Enabled = true;
                _btnSave.Text = originalText;
                _btnSave.BackColor = AccentRed;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void SaveSmtpSettings()
        {
            var settings = new Business.Services.SmtpSettings
            {
                Host        = _txtSmtpHost.Text.Trim(),
                Port        = (int)_nudPort.Value,
                Username    = _txtSmtpUser.Text.Trim(),
                Password    = _txtSmtpPass.Text,
                FromAddress = _txtSmtpUser.Text.Trim(),
                UseSsl      = true
            };
            _repo.SaveSmtpSettings(settings);
        }

        private Business.Services.FolderProtectionService BuildServices()
        {
            var authSvc = BuildAuthService();
            return new Business.Services.FolderProtectionService(_repo, authSvc);
        }

        private Business.Interfaces.IAuthenticationService BuildAuthService() =>
            new Business.Services.AuthenticationService(_repo);

        private Business.Interfaces.IRecoveryService BuildRecoveryService()
        {
            var smtpSettings = _repo.LoadSmtpSettings();
            Business.Interfaces.IEmailService emailSvc = new Business.Services.EmailService(smtpSettings);
            return new Business.Services.RecoveryService(BuildAuthService(), emailSvc, _repo);
        }
    }
}
