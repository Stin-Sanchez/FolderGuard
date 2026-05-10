using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FolderGuard.Business.Interfaces;
using FolderGuard.Business.Services;
using FolderGuard.Entities;

namespace FolderGuard.UI.Forms
{
    /// <summary>
    /// Pantalla principal: lista de carpetas protegidas con acciones de bloqueo/desbloqueo.
    /// Implementa Observer Pattern mediante eventos de WinForms.
    /// </summary>
    public class MainForm : BaseForm
    {
        private readonly FolderProtectionService _folderService;
        private readonly IAuthenticationService _authService;
        private readonly IRecoveryService _recoveryService;

        private ListView _listView = null!;
        private Button _btnAdd = null!;
        private Button _btnRemove = null!;
        private Button _btnLockAll = null!;
        private Button _btnChangePin = null!;
        private Label _lblStatus = null!;
        private StatusStrip _statusBar = null!;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="MainForm"/>.
        /// </summary>
        public MainForm(
            FolderProtectionService folderService,
            IAuthenticationService authService,
            IRecoveryService recoveryService)
        {
            _folderService = folderService;
            _authService = authService;
            _recoveryService = recoveryService;
            InitializeComponent();
            RefreshList();
        }

        /// <summary>
        /// Inicializa los componentes visuales del formulario.
        /// </summary>
        private void InitializeComponent()
        {
            Text = "FolderGuard — Panel de control";
            ClientSize = new Size(800, 550);
            MinimumSize = new Size(600, 400);
            FormBorderStyle = FormBorderStyle.Sizable; 
            MaximizeBox = true; 

            // ── Header bar ────────────────────────────────────────────
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75, 
                BackColor = BgCard,
                Padding = new Padding(20, 0, 20, 0)
            };

            if (AppLogo != null)
            {
                var picLogo = new PictureBox
                {
                    Image = AppLogo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(55, 55),
                    Location = new Point(20, 10)
                };
                header.Controls.Add(picLogo);

                var lblTitle = new Label
                {
                    Text = "FolderGuard",
                    ForeColor = AccentRed,
                    Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(85, 18)
                };
                header.Controls.Add(lblTitle);
            }
            else
            {
                var lblTitle = new Label
                {
                    Text = "🔒 FolderGuard",
                    ForeColor = AccentRed,
                    Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(20, 18)
                };
                header.Controls.Add(lblTitle);
            }

