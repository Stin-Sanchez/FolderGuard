using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using FolderGuard.Business.Interfaces;

namespace FolderGuard.UI.Forms
{
    /// <summary>
    /// Asistente de recuperación de contraseña en pasos secuenciales.
    /// </summary>
    public class RecoveryForm : BaseForm
    {
        private readonly IRecoveryService       _recoveryService;
        private readonly IAuthenticationService _authService;

        private FlowLayoutPanel _panelStep1 = null!;
        private FlowLayoutPanel _panelStep2 = null!;
        private FlowLayoutPanel _panelStep3 = null!;
        private FlowLayoutPanel _panelSuccess = null!;
        
        private TextBox _txtEmail = null!;
        private Button  _btnSendCode = null!;
        private Label   _lblError1 = null!;

        private readonly TextBox[] _codeDigits = new TextBox[6];
        private Button  _btnVerifyCode = null!;
        private Label   _lblError2 = null!, _lblCodeInfo = null!;
        private Label   _lblCountdown = null!;
        private Timer?  _countdownTimer;
        private int     _secondsRemaining = 900; 

        private TextBox _txtNewPin = null!, _txtNewPinConfirm = null!;
        private Button  _btnResetPin = null!;
        private Label   _lblError3 = null!;

        private string _verifiedCode = string.Empty;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="RecoveryForm"/>.
        /// </summary>
        public RecoveryForm(IRecoveryService recoveryService, IAuthenticationService authService)
        {
            _recoveryService = recoveryService;
            _authService     = authService;
            InitializeComponent();
            ShowStep(1);
        }

        /// <summary>
        /// Inicializa los componentes visuales del formulario.
        /// </summary>
        private void InitializeComponent()
        {
            Text            = "FolderGuard — Recuperar acceso";
            ClientSize      = new Size(420, 480);
            MinimumSize     = new Size(400, 450);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ShowInTaskbar   = false;
            StartPosition   = FormStartPosition.CenterParent;

            BuildStep1();
            BuildStep2();
            BuildStep3();
            BuildStepSuccess();

            Controls.Add(_panelStep1);
            Controls.Add(_panelStep2);
            Controls.Add(_panelStep3);
            Controls.Add(_panelSuccess);
        }

        private void BuildStep1()
        {
            _panelStep1 = BuildStepPanel();
            _panelStep1.Controls.Add(IconLabel("📧"));
            _panelStep1.Controls.Add(TitleLabel("Recuperar acceso"));
            _panelStep1.Controls.Add(DescLabel("Ingresa el email que registraste para recibir el código."));
            _panelStep1.Controls.Add(FieldLabel("Email de recuperación"));
            
            _txtEmail = MakeInput(0, 0, 360);
            _txtEmail.Margin = new Padding(0, 0, 0, 10);
            _txtEmail.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) await SendCode(); };
            _panelStep1.Controls.Add(_txtEmail);

            _lblError1 = ErrorLabel();
            _panelStep1.Controls.Add(_lblError1);

