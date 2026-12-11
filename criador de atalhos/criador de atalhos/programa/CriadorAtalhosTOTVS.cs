// Criador de Atalhos TOTVS - WebAgent
// Compilar com build.bat (usa o csc.exe do .NET Framework 4.x presente em todo Windows 10/11).

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Criador de Atalhos - Bertoi Informática")]
[assembly: AssemblyDescription("Cria atalhos do TOTVS Protheus (WebAgent) na Area de Trabalho")]
[assembly: AssemblyProduct("Criador de Atalhos - Bertoi Informática")]
[assembly: AssemblyCompany("Bertoi Informática")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace TotvsAtalhos
{
    public static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        // Caminho opcional do icone (usado quando o app roda via PowerShell, sem o .exe).
        public static string IconPath;

        [STAThread]
        public static void Main()
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            try { Application.SetCompatibleTextRenderingDefault(false); } catch { }
            Application.Run(new MainForm());
        }
    }

    // ------------------------------------------------------------------ Tema
    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(15, 23, 42);
        public static readonly Color Header = Color.FromArgb(10, 15, 30);
        public static readonly Color Card = Color.FromArgb(30, 41, 59);
        public static readonly Color CardHover = Color.FromArgb(39, 52, 73);
        public static readonly Color CardSelected = Color.FromArgb(8, 51, 80);
        public static readonly Color Border = Color.FromArgb(51, 65, 85);
        public static readonly Color Accent = Color.FromArgb(0, 163, 224);
        public static readonly Color AccentHover = Color.FromArgb(20, 184, 245);
        public static readonly Color AccentPressed = Color.FromArgb(0, 128, 180);
        public static readonly Color Text = Color.FromArgb(241, 245, 249);
        public static readonly Color Muted = Color.FromArgb(148, 163, 184);
        public static readonly Color Disabled = Color.FromArgb(90, 104, 125);
        public static readonly Color Ok = Color.FromArgb(74, 222, 128);
        public static readonly Color Error = Color.FromArgb(248, 113, 113);
        public static readonly Color Warn = Color.FromArgb(251, 191, 36);
    }

    static class Gfx
    {
        public static GraphicsPath Round(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // ------------------------------------------------------- Botão arredondado
    class RoundedButton : Control, IButtonControl
    {
        public Color Normal = Theme.Accent;
        public Color Hover = Theme.AccentHover;
        public Color Pressed = Theme.AccentPressed;
        public Color BorderColor = Color.Empty;
        public int Radius = 8;
        public bool Chevron;
        bool hover, down;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            TabStop = true;
        }

        public DialogResult DialogResult { get; set; }
        public void NotifyDefault(bool value) { }
        public void PerformClick() { if (Enabled && Visible) OnClick(EventArgs.Empty); }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { PerformClick(); e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color c = !Enabled ? Theme.Card : down ? Pressed : hover ? Hover : Normal;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Gfx.Round(r, Radius))
            {
                using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
                Color bc = Focused ? Theme.AccentHover : BorderColor;
                if (bc != Color.Empty)
                    using (Pen pen = new Pen(bc, 1f)) g.DrawPath(pen, p);
            }
            Color fc = Enabled ? ForeColor : Theme.Disabled;
            if (Chevron)
            {
                int cx = Width / 2, cy = Height / 2, s = Math.Max(4, Height / 9);
                using (Pen pen = new Pen(fc, Math.Max(1.5f, Height / 20f)))
                {
                    pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                    g.DrawLines(pen, new Point[] { new Point(cx - s, cy - s / 2), new Point(cx, cy + s / 2), new Point(cx + s, cy - s / 2) });
                }
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, fc,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }
        }
    }

    // --------------------------------------------- Botões da barra de título
    class WindowButton : Control
    {
        public bool IsClose;
        bool hover;

        public WindowButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color bg = Theme.Header;
            if (hover) bg = IsClose ? Color.FromArgb(232, 17, 35) : Color.FromArgb(35, 45, 65);
            g.Clear(bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cx = Width / 2, cy = Height / 2, s = Math.Max(5, Height / 7);
            using (Pen pen = new Pen(hover ? Color.White : Theme.Muted, Math.Max(1f, Height / 32f)))
            {
                if (IsClose)
                {
                    g.DrawLine(pen, cx - s, cy - s, cx + s, cy + s);
                    g.DrawLine(pen, cx + s, cy - s, cx - s, cy + s);
                }
                else
                {
                    g.DrawLine(pen, cx - s, cy, cx + s, cy);
                }
            }
        }
    }

    // ---------------------------------------------------- Caixa de texto
    class InputBox : Panel
    {
        const int EM_SETCUEBANNER = 0x1501;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public readonly TextBox Box = new TextBox();
        public int Radius = 8;
        public int Pad = 12;
        public int RightInset = 0;
        bool focused;
        string cue = "";

        public InputBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
            Box.BorderStyle = BorderStyle.None;
            Box.BackColor = Theme.Card;
            Box.ForeColor = Theme.Text;
            Box.Font = new Font("Segoe UI", 10.5f);
            Controls.Add(Box);
            Box.GotFocus += delegate { focused = true; Invalidate(); };
            Box.LostFocus += delegate { focused = false; Invalidate(); };
            Box.HandleCreated += delegate { ApplyCue(); };
            Click += delegate { Box.Focus(); };
            Cursor = Cursors.IBeam;
        }

        public string Cue
        {
            get { return cue; }
            set { cue = value ?? ""; ApplyCue(); }
        }

        void ApplyCue()
        {
            if (Box.IsHandleCreated) SendMessage(Box.Handle, EM_SETCUEBANNER, (IntPtr)1, cue);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Box.Left = Pad;
            Box.Width = Math.Max(10, Width - Pad * 2 - RightInset);
            Box.Top = (Height - Box.Height) / 2;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Gfx.Round(r, Radius))
            {
                using (SolidBrush b = new SolidBrush(Theme.Card)) g.FillPath(b, p);
                using (Pen pen = new Pen(focused ? Theme.Accent : Theme.Border, focused ? 1.6f : 1f)) g.DrawPath(pen, p);
            }
        }
    }

    // ------------------------------------------------------- Título de etapa
    class StepLabel : Control
    {
        public string Number = "1";

        public StepLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = new Font("Segoe UI Semibold", 10f);
            ForeColor = Theme.Text;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int d = Height - 2;
            Rectangle c = new Rectangle(0, 1, d, d);
            using (SolidBrush b = new SolidBrush(Theme.Accent)) g.FillEllipse(b, c);
            using (Font f = new Font("Segoe UI", 8f, FontStyle.Bold))
                TextRenderer.DrawText(g, Number, f, c, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            Rectangle t = new Rectangle(d + d / 2, 0, Width - d - d / 2, Height);
            TextRenderer.DrawText(g, Text, Font, t, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    // ---------------------------------------------------- Cartão de navegador
    class BrowserCard : Control
    {
        public string BrowserName;
        public string ShortName;
        public string ExePath;
        public bool Selected;
        Bitmap icon;
        bool hover;
        public Font SmallFont = new Font("Segoe UI", 8f);

        public BrowserCard(string name, string shortName, string exePath)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BrowserName = name;
            ShortName = shortName;
            ExePath = exePath;
            Font = new Font("Segoe UI Semibold", 9.5f);
            TabStop = false;
            if (Available)
            {
                Cursor = Cursors.Hand;
                try
                {
                    using (Icon ic = Icon.ExtractAssociatedIcon(exePath)) icon = ic.ToBitmap();
                }
                catch { icon = null; }
            }
        }

        public bool Available { get { return !string.IsNullOrEmpty(ExePath); } }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            Color fill = Selected ? Theme.CardSelected : (hover && Available ? Theme.CardHover : Theme.Card);
            Color border = Selected ? Theme.Accent : Theme.Border;
            using (GraphicsPath p = Gfx.Round(r, Math.Max(6, Height / 11)))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                using (Pen pen = new Pen(border, Selected ? 2f : 1f)) g.DrawPath(pen, p);
            }

            int iconSize = Height * 34 / 100;
            Rectangle ir = new Rectangle((Width - iconSize) / 2, Height * 13 / 100, iconSize, iconSize);
            if (icon != null)
            {
                g.DrawImage(icon, ir);
            }
            else
            {
                using (SolidBrush b = new SolidBrush(Theme.Border)) g.FillEllipse(b, ir);
            }

            Rectangle nr = new Rectangle(0, Height * 54 / 100, Width, Height * 20 / 100);
            TextRenderer.DrawText(g, BrowserName, Font, nr, Available ? Theme.Text : Theme.Disabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            string st = !Available ? "Não instalado" : (Selected ? "✓ Selecionado" : "Instalado");
            Color sc = !Available ? Theme.Disabled : (Selected ? Theme.Accent : Theme.Muted);
            Rectangle sr = new Rectangle(0, Height * 74 / 100, Width, Height * 18 / 100);
            TextRenderer.DrawText(g, st, SmallFont, sr, sc,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    // ---------------------------------------------------- Cartão de ícone
    class IconCard : Control
    {
        public string Key;
        public string Title;
        public string IcoPath;
        public bool Selected;
        public Bitmap Preview;
        bool hover;
        public Font SmallFont = new Font("Segoe UI", 7.5f);

        public IconCard(string key, string title, string icoPath)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Key = key;
            Title = title;
            IcoPath = icoPath;
            Font = new Font("Segoe UI Semibold", 8.5f);
            Cursor = Cursors.Hand;
            TabStop = false;
            if (!string.IsNullOrEmpty(icoPath) && File.Exists(icoPath))
                Preview = LoadIcoBitmap(icoPath);
        }

        public static Bitmap LoadIcoBitmap(string path)
        {
            try
            {
                byte[] data = File.ReadAllBytes(path);
                if (data.Length > 22 && data[0] == 0 && data[1] == 0 && data[2] == 1 && data[3] == 0)
                {
                    int count = BitConverter.ToUInt16(data, 4);
                    int bestSize = -1, bestOff = 0, bestLen = 0;
                    for (int i = 0; i < count; i++)
                    {
                        int pos = 6 + i * 16;
                        if (pos + 16 > data.Length) break;
                        int w = data[pos] == 0 ? 256 : data[pos];
                        int len = BitConverter.ToInt32(data, pos + 8);
                        int off = BitConverter.ToInt32(data, pos + 12);
                        if (off + len <= data.Length && len > 8 &&
                            data[off] == 0x89 && data[off + 1] == 0x50 && data[off + 2] == 0x4E && data[off + 3] == 0x47)
                        {
                            if (w > bestSize) { bestSize = w; bestOff = off; bestLen = len; }
                        }
                    }
                    if (bestLen > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(data, bestOff, bestLen))
                        using (Image img = Image.FromStream(ms))
                            return new Bitmap(img);
                    }
                }
            }
            catch { }
            try
            {
                using (Icon ic = new Icon(path, 64, 64)) return ic.ToBitmap();
            }
            catch { return null; }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            Color fill = Selected ? Theme.CardSelected : (hover ? Theme.CardHover : Theme.Card);
            Color border = Selected ? Theme.Accent : Theme.Border;
            using (GraphicsPath p = Gfx.Round(r, Math.Max(6, Height / 11)))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                using (Pen pen = new Pen(border, Selected ? 2f : 1f)) g.DrawPath(pen, p);
            }

            int iconSize = Height * 42 / 100;
            Rectangle ir = new Rectangle((Width - iconSize) / 2, Height * 11 / 100, iconSize, iconSize);
            if (Preview != null)
            {
                g.DrawImage(Preview, ir);
            }
            else
            {
                using (SolidBrush b = new SolidBrush(Theme.Border)) g.FillEllipse(b, ir);
            }

            Rectangle nr = new Rectangle(4, Height * 57 / 100, Width - 8, Height * 20 / 100);
            TextRenderer.DrawText(g, Title, Font, nr, Theme.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            string st = Selected ? "✓ Selecionado" : "Clique para usar";
            Color sc = Selected ? Theme.Accent : Theme.Muted;
            Rectangle sr = new Rectangle(4, Height * 76 / 100, Width - 8, Height * 18 / 100);
            TextRenderer.DrawText(g, st, SmallFont, sr, sc,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    // ------------------------------------------------------- Menu escuro
    class DarkColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected { get { return Color.FromArgb(8, 70, 105); } }
        public override Color MenuItemSelectedGradientBegin { get { return Color.FromArgb(8, 70, 105); } }
        public override Color MenuItemSelectedGradientEnd { get { return Color.FromArgb(8, 70, 105); } }
        public override Color MenuItemBorder { get { return Theme.Accent; } }
        public override Color MenuBorder { get { return Theme.Border; } }
        public override Color ToolStripDropDownBackground { get { return Theme.Card; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Card; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Card; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Card; } }
        public override Color SeparatorDark { get { return Theme.Border; } }
        public override Color SeparatorLight { get { return Theme.Card; } }
    }

    class DarkRenderer : ToolStripProfessionalRenderer
    {
        public DarkRenderer() : base(new DarkColors()) { RoundedEdges = false; }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.Text : Theme.Disabled;
            base.OnRenderItemText(e);
        }
    }

    // ------------------------------------------------- Localização do WebAgent
    class AgentInfo
    {
        public string Name;
        public string Folder;
        public string Exe;
    }

    static class AgentFinder
    {
        static string LocalAppData
        {
            get { return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); }
        }

        public static List<string> Roots()
        {
            List<string> l = new List<string>();
            string la = LocalAppData;
            AddRoot(l, string.IsNullOrEmpty(la) ? null : Path.Combine(la, "Programs"));
            AddRoot(l, la);
            AddRoot(l, Environment.GetEnvironmentVariable("ProgramW6432"));
            AddRoot(l, Environment.GetEnvironmentVariable("ProgramFiles"));
            AddRoot(l, Environment.GetEnvironmentVariable("ProgramFiles(x86)"));
            string sysDrive = Environment.GetEnvironmentVariable("SystemDrive");
            if (string.IsNullOrEmpty(sysDrive)) sysDrive = "C:";
            AddRoot(l, sysDrive + "\\TOTVS");
            return l;
        }

        static void AddRoot(List<string> l, string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            foreach (string x in l) if (string.Equals(x, path, StringComparison.OrdinalIgnoreCase)) return;
            try { if (Directory.Exists(path)) l.Add(path); } catch { }
        }

        public static string FindExe(string folder)
        {
            try
            {
                string p = Path.Combine(folder, "web-agent.exe");
                if (File.Exists(p)) return p;
                foreach (string f in Directory.GetFiles(folder, "*web*agent*.exe"))
                {
                    string n = Path.GetFileName(f).ToLowerInvariant();
                    if (n.Contains("unins") || n.Contains("setup") || n.Contains("install")) continue;
                    return f;
                }
            }
            catch { }
            return null;
        }

        public static List<AgentInfo> FindAll()
        {
            List<AgentInfo> res = new List<AgentInfo>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string la = LocalAppData;
            foreach (string root in Roots())
            {
                int depth = string.Equals(root, la, StringComparison.OrdinalIgnoreCase) ? 1 : 2;
                Scan(root, depth, res, seen);
            }
            res.Sort(delegate(AgentInfo a, AgentInfo b) { return string.Compare(b.Name, a.Name, StringComparison.OrdinalIgnoreCase); });
            return res;
        }

        static void Scan(string dir, int depth, List<AgentInfo> res, HashSet<string> seen)
        {
            string[] subs;
            try { subs = Directory.GetDirectories(dir); } catch { return; }
            foreach (string s in subs)
            {
                string exe = FindExe(s);
                if (exe != null)
                {
                    if (seen.Add(exe)) res.Add(new AgentInfo { Name = Path.GetFileName(s), Folder = s, Exe = exe });
                }
                else if (depth > 1)
                {
                    Scan(s, depth - 1, res, seen);
                }
            }
        }

        public static string Resolve(string text, List<AgentInfo> known)
        {
            if (text == null) return null;
            text = text.Trim().Trim('"').Trim();
            if (text.Length == 0) return null;
            if (text.IndexOfAny(Path.GetInvalidPathChars()) >= 0) return null;
            try
            {
                text = Environment.ExpandEnvironmentVariables(text);
                if (Path.IsPathRooted(text))
                {
                    if (File.Exists(text) && text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return text;
                    if (Directory.Exists(text)) return FindExe(text);
                    return null;
                }
                if (known != null)
                    foreach (AgentInfo a in known)
                        if (string.Equals(a.Name, text, StringComparison.OrdinalIgnoreCase) && File.Exists(a.Exe)) return a.Exe;
                foreach (string root in Roots())
                {
                    string f = Path.Combine(root, text);
                    if (Directory.Exists(f))
                    {
                        string e = FindExe(f);
                        if (e != null) return e;
                    }
                }
            }
            catch { }
            return null;
        }
    }

    // ------------------------------------------------ Localização de navegador
    static class BrowserFinder
    {
        public static string Find(string exeName, string[] fallbacks)
        {
            string[] keys =
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + exeName,
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\App Paths\" + exeName
            };
            RegistryKey[] hives = { Registry.CurrentUser, Registry.LocalMachine };
            foreach (RegistryKey hive in hives)
            {
                foreach (string key in keys)
                {
                    try
                    {
                        using (RegistryKey k = hive.OpenSubKey(key))
                        {
                            if (k == null) continue;
                            string v = k.GetValue("") as string;
                            if (string.IsNullOrEmpty(v)) continue;
                            v = Environment.ExpandEnvironmentVariables(v.Trim().Trim('"'));
                            if (File.Exists(v)) return v;
                        }
                    }
                    catch { }
                }
            }
            foreach (string f in fallbacks)
            {
                try
                {
                    string p = Environment.ExpandEnvironmentVariables(f);
                    if (p.IndexOf('%') < 0 && File.Exists(p)) return p;
                }
                catch { }
            }
            return null;
        }

        public static string[] Paths(string relative)
        {
            return new string[]
            {
                @"%ProgramW6432%\" + relative,
                @"%ProgramFiles%\" + relative,
                @"%ProgramFiles(x86)%\" + relative,
                @"%LOCALAPPDATA%\" + relative
            };
        }
    }

    // ------------------------------------------------------- Criação do .lnk
    static class ShortcutWriter
    {
        public static void Create(string lnkPath, string target, string args, string workDir, string iconLocation, string description)
        {
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            if (t == null) throw new InvalidOperationException("O componente WScript.Shell não está disponível neste Windows.");
            object shell = Activator.CreateInstance(t);
            try
            {
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                try
                {
                    Set(sc, "TargetPath", target);
                    Set(sc, "Arguments", args);
                    Set(sc, "WorkingDirectory", workDir);
                    Set(sc, "WindowStyle", 1);
                    if (!string.IsNullOrEmpty(iconLocation)) Set(sc, "IconLocation", iconLocation);
                    if (description.Length > 250) description = description.Substring(0, 250);
                    Set(sc, "Description", description);
                    sc.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
                }
                finally { Marshal.FinalReleaseComObject(sc); }
            }
            finally { Marshal.FinalReleaseComObject(shell); }
        }

        static void Set(object o, string name, object value)
        {
            o.GetType().InvokeMember(name, BindingFlags.SetProperty, null, o, new object[] { value });
        }
    }

    // ------------------------------------------- Overlay de animação de sucesso
    class SuccessOverlay : Control
    {
        Bitmap backdrop;
        System.Windows.Forms.Timer timer;
        DateTime startTime;
        string titleText;
        string subText;
        float k;
        bool closing;
        DateTime closeStart;

        const double EnterMs = 240.0;
        const double RingMs = 340.0;
        const double CheckDelayMs = 200.0;
        const double CheckMs = 340.0;
        const double HoldUntilMs = 2000.0;
        const double ExitMs = 280.0;

        public event EventHandler Finished;

        public SuccessOverlay(Form owner, string title, string subtitle, float dpiScale)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            titleText = title;
            subText = subtitle ?? "";
            k = dpiScale;
            Bounds = owner.ClientRectangle;
            Cursor = Cursors.Hand;
            TabStop = false;

            try
            {
                backdrop = new Bitmap(owner.ClientSize.Width, owner.ClientSize.Height);
                owner.DrawToBitmap(backdrop, new Rectangle(0, 0, owner.ClientSize.Width, owner.ClientSize.Height));
            }
            catch
            {
                if (backdrop != null) { backdrop.Dispose(); backdrop = null; }
            }

            startTime = DateTime.UtcNow;
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 15; // ~60 FPS
            timer.Tick += OnTick;
            timer.Start();
        }

        int S(int v) { return (int)Math.Round(v * k); }

        static float Clamp01(double v)
        {
            if (v <= 0.0) return 0f;
            if (v >= 1.0) return 1f;
            return (float)v;
        }

        static float EaseOutCubic(float t)
        {
            float f = 1f - t;
            return 1f - f * f * f;
        }

        static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        public void Dismiss()
        {
            if (closing) return;
            closing = true;
            closeStart = DateTime.UtcNow;
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Dismiss();
        }

        void OnTick(object sender, EventArgs e)
        {
            double elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            if (!closing && elapsed >= HoldUntilMs)
            {
                closing = true;
                closeStart = DateTime.UtcNow;
            }
            if (closing)
            {
                double ce = (DateTime.UtcNow - closeStart).TotalMilliseconds;
                if (ce >= ExitMs)
                {
                    timer.Stop();
                    if (Finished != null) Finished(this, EventArgs.Empty);
                    return;
                }
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            double elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            float enterT = EaseOutCubic(Clamp01(elapsed / EnterMs));
            float exitT = closing ? EaseOutCubic(Clamp01((DateTime.UtcNow - closeStart).TotalMilliseconds / ExitMs)) : 0f;
            float alpha = enterT * (1f - exitT);

            if (backdrop != null)
                g.DrawImageUnscaled(backdrop, 0, 0);
            else
                g.Clear(Theme.Bg);

            // Fundo escurecido
            int scrimAlpha = (int)Math.Round(175 * alpha);
            if (scrimAlpha > 0)
            {
                using (SolidBrush scrim = new SolidBrush(Color.FromArgb(scrimAlpha, 8, 13, 26)))
                    g.FillRectangle(scrim, ClientRectangle);
            }

            // Cartão central com animação de escala
            float scale = closing
                ? (1f - 0.06f * exitT)
                : (0.86f + 0.14f * EaseOutBack(Clamp01(elapsed / EnterMs)));

            int baseW = S(340);
            int baseH = S(210);
            int cardW = (int)Math.Round(baseW * scale);
            int cardH = (int)Math.Round(baseH * scale);
            int cx = Width / 2;
            int cy = Height / 2;
            Rectangle cardRect = new Rectangle(cx - cardW / 2, cy - cardH / 2, cardW, cardH);

            int cardAlpha = (int)Math.Round(248 * alpha);
            int borderAlpha = (int)Math.Round(220 * alpha);

            if (cardAlpha > 0)
            {
                // Sombra suave do cartão
                Rectangle shadowRect = new Rectangle(cardRect.X, cardRect.Y + S(6), cardRect.Width, cardRect.Height);
                using (GraphicsPath sp = Gfx.Round(shadowRect, S(16)))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)Math.Round(90 * alpha), 0, 0, 0)))
                    g.FillPath(sb, sp);

                using (GraphicsPath cp = Gfx.Round(cardRect, S(16)))
                {
                    using (SolidBrush cb = new SolidBrush(Color.FromArgb(cardAlpha, 22, 33, 52)))
                        g.FillPath(cb, cp);
                    using (Pen pen = new Pen(Color.FromArgb(borderAlpha, 34, 197, 94), 1.6f))
                        g.DrawPath(pen, cp);
                }
            }

            // Círculo verde + pulso suave
            float ringT = EaseOutCubic(Clamp01((elapsed - 60.0) / RingMs));
            float checkT = Clamp01((elapsed - CheckDelayMs) / CheckMs);
            float pulseT = Clamp01((elapsed - (CheckDelayMs + CheckMs * 0.6)) / 650.0);

            int circleD = (int)Math.Round(S(82) * scale);
            int circleX = cx - circleD / 2;
            int circleY = cardRect.Y + (int)Math.Round(S(28) * scale);
            RectangleF circleRect = new RectangleF(circleX, circleY, circleD, circleD);

            // Onda de brilho verde ao completar o V
            if (pulseT > 0f && pulseT < 1f && alpha > 0.05f)
            {
                float expand = S(22) * EaseOutCubic(pulseT);
                int pa = (int)Math.Round(110 * (1f - pulseT) * alpha);
                if (pa > 0)
                {
                    RectangleF pr = new RectangleF(
                        circleRect.X - expand, circleRect.Y - expand,
                        circleRect.Width + expand * 2f, circleRect.Height + expand * 2f);
                    using (Pen pp = new Pen(Color.FromArgb(pa, 74, 222, 128), Math.Max(1.5f, S(3) * (1f - pulseT))))
                        g.DrawEllipse(pp, pr);
                }
            }

            // Preenchimento translúcido verde do círculo
            int fillAlpha = (int)Math.Round(34 * ringT * alpha);
            if (fillAlpha > 0)
            {
                using (SolidBrush fb = new SolidBrush(Color.FromArgb(fillAlpha, 34, 197, 94)))
                    g.FillEllipse(fb, circleRect);
            }

            // Arco circular verde animado (0° a 360°)
            if (ringT > 0.01f && alpha > 0.01f)
            {
                int ra = (int)Math.Round(255 * alpha);
                using (Pen rp = new Pen(Color.FromArgb(ra, 34, 197, 94), Math.Max(2.5f, S(4))))
                {
                    rp.StartCap = LineCap.Round;
                    rp.EndCap = LineCap.Round;
                    g.DrawArc(rp, circleRect, -90f, 360f * ringT);
                }
            }

            // Animação do "V" verde (checkmark em 2 traços)
            if (checkT > 0.01f && alpha > 0.01f)
            {
                PointF p1 = new PointF(circleRect.X + circleRect.Width * 0.27f, circleRect.Y + circleRect.Height * 0.52f);
                PointF p2 = new PointF(circleRect.X + circleRect.Width * 0.44f, circleRect.Y + circleRect.Height * 0.69f);
                PointF p3 = new PointF(circleRect.X + circleRect.Width * 0.74f, circleRect.Y + circleRect.Height * 0.34f);

                float split = 0.38f;
                int ca = (int)Math.Round(255 * alpha);
                using (Pen cp = new Pen(Color.FromArgb(ca, 74, 222, 128), Math.Max(3.5f, S(5) * scale)))
                {
                    cp.StartCap = LineCap.Round;
                    cp.EndCap = LineCap.Round;
                    cp.LineJoin = LineJoin.Round;

                    if (checkT <= split)
                    {
                        float t1 = EaseOutCubic(checkT / split);
                        PointF cur = new PointF(p1.X + (p2.X - p1.X) * t1, p1.Y + (p2.Y - p1.Y) * t1);
                        g.DrawLine(cp, p1, cur);
                    }
                    else
                    {
                        float t2 = EaseOutCubic((checkT - split) / (1f - split));
                        PointF cur = new PointF(p2.X + (p3.X - p2.X) * t2, p2.Y + (p3.Y - p2.Y) * t2);
                        g.DrawLines(cp, new PointF[] { p1, p2, cur });
                    }
                }
            }

            // Texto "Atalho criado com sucesso !"
            float textT = EaseOutCubic(Clamp01((elapsed - 260.0) / 260.0));
            int textAlpha = (int)Math.Round(255 * textT * alpha);
            if (textAlpha > 0)
            {
                int yOff = (int)Math.Round(S(8) * (1f - textT));
                RectangleF titleRect = new RectangleF(
                    cardRect.X + S(16),
                    circleRect.Bottom + (int)Math.Round(S(18) * scale) + yOff,
                    cardRect.Width - S(32),
                    S(32));

                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                using (Font tf = new Font("Segoe UI Semibold", 12.5f))
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(textAlpha, Theme.Text)))
                {
                    g.DrawString(titleText, tf, tb, titleRect, sf);
                }

                if (!string.IsNullOrEmpty(subText))
                {
                    int subAlpha = (int)Math.Round(210 * textT * alpha);
                    RectangleF subRect = new RectangleF(
                        cardRect.X + S(20),
                        titleRect.Bottom + S(2),
                        cardRect.Width - S(40),
                        S(24));
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                    using (Font mf = new Font("Segoe UI", 8.5f))
                    using (SolidBrush mb = new SolidBrush(Color.FromArgb(subAlpha, Theme.Muted)))
                    {
                        g.DrawString(subText, mf, mb, subRect, sf);
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (timer != null) { timer.Stop(); timer.Dispose(); timer = null; }
                if (backdrop != null) { backdrop.Dispose(); backdrop = null; }
            }
            base.Dispose(disposing);
        }
    }

    // ------------------------------------------------------------ Janela
    class MainForm : Form
    {
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        const string RegPath = @"Software\CriadorAtalhosTOTVS";

        float k = 1f;
        int S(int v) { return (int)Math.Round(v * k); }

        Panel header;
        InputBox txtAgent, txtUrl, txtName;
        RoundedButton btnDrop, btnBrowse, btnCreate;
        Label lblAgentStatus, lblUrlHint, lblNameHint, lblStatus;
        List<BrowserCard> cards = new List<BrowserCard>();
        BrowserCard selected;
        List<IconCard> iconCards = new List<IconCard>();
        IconCard selectedIcon;
        IconCard browserIconCard;
        List<AgentInfo> agents = new List<AgentInfo>();
        ContextMenuStrip agentMenu;
        bool nameEdited, settingName;
        Font fTitle, fSub, fHint;
        SuccessOverlay successOverlay;

        public MainForm()
        {
            using (Graphics g = CreateGraphics()) k = Math.Max(1f, g.DpiX / 96f);

            Text = "Criador de Atalhos - Bertoi Informática";
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9f);
            DoubleBuffered = true;
            KeyPreview = true;
            ClientSize = new Size(S(600), S(708));
            try
            {
                if (!string.IsNullOrEmpty(Program.IconPath) && File.Exists(Program.IconPath)) Icon = new Icon(Program.IconPath);
                else Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            fTitle = new Font("Segoe UI Semibold", 12.5f);
            fSub = new Font("Segoe UI", 8.5f);
            fHint = new Font("Segoe UI", 8.5f);

            BuildUi();
            LoadSettings();
            Shown += delegate
            {
                ScanAgents();
                if (txtAgent.Box.Text.Length == 0) txtAgent.Box.Focus();
                else if (txtUrl.Box.Text.Length == 0) txtUrl.Box.Focus();
                else { txtName.Box.Focus(); txtName.Box.SelectAll(); }
            };
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000;            // CS_DROPSHADOW
                cp.Style |= 0x20000 | 0x80000;       // WS_MINIMIZEBOX | WS_SYSMENU (minimizar pela barra de tarefas)
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int round = 2;  // DWMWCP_ROUND (Windows 11)
                DwmSetWindowAttribute(Handle, 33, ref round, sizeof(int));
                int dark = 1;   // modo escuro
                DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int));
            }
            catch { }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (successOverlay != null)
            {
                if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
                {
                    successOverlay.Dismiss();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
            }
            if (e.KeyCode == Keys.Escape) { Close(); return; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            using (Pen p = new Pen(Theme.Border))
            {
                g.DrawLine(p, S(28), S(628), ClientSize.Width - S(28), S(628));
                g.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }

        // ---------------------------------------------------------- Layout
        void BuildUi()
        {
            int W = ClientSize.Width;
            int x = S(28);
            int cw = W - S(56);

            // Cabeçalho
            header = new Panel { Location = new Point(0, 0), Size = new Size(W, S(60)), BackColor = Theme.Header };
            typeof(Panel).InvokeMember("DoubleBuffered", BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic, null, header, new object[] { true });
            header.Paint += PaintHeader;
            header.MouseDown += DragWindow;
            Controls.Add(header);

            WindowButton btnClose = new WindowButton { IsClose = true, Size = new Size(S(46), S(36)), Location = new Point(W - S(46), 0) };
            btnClose.Click += delegate { Close(); };
            WindowButton btnMin = new WindowButton { Size = new Size(S(46), S(36)), Location = new Point(W - S(92), 0) };
            btnMin.Click += delegate { WindowState = FormWindowState.Minimized; };
            header.Controls.Add(btnClose);
            header.Controls.Add(btnMin);

            // 1 - WebAgent
            AddStep("1", "Pasta do WebAgent", x, S(74), cw);
            int bw = S(108), dw = S(40), gap = S(8);
            txtAgent = new InputBox { Location = new Point(x, S(100)), Size = new Size(cw - bw - dw - gap * 2, S(38)), Radius = S(8), Pad = S(12) };
            txtAgent.Cue = "ex.: web-agent-1.1.1";
            txtAgent.Box.TextChanged += delegate { ValidateAgent(); };
            Controls.Add(txtAgent);

            btnDrop = SecondaryButton("", new Point(txtAgent.Right + gap, S(100)), new Size(dw, S(38)));
            btnDrop.Chevron = true;
            btnDrop.Click += delegate { ShowAgentMenu(); };
            Controls.Add(btnDrop);

            btnBrowse = SecondaryButton("Procurar...", new Point(btnDrop.Right + gap, S(100)), new Size(bw, S(38)));
            btnBrowse.Click += delegate { BrowseAgent(); };
            Controls.Add(btnBrowse);

            lblAgentStatus = AddHint("", x, S(142), cw);

            // 2 - ERP
            AddStep("2", "Endereço do ERP", x, S(170), cw);
            txtUrl = new InputBox { Location = new Point(x, S(196)), Size = new Size(cw, S(38)), Radius = S(8), Pad = S(12) };
            txtUrl.Cue = "https://servidor:porta/webapp";
            txtUrl.Box.TextChanged += delegate { ValidateUrl(); };
            Controls.Add(txtUrl);
            lblUrlHint = AddHint("Informe o endereço completo do Protheus WebApp (http:// ou https://).", x, S(238), cw);

            // 3 - Navegador
            AddStep("3", "Navegador", x, S(266), cw);
            BrowserCard chrome = new BrowserCard("Google Chrome", "Chrome",
                BrowserFinder.Find("chrome.exe", BrowserFinder.Paths(@"Google\Chrome\Application\chrome.exe")));
            BrowserCard edge = new BrowserCard("Microsoft Edge", "Edge",
                BrowserFinder.Find("msedge.exe", BrowserFinder.Paths(@"Microsoft\Edge\Application\msedge.exe")));
            BrowserCard firefox = new BrowserCard("Mozilla Firefox", "Firefox",
                BrowserFinder.Find("firefox.exe", BrowserFinder.Paths(@"Mozilla Firefox\firefox.exe")));
            cards.Add(chrome); cards.Add(edge); cards.Add(firefox);
            int cg = S(14);
            int cardW = (cw - cg * 2) / 3;
            for (int i = 0; i < cards.Count; i++)
            {
                BrowserCard c = cards[i];
                c.Location = new Point(x + i * (cardW + cg), S(292));
                c.Size = new Size(cardW, S(90));
                BrowserCard cc = c;
                c.Click += delegate { SelectBrowser(cc); };
                Controls.Add(c);
            }

            // 4 - Nome
            AddStep("4", "Nome do atalho", x, S(396), cw);
            txtName = new InputBox { Location = new Point(x, S(422)), Size = new Size(cw, S(38)), Radius = S(8), Pad = S(12) };
            txtName.Cue = "ex.: TOTVS Produção";
            txtName.Box.MaxLength = 120;
            txtName.Box.TextChanged += delegate { if (!settingName) nameEdited = txtName.Box.Text.Trim().Length > 0; };
            Controls.Add(txtName);
            string desk = DesktopPath();
            lblNameHint = AddHint("Será criado na Área de Trabalho de " + Environment.UserName +
                (string.IsNullOrEmpty(desk) ? "" : "  (" + desk + ")"), x, S(464), cw);
            lblNameHint.AutoEllipsis = true;

            // 5 - Ícone do atalho
            AddStep("5", "Ícone do atalho", x, S(494), cw);
            string iconsDir = FindIconsDir();
            AddIconCard("totvs_azul", "TOTVS Azul", iconsDir != null ? Path.Combine(iconsDir, "totvs_azul.ico") : null);
            AddIconCard("totvs_minimal", "TOTVS Clássico", iconsDir != null ? Path.Combine(iconsDir, "totvs_minimal.ico") : null);
            AddIconCard("totvs_escuro", "TOTVS Escuro", iconsDir != null ? Path.Combine(iconsDir, "totvs_escuro.ico") : null);
            browserIconCard = new IconCard("browser", "Navegador", null);
            iconCards.Add(browserIconCard);

            int ig = S(12);
            int iconCardW = (cw - ig * (iconCards.Count - 1)) / iconCards.Count;
            for (int i = 0; i < iconCards.Count; i++)
            {
                IconCard ic = iconCards[i];
                ic.Location = new Point(x + i * (iconCardW + ig), S(520));
                ic.Size = new Size(iconCardW, S(92));
                IconCard icc = ic;
                ic.Click += delegate { SelectIcon(icc); };
                Controls.Add(ic);
            }
            if (iconCards.Count > 0) SelectIcon(iconCards[0]);

            // Rodapé
            btnCreate = new RoundedButton
            {
                Text = "Criar atalho",
                Font = new Font("Segoe UI Semibold", 10.5f),
                Size = new Size(S(170), S(44)),
                Location = new Point(W - S(28) - S(170), S(646)),
                Radius = S(10)
            };
            btnCreate.Click += delegate { CreateShortcut(); };
            Controls.Add(btnCreate);
            AcceptButton = btnCreate;

            lblStatus = new Label
            {
                Location = new Point(x, S(642)),
                Size = new Size(btnCreate.Left - x - S(16), S(52)),
                ForeColor = Theme.Muted,
                BackColor = Theme.Bg,
                Font = new Font("Segoe UI", 9f),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Preencha os campos e clique em \"Criar atalho\"."
            };
            Controls.Add(lblStatus);

            // Ordem de tabulação
            int ti = 0;
            txtAgent.TabIndex = ti++; btnDrop.TabIndex = ti++; btnBrowse.TabIndex = ti++;
            txtUrl.TabIndex = ti++; txtName.TabIndex = ti++; btnCreate.TabIndex = ti++;

            // Menu de WebAgents
            agentMenu = new ContextMenuStrip
            {
                Renderer = new DarkRenderer(),
                BackColor = Theme.Card,
                ForeColor = Theme.Text,
                Font = new Font("Segoe UI", 9.5f),
                ShowImageMargin = false
            };

            // Navegador padrão: o primeiro disponível
            foreach (BrowserCard c in cards) if (c.Available) { SelectBrowser(c); break; }
        }

        RoundedButton SecondaryButton(string text, Point loc, Size size)
        {
            return new RoundedButton
            {
                Text = text,
                Location = loc,
                Size = size,
                Radius = S(8),
                Normal = Theme.Card,
                Hover = Theme.CardHover,
                Pressed = Theme.Border,
                BorderColor = Theme.Border,
                ForeColor = Theme.Text,
                Font = new Font("Segoe UI", 9.5f)
            };
        }

        void AddStep(string n, string text, int x, int y, int w)
        {
            StepLabel s = new StepLabel { Number = n, Text = text, Location = new Point(x, y), Size = new Size(w, S(22)) };
            Controls.Add(s);
        }

        Label AddHint(string text, int x, int y, int w)
        {
            Label l = new Label
            {
                Text = text,
                Location = new Point(x + S(2), y),
                Size = new Size(w - S(2), S(20)),
                ForeColor = Theme.Muted,
                BackColor = Theme.Bg,
                Font = fHint,
                AutoEllipsis = true
            };
            Controls.Add(l);
            return l;
        }

        void PaintHeader(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(S(20), S(13), S(36), S(36));
            using (GraphicsPath p = Gfx.Round(r, S(9)))
            using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(0, 182, 236), Color.FromArgb(0, 100, 180), 45f))
                g.FillPath(b, p);
            using (Font f = new Font("Segoe UI", 15f, FontStyle.Bold))
                TextRenderer.DrawText(g, "T", f, r, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, "Criador de Atalhos - Bertoi Informática", fTitle, new Point(S(66), S(10)), Theme.Text);
            TextRenderer.DrawText(g, "Protheus WebApp  •  WebAgent", fSub, new Point(S(67), S(34)), Theme.Muted);
            using (Pen pen = new Pen(Theme.Border))
            {
                g.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
                g.DrawLine(pen, 0, 0, header.Width, 0);
                g.DrawLine(pen, 0, 0, 0, header.Height);
                g.DrawLine(pen, header.Width - 1, 0, header.Width - 1, header.Height);
            }
        }

        void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); // WM_NCLBUTTONDOWN, HTCAPTION
        }

        // ------------------------------------------------------- WebAgent
        void ScanAgents()
        {
            SetHint(lblAgentStatus, "Procurando WebAgents instalados...", Theme.Muted);
            Thread t = new Thread(delegate()
            {
                List<AgentInfo> list;
                try { list = AgentFinder.FindAll(); } catch { list = new List<AgentInfo>(); }
                try { BeginInvoke(new MethodInvoker(delegate { agents = list; OnAgentsLoaded(); })); } catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        void OnAgentsLoaded()
        {
            AutoCompleteStringCollection ac = new AutoCompleteStringCollection();
            foreach (AgentInfo a in agents) ac.Add(a.Name);
            txtAgent.Box.AutoCompleteCustomSource = ac;
            txtAgent.Box.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtAgent.Box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            if (txtAgent.Box.Text.Trim().Length == 0 && agents.Count == 1)
                txtAgent.Box.Text = agents[0].Name;
            else
                ValidateAgent();
        }

        string ValidateAgent()
        {
            string text = txtAgent.Box.Text.Trim();
            if (text.Length == 0)
            {
                if (agents.Count > 1)
                    SetHint(lblAgentStatus, agents.Count + " WebAgents encontrados — clique na seta para escolher.", Theme.Warn);
                else if (agents.Count == 0)
                    SetHint(lblAgentStatus, "Nenhum WebAgent encontrado automaticamente. Digite o nome da pasta ou use Procurar.", Theme.Warn);
                else
                    SetHint(lblAgentStatus, "Digite o nome da pasta do WebAgent.", Theme.Muted);
                return null;
            }
            string exe = AgentFinder.Resolve(text, agents);
            if (exe != null)
                SetHint(lblAgentStatus, "✓  " + exe, Theme.Ok);
            else
                SetHint(lblAgentStatus, "✕  WebAgent não encontrado para \"" + text + "\".", Theme.Error);
            return exe;
        }

        void ShowAgentMenu()
        {
            agentMenu.Items.Clear();
            if (agents.Count == 0)
            {
                ToolStripMenuItem none = new ToolStripMenuItem("Nenhum WebAgent encontrado") { Enabled = false };
                agentMenu.Items.Add(none);
            }
            foreach (AgentInfo a in agents)
            {
                string parent = Path.GetDirectoryName(a.Folder);
                ToolStripMenuItem it = new ToolStripMenuItem(a.Name + "      " + parent);
                it.ToolTipText = a.Exe;
                AgentInfo aa = a;
                it.Click += delegate
                {
                    // Pastas no local padrão do usuário entram só pelo nome; as demais, com caminho completo.
                    string resolved = AgentFinder.Resolve(aa.Name, agents);
                    txtAgent.Box.Text = string.Equals(resolved, aa.Exe, StringComparison.OrdinalIgnoreCase) ? aa.Name : aa.Folder;
                    txtAgent.Box.SelectionStart = txtAgent.Box.Text.Length;
                };
                agentMenu.Items.Add(it);
            }
            agentMenu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem refresh = new ToolStripMenuItem("Atualizar lista");
            refresh.Click += delegate { ScanAgents(); };
            agentMenu.Items.Add(refresh);
            ToolStripMenuItem browse = new ToolStripMenuItem("Procurar pasta...");
            browse.Click += delegate { BrowseAgent(); };
            agentMenu.Items.Add(browse);

            agentMenu.MinimumSize = new Size(btnBrowse.Right - txtAgent.Left, 0);
            agentMenu.Show(txtAgent, new Point(0, txtAgent.Height + S(4)));
        }

        void BrowseAgent()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Selecione o executável do WebAgent";
                dlg.Filter = "WebAgent (*web*agent*.exe)|*web*agent*.exe|Executáveis (*.exe)|*.exe";
                dlg.CheckFileExists = true;
                try
                {
                    string start = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs");
                    if (Directory.Exists(start)) dlg.InitialDirectory = start;
                }
                catch { }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string folder = Path.GetDirectoryName(dlg.FileName);
                    string byFolder = AgentFinder.FindExe(folder);
                    txtAgent.Box.Text = string.Equals(byFolder, dlg.FileName, StringComparison.OrdinalIgnoreCase) ? folder : dlg.FileName;
                    txtAgent.Box.SelectionStart = txtAgent.Box.Text.Length;
                }
            }
        }

        // ------------------------------------------------------------- ERP
        bool ValidateUrl()
        {
            string url = txtUrl.Box.Text.Trim();
            if (url.Length == 0)
            {
                SetHint(lblUrlHint, "Informe o endereço completo do Protheus WebApp (http:// ou https://).", Theme.Muted);
                return false;
            }
            Uri uri;
            bool ok = url.IndexOf('"') < 0 && url.IndexOf(' ') < 0 &&
                      Uri.TryCreate(url, UriKind.Absolute, out uri) &&
                      (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
                      !string.IsNullOrEmpty(uri.Host);
            if (ok) SetHint(lblUrlHint, "✓  Endereço válido.", Theme.Ok);
            else SetHint(lblUrlHint, "✕  O endereço deve começar com http:// ou https:// (sem espaços).", Theme.Error);
            return ok;
        }

        // -------------------------------------------------------- Navegador
        void SelectBrowser(BrowserCard c)
        {
            if (!c.Available) { SetStatus(c.BrowserName + " não está instalado neste computador.", Theme.Warn); return; }
            selected = c;
            foreach (BrowserCard b in cards) { b.Selected = b == c; b.Invalidate(); }
            if (browserIconCard != null)
            {
                try
                {
                    using (Icon ic = Icon.ExtractAssociatedIcon(c.ExePath))
                        browserIconCard.Preview = ic.ToBitmap();
                }
                catch { browserIconCard.Preview = null; }
                browserIconCard.Invalidate();
            }
            if (!nameEdited)
            {
                settingName = true;
                txtName.Box.Text = "TOTVS - " + c.ShortName;
                settingName = false;
            }
        }

        // ------------------------------------------------------------ Ícone
        static string FindIconsDir()
        {
            List<string> dirs = new List<string>();
            if (!string.IsNullOrEmpty(Program.IconPath))
            {
                string d = Path.GetDirectoryName(Program.IconPath);
                if (!string.IsNullOrEmpty(d)) dirs.Add(Path.Combine(d, "icones"));
            }
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrEmpty(baseDir))
            {
                dirs.Add(Path.Combine(baseDir, "icones"));
                dirs.Add(Path.Combine(baseDir, "programa", "icones"));
            }
            foreach (string d in dirs)
            {
                try { if (Directory.Exists(d)) return d; } catch { }
            }
            return null;
        }

        void AddIconCard(string key, string title, string icoPath)
        {
            if (string.IsNullOrEmpty(icoPath) || !File.Exists(icoPath)) return;
            iconCards.Add(new IconCard(key, title, icoPath));
        }

        void SelectIcon(IconCard ic)
        {
            selectedIcon = ic;
            foreach (IconCard c in iconCards) { c.Selected = c == ic; c.Invalidate(); }
        }

        string ResolveShortcutIconLocation()
        {
            if (selectedIcon != null && !string.IsNullOrEmpty(selectedIcon.IcoPath) && File.Exists(selectedIcon.IcoPath))
            {
                // Copia o .ico para uma pasta persistente do usuário para que o atalho nunca perca o ícone
                // mesmo que a pasta do script seja movida ou apagada depois.
                try
                {
                    string la = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    if (!string.IsNullOrEmpty(la))
                    {
                        string destDir = Path.Combine(la, "CriadorAtalhosTOTVS", "icones");
                        Directory.CreateDirectory(destDir);
                        string destIco = Path.Combine(destDir, Path.GetFileName(selectedIcon.IcoPath));
                        File.Copy(selectedIcon.IcoPath, destIco, true);
                        return destIco + ",0";
                    }
                }
                catch { }
                return selectedIcon.IcoPath + ",0";
            }
            return selected.ExePath + ",0";
        }

        // ------------------------------------------------------------ Criar
        static string DesktopPath()
        {
            try { return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory); }
            catch { return null; }
        }

        static string SanitizeFileName(string name)
        {
            if (name == null) return "";
            foreach (char ch in Path.GetInvalidFileNameChars()) name = name.Replace(ch.ToString(), "");
            return name.Trim().TrimEnd('.', ' ');
        }

        void CreateShortcut()
        {
            string exe = ValidateAgent();
            if (exe == null)
            {
                SetStatus("Informe uma pasta de WebAgent válida (instalada previamente).", Theme.Error);
                txtAgent.Box.Focus();
                return;
            }
            if (!ValidateUrl())
            {
                SetStatus("Informe um endereço de ERP válido.", Theme.Error);
                txtUrl.Box.Focus();
                return;
            }
            if (selected == null || !selected.Available || !File.Exists(selected.ExePath))
            {
                SetStatus("Selecione um navegador instalado.", Theme.Error);
                return;
            }
            string name = SanitizeFileName(txtName.Box.Text);
            if (name.Length == 0)
            {
                SetStatus("Informe um nome válido para o atalho.", Theme.Error);
                txtName.Box.Focus();
                return;
            }
            string desktop = DesktopPath();
            if (string.IsNullOrEmpty(desktop) || !Directory.Exists(desktop))
            {
                SetStatus("Não foi possível localizar a Área de Trabalho do usuário.", Theme.Error);
                return;
            }

            string url = txtUrl.Box.Text.Trim();
            string lnk = Path.Combine(desktop, name + ".lnk");
            if (File.Exists(lnk))
            {
                DialogResult r = MessageBox.Show(this,
                    "Já existe um atalho chamado \"" + name + "\" na Área de Trabalho.\n\nDeseja substituí-lo?",
                    "Atalho existente", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (r != DialogResult.Yes) { SetStatus("Operação cancelada. Nenhum atalho foi alterado.", Theme.Muted); return; }
            }

            string args = "launch \"" + url + "\" --browser=\"" + selected.ExePath + "\"";
            string iconLoc = ResolveShortcutIconLocation();
            try
            {
                Cursor = Cursors.WaitCursor;
                ShortcutWriter.Create(lnk, exe, args, Path.GetDirectoryName(exe),
                    iconLoc, "TOTVS Protheus (" + selected.ShortName + ") - " + url);
            }
            catch (Exception ex)
            {
                Exception real = (ex is TargetInvocationException && ex.InnerException != null) ? ex.InnerException : ex;
                SetStatus("Falha ao criar o atalho: " + real.Message, Theme.Error);
                return;
            }
            finally { Cursor = Cursors.Default; }

            if (!File.Exists(lnk))
            {
                SetStatus("O Windows não conseguiu gravar o atalho na Área de Trabalho.", Theme.Error);
                return;
            }
            SaveSettings();
            SetStatus("✓  Atalho \"" + name + "\" criado com sucesso na Área de Trabalho.", Theme.Ok);
            ShowSuccessAnimation(name);
        }

        void ShowSuccessAnimation(string shortcutName)
        {
            if (successOverlay != null)
            {
                Controls.Remove(successOverlay);
                successOverlay.Dispose();
                successOverlay = null;
            }
            SuccessOverlay ov = new SuccessOverlay(this, "Atalho criado com sucesso !", shortcutName + ".lnk na Área de Trabalho", k);
            ov.Finished += delegate
            {
                if (successOverlay == ov) successOverlay = null;
                Controls.Remove(ov);
                ov.Dispose();
            };
            successOverlay = ov;
            Controls.Add(ov);
            ov.BringToFront();
        }

        // ------------------------------------------------------- Utilidades
        void SetHint(Label l, string text, Color c) { l.Text = text; l.ForeColor = c; }
        void SetStatus(string text, Color c) { lblStatus.Text = text; lblStatus.ForeColor = c; }

        void LoadSettings()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegPath))
                {
                    if (key == null) return;
                    string a = key.GetValue("WebAgent") as string;
                    string u = key.GetValue("ERP") as string;
                    string icKey = key.GetValue("Icon") as string;
                    if (!string.IsNullOrEmpty(a)) txtAgent.Box.Text = a;
                    if (!string.IsNullOrEmpty(u)) txtUrl.Box.Text = u;
                    if (!string.IsNullOrEmpty(icKey))
                        foreach (IconCard c in iconCards)
                            if (string.Equals(c.Key, icKey, StringComparison.OrdinalIgnoreCase)) { SelectIcon(c); break; }
                }
            }
            catch { }
        }

        void SaveSettings()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegPath))
                {
                    key.SetValue("WebAgent", txtAgent.Box.Text.Trim());
                    key.SetValue("ERP", txtUrl.Box.Text.Trim());
                    if (selectedIcon != null) key.SetValue("Icon", selectedIcon.Key);
                }
            }
            catch { }
        }
    }
}