            var headerButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 18, 0, 0) 
            };

            _btnChangePin = MakeButton("Cambiar PIN", 0, 0, 140, 38, secondary: true);
            _btnChangePin.Margin = new Padding(12, 0, 0, 0); 
            _btnChangePin.Click += (s, e) => ShowChangePin();
            headerButtons.Controls.Add(_btnChangePin);

            _btnLockAll = MakeButton("Bloquear todo", 0, 0, 140, 38, secondary: true);
            _btnLockAll.Margin = new Padding(0, 0, 0, 0);
            _btnLockAll.Click += (s, e) => LockAll();
            headerButtons.Controls.Add(_btnLockAll);
            
            header.Controls.Add(headerButtons);

            // ── Status bar (Bottom) ───────────────────────────────────
            _statusBar = new StatusStrip
            {
                BackColor = BgCard,
                ForeColor = TextMuted,
                SizingGrip = true,
                Padding = new Padding(1, 0, 14, 0)
            };
            _statusBar.Items.Add(new ToolStripStatusLabel("Listo") { Margin = new Padding(5, 3, 0, 3) });
            Controls.Add(_statusBar);

            // ── ListView (Fill) ───────────────────────────────────────
            _listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                BackColor = BgDark,
                ForeColor = TextPrimary,
                BorderStyle = BorderStyle.None,
                MultiSelect = false,
                Font = new Font("Segoe UI", 10.5f), 
                HeaderStyle = ColumnHeaderStyle.Nonclickable, 
                HideSelection = false
            };

            _listView.Columns.Add("Estado", 125);
            _listView.Columns.Add("Nombre", 220);
            _listView.Columns.Add("Ruta de la Carpeta", 420);
            _listView.Columns.Add("Último acceso", 160);

            _listView.DoubleClick += OnFolderDoubleClick;
            Controls.Add(_listView);

            // ── Toolbar (Top) ─────────────────────────────────────────
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65, 
                BackColor = BgDark,
                Padding = new Padding(20, 12, 20, 12)
            };

            var toolbarButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = false
            };

            _btnAdd = MakeButton("+ Agregar carpeta", 0, 0, 180, 40);
            _btnAdd.Margin = new Padding(0, 0, 15, 0); 
            _btnAdd.Click += (s, e) => AddFolder();
            toolbarButtons.Controls.Add(_btnAdd);

            _btnRemove = MakeButton("Quitar protección", 0, 0, 170, 40, secondary: true);
            _btnRemove.Margin = new Padding(0, 0, 20, 0);
            _btnRemove.Click += (s, e) => RemoveFolder();
            toolbarButtons.Controls.Add(_btnRemove);

            _lblStatus = MakeLabel("", 0, 0, 360, muted: true);
            _lblStatus.Margin = new Padding(0, 10, 0, 0); 
            _lblStatus.AutoSize = true;
            toolbarButtons.Controls.Add(_lblStatus);

            toolbar.Controls.Add(toolbarButtons);
            Controls.Add(toolbar);

            Controls.Add(header);

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.L) LockAll();
            };
        }

        private void AddFolder()
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Selecciona la carpeta a proteger",
                ShowNewFolderButton = false
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            var name = Microsoft.VisualBasic.Interaction.InputBox(
                "Nombre descriptivo para la carpeta (opcional):",
                "FolderGuard",
                System.IO.Path.GetFileName(dlg.SelectedPath));

            try
            {
                _folderService.AddFolder(dlg.SelectedPath, name);
                RefreshList();
                SetStatus($"Carpeta agregada: {name}");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void RemoveFolder()
        {
            if (_listView.SelectedItems.Count == 0) return;
            var id = _listView.SelectedItems[0].Tag?.ToString();
            if (id == null) return;

            var folder = _folderService.GetFolder(id);
            var confirm = MessageBox.Show(
                $"¿Quitar la protección de '{folder?.DisplayName}'?\n(La carpeta no se elimina del disco)",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _folderService.RemoveFolder(id);
            RefreshList();
            SetStatus("Protección eliminada.");
        }

        private void OnFolderDoubleClick(object sender, EventArgs e)
        {
            if (_listView.SelectedItems.Count == 0) return;
            var id = _listView.SelectedItems[0].Tag?.ToString();
            if (id == null) return;
            var folder = _folderService.GetFolder(id);
            if (folder == null) return;

            if (folder.IsLocked)
            {
                ShowUnlockDialog(folder);
            }
            else
            {
                var result = MessageBox.Show(
                    $"'{folder.DisplayName}' está desbloqueada.\n\n¿Qué deseas hacer?",
                    "FolderGuard",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);

                if (result == DialogResult.Yes)
                    System.Diagnostics.Process.Start("explorer.exe", folder.FolderPath);
                else if (result == DialogResult.No)
                {
                    try
                    {
                        _folderService.LockFolder(folder.Id);
                        RefreshList();
                        SetStatus($"'{folder.DisplayName}' bloqueada.");
                    }
                    catch (Exception ex) { ShowError(ex.Message); }
                }
            }
        }

        private void ShowUnlockDialog(ProtectedFolder folder)
        {
            if (folder.IsCurrentlyBlocked)
            {
                ShowError($"Carpeta bloqueada hasta {folder.BlockedUntil:HH:mm:ss}.");
                return;
            }

            var unlockForm = new UnlockForm(folder, _folderService);
            unlockForm.ShowDialog(this);
            RefreshList();
        }

        private void LockAll()
        {
            _folderService.LockAllFolders();
            RefreshList();
            SetStatus("Todas las carpetas bloqueadas.");
        }

        private void ShowChangePin()
        {
            var changePinForm = new ChangePinForm(_authService);
            changePinForm.ShowDialog(this);
        }

        private void RefreshList()
        {
            _listView.Items.Clear();
            var folders = _folderService.GetAllFolders().ToList();

            foreach (var f in folders)
            {
                string estado = f.IsCurrentlyBlocked ? "⛔ Bloq." :
                                f.IsLocked ? "🔒 Cerrado" : "🔓 Abierto";

                var item = new ListViewItem(estado);
                item.SubItems.Add(f.DisplayName);
                item.SubItems.Add(f.FolderPath);
                item.SubItems.Add(f.LastAccessedAt.HasValue
                    ? f.LastAccessedAt.Value.ToString("dd/MM/yyyy HH:mm")
                    : "Nunca");
                item.Tag = f.Id;
                item.ForeColor = f.IsCurrentlyBlocked ? Color.FromArgb(255, 80, 80) :
                                 f.IsLocked ? TextMuted : Color.FromArgb(80, 200, 120);

                _listView.Items.Add(item);
            }

            var locked = folders.Count(f => f.IsLocked);
            var unlocked = folders.Count - locked;
            SetStatus($"{folders.Count} carpetas · {locked} cerradas · {unlocked} abiertas");
        }

        private void SetStatus(string msg) =>
            _statusBar.Items[0].Text = msg;

        private void ShowError(string msg) =>
            MessageBox.Show(msg, "FolderGuard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