            _btnSendCode = MakeButton("Enviar código", 0, 0, 360, 42);
            _btnSendCode.Margin = new Padding(0, 10, 0, 30);
            _btnSendCode.Click += async (s, e) => await SendCode();
            _panelStep1.Controls.Add(_btnSendCode);
            _panelStep1.Controls.Add(StepLabel("Paso 1 de 3"));
        }

        private async Task SendCode()
        {
            if (!_btnSendCode.Enabled) return;
            _lblError1.Text = "";
            if (string.IsNullOrWhiteSpace(_txtEmail.Text)) { _lblError1.Text = "Ingresa tu email."; return; }

            _btnSendCode.Enabled = false;
            _btnSendCode.Text = "ENVIANDO CÓDIGO...";
            Cursor = Cursors.WaitCursor;

            try
            {
                await Task.Delay(500);
                _recoveryService.InitiateRecovery(_txtEmail.Text.Trim());
                _lblCodeInfo.Text = $"Código enviado a: {_txtEmail.Text.Trim()}";
                StartCountdown();
                ShowStep(2);
            }
            catch (Exception ex) { _lblError1.Text = "⚠ " + ex.Message; }
            finally { _btnSendCode.Enabled = true; _btnSendCode.Text = "Enviar código"; Cursor = Cursors.Default; }
        }

        private void BuildStep2()
        {
            _panelStep2 = BuildStepPanel();
            _panelStep2.Controls.Add(IconLabel("🔑"));
            _panelStep2.Controls.Add(TitleLabel("Revisa tu bandeja"));
            _lblCodeInfo = DescLabel("");
            _panelStep2.Controls.Add(_lblCodeInfo);

            var codeContainer = new FlowLayoutPanel { Width = 360, Height = 65, FlowDirection = FlowDirection.LeftToRight };
            int boxW = 45; int gap = 10;
            codeContainer.Padding = new Padding((360 - (boxW * 6 + gap * 5)) / 2, 0, 0, 0);

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                var tb = new TextBox {
                    Width = boxW, Height = 55, MaxLength = 1,
                    BackColor = BgInput, ForeColor = AccentRed,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                    TextAlign = HorizontalAlignment.Center,
                    Margin = new Padding(0, 0, gap, 0)
                };
                tb.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar)) e.Handled = true; };
                tb.TextChanged += (s, e) => { if (tb.Text.Length == 1 && idx < 5) _codeDigits[idx + 1].Focus(); };
                tb.KeyDown += async (s, e) => {
                    if (e.KeyCode == Keys.Back && tb.Text.Length == 0 && idx > 0) _codeDigits[idx - 1].Focus();
                    if (e.KeyCode == Keys.Enter) await VerifyCode();
                };
                _codeDigits[i] = tb;
                codeContainer.Controls.Add(tb);
            }
            _panelStep2.Controls.Add(codeContainer);
            _lblCountdown = DescLabel("");
            _panelStep2.Controls.Add(_lblCountdown);
            _lblError2 = ErrorLabel();
            _panelStep2.Controls.Add(_lblError2);

            _btnVerifyCode = MakeButton("Verificar código", 0, 0, 360, 42);
            _btnVerifyCode.Click += async (s, e) => await VerifyCode();
            _panelStep2.Controls.Add(_btnVerifyCode);

            var lnkBack = new LinkLabel { Text = "← Volver", AutoSize = true, ForeColor = AccentRed, LinkColor = AccentRed, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(0, 10, 0, 15) };
            lnkBack.LinkClicked += (s, e) => { _countdownTimer?.Stop(); ShowStep(1); };
            _panelStep2.Controls.Add(lnkBack);
            _panelStep2.Controls.Add(StepLabel("Paso 2 de 3"));
        }

        private async Task VerifyCode()
        {
            if (!_btnVerifyCode.Enabled) return;
            _lblError2.Text = "";
            string code = "";
            foreach (var tb in _codeDigits) { if(tb != null) code += tb.Text; }
            if (code.Length < 6) { _lblError2.Text = "Ingresa los 6 dígitos."; return; }

            _btnVerifyCode.Enabled = false;
            _btnVerifyCode.Text = "VERIFICANDO...";
            Cursor = Cursors.WaitCursor;

            await Task.Delay(500);
            if (_recoveryService.ValidateCode(code)) { _verifiedCode = code; _countdownTimer?.Stop(); ShowStep(3); }
            else { _lblError2.Text = "⚠ Código inválido."; foreach (var tb in _codeDigits) tb?.Clear(); _codeDigits[0].Focus(); }
            
            _btnVerifyCode.Enabled = true;
            _btnVerifyCode.Text = "Verificar código";
            Cursor = Cursors.Default;
        }

        private void StartCountdown()
        {
            _secondsRemaining = 900;
            _countdownTimer?.Stop();
            _countdownTimer = new Timer { Interval = 1000 };
            _countdownTimer.Tick += (s, e) => {
                _secondsRemaining--;
                int m = _secondsRemaining / 60; int s2 = _secondsRemaining % 60;
                _lblCountdown.Text = $"El código expira en {m:00}:{s2:00}";
                if (_secondsRemaining <= 0) { _countdownTimer.Stop(); _lblCountdown.Text = "Expirado."; _btnVerifyCode.Enabled = false; }
            };
            _countdownTimer.Start();
        }

        private void BuildStep3()
        {
            _panelStep3 = BuildStepPanel();
            _panelStep3.Controls.Add(IconLabel("🔐"));
            _panelStep3.Controls.Add(TitleLabel("Establece un nuevo PIN"));
            _panelStep3.Controls.Add(DescLabel("Elige tu nuevo PIN de acceso."));
            _panelStep3.Controls.Add(FieldLabel("Nuevo PIN (mín. 4 caracteres)"));
            _txtNewPin = MakeInput(0, 0, 360, password: true);
            _txtNewPin.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            _txtNewPin.Height = 42;
            _panelStep3.Controls.Add(_txtNewPin);
            _panelStep3.Controls.Add(FieldLabel("Confirmar nuevo PIN"));
            _txtNewPinConfirm = MakeInput(0, 0, 360, password: true);
            _txtNewPinConfirm.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            _txtNewPinConfirm.Height = 42;
            _txtNewPinConfirm.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) await ApplyNewPin(); };
            _panelStep3.Controls.Add(_txtNewPinConfirm);
            _lblError3 = ErrorLabel();
            _panelStep3.Controls.Add(_lblError3);
            _btnResetPin = MakeButton("Cambiar PIN", 0, 0, 360, 42);
            _btnResetPin.Click += async (s, e) => await ApplyNewPin();
            _panelStep3.Controls.Add(_btnResetPin);
            _panelStep3.Controls.Add(StepLabel("Paso 3 de 3"));
        }

        private async Task ApplyNewPin()
        {
            if (!_btnResetPin.Enabled) return;
            _lblError3.Text = "";
            if (_txtNewPin.Text != _txtNewPinConfirm.Text) { _lblError3.Text = "Los PINs no coinciden."; return; }

            _btnResetPin.Enabled = false;
            _btnResetPin.Text = "ACTUALIZANDO...";
            Cursor = Cursors.WaitCursor;
            await Task.Delay(500);

            try { if (_recoveryService.ResetPin(_verifiedCode, _txtNewPin.Text)) ShowStep(4); else _lblError3.Text = "Error al cambiar."; }
            catch (Exception ex) { _lblError3.Text = "⚠ " + ex.Message; }
            finally { _btnResetPin.Enabled = true; _btnResetPin.Text = "Cambiar PIN"; Cursor = Cursors.Default; }
        }

        private void BuildStepSuccess()
        {
            _panelSuccess = BuildStepPanel();
            
            if (AppLogo != null)
            {
                _panelSuccess.Controls.Add(new PictureBox
                {
                    Image = AppLogo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(120, 120),
                    Margin = new Padding(120, 40, 120, 10)
                });
            }
            else
            {
                _panelSuccess.Controls.Add(new Label { Text = "✅", Width = 360, Height = 80, Font = new Font("Segoe UI", 48f), TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 40, 0, 10) });
            }

            _panelSuccess.Controls.Add(TitleLabel("¡Éxito!"));
            _panelSuccess.Controls.Add(DescLabel("PIN cambiado correctamente."));
            var btnClose = MakeButton("Ir al Login", 0, 0, 260, 42);
            btnClose.Margin = new Padding(50, 40, 0, 0);
            btnClose.Click += (s, e) => Close();
            _panelSuccess.Controls.Add(btnClose);
        }

        private void ShowStep(int step)
        {
            _panelStep1.Visible = (step == 1); _panelStep2.Visible = (step == 2);
            _panelStep3.Visible = (step == 3); _panelSuccess.Visible = (step == 4);
            if (step == 2) _codeDigits[0].Focus();
            if (step == 3) _txtNewPin.Focus();
        }

        private FlowLayoutPanel BuildStepPanel() => new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(30, 20, 30, 20), BackColor = BgDark, Visible = false };
        
        private Control IconLabel(string icon)
        {
            if (AppLogo != null)
            {
                return new PictureBox
                {
                    Image = AppLogo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(80, 80),
                    Margin = new Padding(140, 0, 140, 10)
                };
            }
            return new Label { Text = icon, Width = 360, Height = 50, Font = new Font("Segoe UI", 32f), TextAlign = ContentAlignment.MiddleCenter, ForeColor = AccentRed, Margin = new Padding(0, 0, 0, 10) };
        }
        private Label TitleLabel(string text) => new Label { Text = text, Width = 360, AutoSize = true, ForeColor = TextPrimary, Font = new Font("Segoe UI", 14f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 0, 0, 5) };
        private Label DescLabel(string text) => new Label { Text = text, Width = 360, AutoSize = true, ForeColor = TextMuted, Font = new Font("Segoe UI", 9.5f), TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 0, 0, 25) };
        private Label FieldLabel(string text) => new Label { Text = text, Width = 360, AutoSize = true, ForeColor = TextPrimary, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(0, 0, 0, 5) };
        private Label ErrorLabel() => new Label { Text = "", Width = 360, AutoSize = true, ForeColor = Color.FromArgb(255, 100, 100), Font = new Font("Segoe UI", 9f, FontStyle.Italic), TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 5, 0, 5) };
        private Label StepLabel(string text) => new Label { Text = text, Width = 360, AutoSize = true, ForeColor = TextMuted, Font = new Font("Segoe UI", 8.5f), TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 10, 0, 0) };

        /// <summary>
        /// Libera los recursos utilizados por el formulario.
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e) { _countdownTimer?.Stop(); base.OnFormClosed(e); }
    }
}
