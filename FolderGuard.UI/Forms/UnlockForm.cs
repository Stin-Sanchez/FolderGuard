using System;
using System.Drawing;
using System.Windows.Forms;
using FolderGuard.Business.Services;
using FolderGuard.Entities;

namespace FolderGuard.UI.Forms
{
    /// <summary>
    /// Diálogo modal para desbloquear una carpeta específica ingresando el PIN.
    /// </summary>
    public class UnlockForm : BaseForm
    {
        private readonly ProtectedFolder         _folder;
        private readonly FolderProtectionService _folderService;

        private TextBox _txtPin = null!;
        private Button  _btnUnlock = null!;
        private Button  _btnCancel = null!;
        private Label   _lblError = null!;

        public UnlockForm(ProtectedFolder folder, FolderProtectionService folderService)
        {
            _folder        = folder;
            _folderService = folderService;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text            = "Desbloquear carpeta";
            ClientSize      = new Size(400, 380);
            MinimumSize     = new Size(380, 360);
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
                    Size = new Size(90, 90),
                    Margin = new Padding(125, 0, 125, 10)
                };
                mainContainer.Controls.Add(picLogo);
            }
            else
            {
                mainContainer.Controls.Add(new Label
                {
                    Text = "🔒",
                    Width = 340,
                    Height = 50,
                    Font = new Font("Segoe UI", 32f),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = AccentRed,
                    Margin = new Padding(0, 0, 0, 10)
                });
            }

            // Título/Nombre carpeta
            var lblName = new Label
            {
                Text = _folder.DisplayName,
                Width = 340,
                AutoSize = true,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 5)
            };
            mainContainer.Controls.Add(lblName);

            // Subtítulo
            var lblDesc = new Label
            {
                Text = "Ingresa tu PIN de seguridad para abrir esta carpeta.",
                Width = 340,
                AutoSize = true,
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 9.5f),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 20)
            };
            mainContainer.Controls.Add(lblDesc);

            // Input PIN
            _txtPin = MakeInput(0, 0, 320, password: true);
            _txtPin.Font      = new Font("Segoe UI", 16f, FontStyle.Bold);
            _txtPin.Height    = 45;
            _txtPin.TextAlign = HorizontalAlignment.Center;
            _txtPin.Margin    = new Padding(10, 0, 0, 10); // Centrado ligero manual
            _txtPin.KeyDown  += (s, e) => { if (e.KeyCode == Keys.Enter) TryUnlock(); };
            mainContainer.Controls.Add(_txtPin);

            // Mensaje de Error
            _lblError = new Label
            {
                Width     = 340,
                AutoSize  = true,
                ForeColor = Color.FromArgb(255, 100, 100),
                Font      = new Font("Segoe UI", 9f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin    = new Padding(0, 5, 0, 20),
                Text      = ""
            };
            mainContainer.Controls.Add(_lblError);

            // ── Botones ──────────────────────────────────────────────
            var buttonPanel = new FlowLayoutPanel
            {
                Width = 340,
                Height = 50,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0, 5, 0, 0)
            };

            _btnUnlock = MakeButton("Desbloquear", 0, 0, 160, 42);
            _btnUnlock.Click += (s, e) => TryUnlock();
            buttonPanel.Controls.Add(_btnUnlock);

            _btnCancel = MakeButton("Cancelar", 0, 0, 160, 42, secondary: true);
            _btnCancel.Margin = new Padding(10, 0, 0, 0);
            _btnCancel.Click += (s, e) => Close();
            buttonPanel.Controls.Add(_btnCancel);

            mainContainer.Controls.Add(buttonPanel);

            _txtPin.Focus();
        }

        private void TryUnlock()
        {
            _lblError.Text = "";

            if (string.IsNullOrWhiteSpace(_txtPin.Text))
            {
                _lblError.Text = "Ingresa el PIN.";
                return;
            }

            try
            {
                bool ok = _folderService.UnlockFolder(_folder.Id, _txtPin.Text);

                if (ok)
                {
                    Close();
                    // Abrir el explorador en la carpeta
                    System.Diagnostics.Process.Start("explorer.exe", _folder.FolderPath);
                }
                else
                {
                    _txtPin.Clear();
                    _lblError.Text = "PIN incorrecto.";

                    if (_folder.IsCurrentlyBlocked)
                    {
                        _lblError.Text = $"Carpeta bloqueada hasta {_folder.BlockedUntil:HH:mm:ss}.";
                        _btnUnlock.Enabled = false;
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                _lblError.Text = ex.Message;
                _btnUnlock.Enabled = false;
            }
        }

        private Label BuildCenteredLabel(string text, int y, bool muted = false)
        {
            var lbl = MakeLabel(text, 0, y, 360, muted);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            return lbl;
        }
    }
}
