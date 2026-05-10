using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


namespace FolderGuard.UI.Forms
{
    /// <summary>
    /// Formulario base con tema oscuro aplicado.
    /// Template Method Pattern: define la estructura visual común.
    /// </summary>
    public class BaseForm : Form
    {
        // ── Paleta de colores del tema ───────────────────────────────
        protected static readonly Color BgDark       = Color.FromArgb(15, 15, 26);
        protected static readonly Color BgCard       = Color.FromArgb(22, 33, 62);
        protected static readonly Color BgInput      = Color.FromArgb(10, 10, 20);
        protected static readonly Color AccentRed    = Color.FromArgb(233, 69, 96);
        protected static readonly Color AccentRedHov = Color.FromArgb(255, 100, 120);
        protected static readonly Color TextPrimary  = Color.FromArgb(230, 230, 240);
        protected static readonly Color TextMuted    = Color.FromArgb(140, 140, 160);
        protected static readonly Color BorderColor  = Color.FromArgb(45, 55, 85);

        public static Icon? AppIcon { get; private set; }
        public static Image? AppLogo { get; private set; }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        static BaseForm()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string icoPath = Path.Combine(baseDir, "app_icon.ico");
                string pngPath = Path.Combine(baseDir, "ico.png");

                // ── 1. Prioridad Absoluta: El archivo .ICO (logo.ico) ──
                if (File.Exists(icoPath))
                {
                    // Cargamos el icono para la ventana
                    AppIcon = new Icon(icoPath);

                    // Para el Logo visual en los formularios, intentamos cargar la versión de mayor resolución 
                    // dentro del ICO (usualmente 256x256) para que no se vea pixelado.
                    try 
                    {
                        using (Icon highResIcon = new Icon(icoPath, 256, 256))
                        {
                            AppLogo = highResIcon.ToBitmap();
                        }
                    }
                    catch 
                    {
                        AppLogo = AppIcon.ToBitmap();
                    }
                }
                // ── 2. Fallback: Si no hay ICO, intentar usar el PNG ──
                else if (File.Exists(pngPath))
                {
                    using (var stream = File.OpenRead(pngPath))
                    {
                        using (var temp = Image.FromStream(stream))
                        {
                            AppLogo = new Bitmap(temp);
                        }
                    }

                    using (Bitmap bmp = new Bitmap(AppLogo))
                    {
                        IntPtr hIcon = bmp.GetHicon();
                        AppIcon = (Icon)Icon.FromHandle(hIcon).Clone();
                        DestroyIcon(hIcon);
                    }
                }
            }
            catch { /* Silencioso */ }
        }

        /// <summary>
        /// Detecta los límites reales de la imagen ignorando márgenes transparentes.
        /// </summary>
        private static Rectangle GetImageBounds(Bitmap bmp)
        {
            int minX = bmp.Width, minY = bmp.Height, maxX = -1, maxY = -1;

            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color c = bmp.GetPixel(x, y);
                    if (c.A > 10) // Si el pixel no es casi transparente
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX == -1) return new Rectangle(0, 0, bmp.Width, bmp.Height);
            
            return new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        public BaseForm()
        {
            BackColor   = BgDark;
            ForeColor   = TextPrimary;
            Font        = new Font("Segoe UI", 9.5f);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            
            if (AppIcon != null)
            {
                this.Icon = AppIcon;
            }
        }

        /// <summary>Crea un Label con estilo consistente.</summary>
        protected Label MakeLabel(string text, int x, int y, int w = 200,
            bool muted = false, float size = 9.5f, FontStyle style = FontStyle.Regular)
        {
            return new Label
            {
                Text      = text,
                Location  = new Point(x, y),
                Width     = w,
                ForeColor = muted ? TextMuted : TextPrimary,
                Font      = new Font("Segoe UI", size, style),
                AutoSize  = false
            };
        }

        /// <summary>Crea un TextBox con estilo del tema oscuro.</summary>
        protected TextBox MakeInput(int x, int y, int w = 280,
            bool password = false, string placeholder = "")
        {
            var tb = new TextBox
            {
                Location        = new Point(x, y),
                Width           = w,
                Height          = 32, 
                BackColor       = BgInput,
                ForeColor       = TextPrimary,
                BorderStyle     = BorderStyle.FixedSingle,
                Font            = new Font("Segoe UI", 10f), 
                UseSystemPasswordChar = password
            };
            return tb;
        }

        /// <summary>Crea un Button con estilo accent.</summary>
        protected Button MakeButton(string text, int x, int y,
            int w = 280, int h = 36, bool secondary = false) 
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Width     = w,
                Height    = h,
                FlatStyle = FlatStyle.Flat,
                BackColor = secondary ? BgCard : AccentRed,
                ForeColor = TextPrimary,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold), 
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btn.FlatAppearance.BorderSize  = secondary ? 1 : 0;
            btn.FlatAppearance.BorderColor = secondary ? BorderColor : AccentRed;
            
            // Efectos de transición
            btn.FlatAppearance.MouseOverBackColor = secondary
                ? Color.FromArgb(40, 50, 90)
                : AccentRedHov;
                
            btn.FlatAppearance.MouseDownBackColor = secondary
                ? Color.FromArgb(20, 30, 60)
                : Color.FromArgb(200, 50, 80); // Un rojo más oscuro al presionar

            return btn;
        }

        /// <summary>Crea un LinkLabel con estilo del tema.</summary>
        protected LinkLabel MakeLink(string text, int x, int y)
        {
            return new LinkLabel
            {
                Text      = text,
                Location  = new Point(x, y),
                AutoSize  = true,
                ForeColor = AccentRed,
                LinkColor = AccentRed,
                ActiveLinkColor = AccentRedHov,
                Font      = new Font("Segoe UI", 9f)
            };
        }

        /// <summary>Panel de tarjeta con borde y fondo oscuro.</summary>
        protected Panel MakeCard(int x, int y, int w, int h)
        {
            return new Panel
            {
                Location  = new Point(x, y),
                Size      = new Size(w, h),
                BackColor = BgCard,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BaseForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "BaseForm";
            this.Load += new System.EventHandler(this.BaseForm_Load);
            this.ResumeLayout(false);

        }

        private void BaseForm_Load(object sender, System.EventArgs e)
        {

        }
    }
}
