using System;
using System.Drawing;
using System.Windows.Forms;
using FolderGuard.Business.Interfaces;

namespace FolderGuard.UI.Forms
{
    /// <summary>
    /// Formulario de autenticación para acceder a la aplicación.
    /// </summary>
    public class LoginForm : BaseForm
    {
        private readonly IAuthenticationService _authService;
        private readonly IFolderProtectionService _folderService;
        private readonly IRecoveryService _recoveryService;

        private TextBox _txtPin = null!;
        private Button _btnLogin = null!;
        private LinkLabel _lnkRecover = null!;
        private Label _lblError = null!;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="LoginForm"/>.
        /// </summary>
        public LoginForm(
            IAuthenticationService authService, 
            IFolderProtectionService folderService,
            IRecoveryService recoveryService)
        {
            _authService = authService;
            _folderService = folderService;
            _recoveryService = recoveryService;
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa los componentes visuales del formulario.
        /// </summary>
        private void InitializeComponent()
        {
            Text = "FolderGuard — Acceso";
            ClientSize = new Size(420, 620);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var container = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(45, 40, 45, 40),
                BackColor = BgDark
            };
            Controls.Add(container);

            if (AppLogo != null)
            {
                var picLogo = new PictureBox
                {
                    Image = AppLogo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(160, 160),
                    Margin = new Padding(85, 0, 85, 15)
                };
                container.Controls.Add(picLogo);
            }
            else
            {
                container.Controls.Add(new Label
                {
                    Text = "🔒",
                    Font = new Font("Segoe UI", 52f),
                    ForeColor = AccentRed,
                    Size = new Size(330, 100),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(0, 0, 0, 15)
                });
            }

            container.Controls.Add(new Label
            {
                Text = "FOLDERGUARD",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Size = new Size(330, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 35)
            });

            container.Controls.Add(new Label
            {
                Text = "Introduce tu PIN de seguridad",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = TextMuted,
                Size = new Size(330, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 5)
            });

            _txtPin = MakeInput(0, 0, 330, password: true);
            _txtPin.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
            _txtPin.Height = 60;
            _txtPin.TextAlign = HorizontalAlignment.Center;
            _txtPin.Margin = new Padding(0, 5, 0, 15);
            _txtPin.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { _ = AttemptLogin(); } };
            container.Controls.Add(_txtPin);

            _lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(255, 120, 120),
                Size = new Size(330, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 10)
            };
            container.Controls.Add(_lblError);

            _btnLogin = MakeButton("ACCEDER AHORA  →", 0, 0, 330, 50);
            _btnLogin.Click += (s, e) => { _ = AttemptLogin(); };
            container.Controls.Add(_btnLogin);

            _lnkRecover = MakeLink("¿Olvidaste tu PIN de acceso?", 0, 0);
            _lnkRecover.Margin = new Padding(0, 30, 0, 0);
            _lnkRecover.Width = 330;
            _lnkRecover.TextAlign = ContentAlignment.MiddleCenter;
            _lnkRecover.LinkClicked += (s, e) => {
                var recovery = new RecoveryForm(_recoveryService, _authService);
                recovery.ShowDialog(this);
            };
            container.Controls.Add(_lnkRecover);

            _txtPin.Focus();
        }

        /// <summary>
        /// Intenta realizar el inicio de sesión validando el PIN ingresado.
        /// </summary>
        private async System.Threading.Tasks.Task AttemptLogin()
        {
            if (_btnLogin.Enabled == false) return;
            if (string.IsNullOrWhiteSpace(_txtPin.Text)) return;

            _lblError.Text = "";
            _btnLogin.Enabled = false;
            _btnLogin.Text = "VERIFICANDO...";
            _btnLogin.BackColor = Color.FromArgb(45, 45, 65);
            Cursor = Cursors.WaitCursor;

            await System.Threading.Tasks.Task.Delay(600); 

            if (_authService.ValidatePin(_txtPin.Text))
            {
                var main = new MainForm(
                    (Business.Services.FolderProtectionService)_folderService, 
                    _authService, 
                    _recoveryService);
                main.Show();
                this.Hide();
                main.FormClosed += (s, e) => this.Close();
            }
            else
            {
                _lblError.Text = "⚠ PIN incorrecto. Intenta de nuevo.";
                _txtPin.Clear();
                _txtPin.Focus();
                _btnLogin.Enabled = true;
                _btnLogin.Text = "ACCEDER AHORA  →";
                _btnLogin.BackColor = AccentRed;
            }
            Cursor = Cursors.Default;
        }
    }
}
