using System;
using System.Drawing;
using System.Windows.Forms;
using FolderGuard.Business.Interfaces;

namespace FolderGuard.UI.Forms
{
    /// <summary>
    /// Formulario para cambiar el PIN desde el panel principal.
    /// Requiere el PIN actual antes de permitir el cambio.
    /// </summary>
    public class ChangePinForm : BaseForm
    {
        private readonly IAuthenticationService _authService;

        private TextBox _txtCurrent = null!;
        private TextBox _txtNew = null!;
        private TextBox _txtConfirm = null!;
        private Button  _btnChange = null!;
        private Button  _btnCancel = null!;
        private Label   _lblError = null!;
        private Label   _lblSuccess = null!;

        public ChangePinForm(IAuthenticationService authService)
        {
            _authService = authService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text            = "Cambiar PIN de seguridad";
            ClientSize      = new Size(400, 480);
            MinimumSize     = new Size(380, 450);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ShowInTaskbar   = false;
            StartPosition   = FormStartPosition.CenterParent;

            var mainContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(30, 20, 30, 20),
                AutoScroll = true
            };
            Controls.Add(mainContainer);

            // Icono
            if (AppLogo != null)
            {
                var picLogo = new PictureBox
                {
                    Image = AppLogo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(80, 80),
                    Margin = new Padding(130, 0, 130, 10)
                };
                mainContainer.Controls.Add(picLogo);
            }
            else
            {
                mainContainer.Controls.Add(new Label
                {
                    Text = "🔑",
                    Width = 340,
                    Height = 50,
                    Font = new Font("Segoe UI", 28f),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = AccentRed,
                    Margin = new Padding(0, 0, 0, 10)
                });
            }

            // Título
            mainContainer.Controls.Add(new Label
            {
                Text      = "Actualizar PIN de acceso",
                Width     = 340,
                AutoSize  = true,
                ForeColor = TextPrimary,
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin    = new Padding(0, 0, 0, 25)
            });

            // ── Campos ───────────────────────────────────────────────
            mainContainer.Controls.Add(MakeLabel("PIN actual", 0, 0, 340));
            _txtCurrent = MakeInputFluid(true);
            mainContainer.Controls.Add(_txtCurrent);

            mainContainer.Controls.Add(MakeLabel("Nuevo PIN", 0, 0, 340));
            _txtNew = MakeInputFluid(true);
            mainContainer.Controls.Add(_txtNew);

            mainContainer.Controls.Add(MakeLabel("Confirmar nuevo PIN", 0, 0, 340));
            _txtConfirm = MakeInputFluid(true);
            _txtConfirm.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) ChangePin(); };
            mainContainer.Controls.Add(_txtConfirm);

            // ── Mensajes ─────────────────────────────────────────────
            _lblError = new Label
            {
                Width     = 340,
                AutoSize  = true,
                ForeColor = Color.FromArgb(255, 100, 100),
                Font      = new Font("Segoe UI", 9f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin    = new Padding(0, 5, 0, 5),
                Text      = ""
            };
            mainContainer.Controls.Add(_lblError);

            _lblSuccess = new Label
            {
                Width     = 340,
                AutoSize  = true,
                ForeColor = Color.FromArgb(80, 200, 120),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin    = new Padding(0, 0, 0, 15),
                Text      = ""
            };
            mainContainer.Controls.Add(_lblSuccess);

            // ── Botones ──────────────────────────────────────────────
            var buttonPanel = new FlowLayoutPanel
            {
                Width = 340,
                Height = 50,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0, 10, 0, 0)
            };

            _btnChange = MakeButton("Actualizar PIN", 0, 0, 160, 40);
            _btnChange.Click += (s, e) => ChangePin();
            buttonPanel.Controls.Add(_btnChange);

            _btnCancel = MakeButton("Cancelar", 0, 0, 160, 40, secondary: true);
            _btnCancel.Margin = new Padding(10, 0, 0, 0);
            _btnCancel.Click += (s, e) => Close();
            buttonPanel.Controls.Add(_btnCancel);

            mainContainer.Controls.Add(buttonPanel);

            _txtCurrent.Focus();
        }

        private TextBox MakeInputFluid(bool password = false)
        {
            var tb = MakeInput(0, 0, 320, password);
            tb.Margin = new Padding(0, 0, 0, 15);
            return tb;
        }

        private void ChangePin()
        {
            _lblError.Text   = "";
            _lblSuccess.Text = "";

            if (_txtNew.Text != _txtConfirm.Text)
            {
                _lblError.Text = "Los nuevos PINs no coinciden.";
                return;
            }

            try
            {
                _authService.ChangePin(_txtCurrent.Text, _txtNew.Text);
                _lblSuccess.Text     = "✓ PIN cambiado correctamente.";
                _btnChange.Enabled   = false;
                _txtCurrent.Enabled  = false;
                _txtNew.Enabled      = false;
                _txtConfirm.Enabled  = false;

                // Cerrar automáticamente después de 1.5 s
                var t = new Timer { Interval = 1500 };
                t.Tick += (s, e) => { t.Stop(); Close(); };
                t.Start();
            }
            catch (Exception ex)
            {
                _lblError.Text = "⚠ " + ex.Message;
                _txtCurrent.Clear();
                _txtCurrent.Focus();
            }
        }

        private Label CenteredLabel(string text, int y,
            float size = 9.5f, bool bold = false, bool muted = false)
        {
            return new Label
            {
                Text      = text,
                Location  = new Point(0, y),
                Width     = 360,
                AutoSize  = false,
                ForeColor = muted ? TextMuted : TextPrimary,
                Font      = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter
            };
        }
    }
}
