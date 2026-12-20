using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// A round avatar with the user's initials on an accent gradient (no photo needed).
    /// </summary>
    [ToolboxItem(true)]
    public class AvatarCircle : Control, IThemeable
    {
        private string fullName = "User";

        /// <summary>Sets up a double-buffered control.</summary>
        public AvatarCircle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.Size = new Size(38, 38);
            this.Font = new Font(Theme.FontFamilySemibold, 10F);
        }

        /// <summary>The name the initials are taken from.</summary>
        [Category("Appearance")]
        [DefaultValue("User")]
        public string FullName
        {
            get { return fullName; }
            set
            {
                fullName = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        /// <summary>Gradient circle + initials.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);
            Rectangle circle = new Rectangle(0, 0, Math.Min(Width, Height) - 1, Math.Min(Width, Height) - 1);
            if (circle.Width < 4)
            {
                return;
            }
            using (LinearGradientBrush brush = new LinearGradientBrush(circle, Theme.Accent, Theme.Accent2, 45f))
            {
                g.FillEllipse(brush, circle);
            }
            DrawingHelper.DrawText(g, DrawingHelper.GetInitials(fullName), Font, Color.White, circle,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>
    /// A small rounded "pill" label, for badges like "ADMIN", "Beginner" or "Level 3".
    /// INHERITANCE: it is a Label; we paint the colored pill behind the text.
    /// </summary>
    [ToolboxItem(true)]
    public class PillLabel : Label, IThemeable
    {
        private Color pillColor = Color.Empty;
        private bool solid;

        /// <summary>Sets up an auto-sized, centered, double-buffered label.</summary>
        public PillLabel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.AutoSize = false;
            this.Size = new Size(80, 24);
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.Font = new Font(Theme.FontFamilySemibold, 8.5F);
        }

        /// <summary>The pill color. Empty = accent color.</summary>
        [Category("Appearance")]
        public Color PillColor
        {
            get { return pillColor; }
            set
            {
                pillColor = value;
                Invalidate();
            }
        }

        private bool ShouldSerializePillColor() { return !pillColor.IsEmpty; }
        private void ResetPillColor() { PillColor = Color.Empty; }

        /// <summary>True = filled pill with white text; false = soft tinted pill with colored text.</summary>
        [Category("Appearance")]
        [DefaultValue(false)]
        public bool Solid
        {
            get { return solid; }
            set
            {
                solid = value;
                Invalidate();
            }
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        /// <summary>Makes the pill exactly as wide as its text plus padding.</summary>
        public void FitToText()
        {
            Size size = TextRenderer.MeasureText(Text, Font);
            Width = size.Width + DrawingHelper.Scale(this, 20);
        }

        /// <summary>Draws the pill and the centered text.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            Color color = pillColor.IsEmpty ? Theme.Accent : pillColor;
            RectangleF pill = new RectangleF(0, 0, Width - 1, Height - 1);
            Color fill = solid ? color : Theme.WithAlpha(color, Theme.IsDark ? 60 : 35);
            DrawingHelper.FillRounded(g, fill, pill, Height / 2f);

            Color text = solid ? Color.White : (Theme.IsDark ? Theme.Blend(color, Color.White, 0.35f) : Theme.Blend(color, Color.Black, 0.2f));
            DrawingHelper.DrawText(g, Text, Font, text, ClientRectangle,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>
    /// A panel filled with a diagonal accent gradient (login brand side, "Continue learning" card).
    /// Children placed on it should have a transparent background.
    /// </summary>
    [ToolboxItem(true)]
    public class GradientPanel : Panel, IThemeable
    {
        private int cornerRadius;
        private float angle = 45f;

        /// <summary>Sets up a double-buffered panel.</summary>
        public GradientPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.Size = new Size(300, 200);
            this.ForeColor = Color.White;
        }

        /// <summary>Round corners (0 = square).</summary>
        [Category("Appearance")]
        [DefaultValue(0)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                cornerRadius = Math.Max(0, value);
                Invalidate();
            }
        }

        /// <summary>Direction of the gradient in degrees.</summary>
        [Category("Appearance")]
        [DefaultValue(45f)]
        public float GradientAngle
        {
            get { return angle; }
            set
            {
                angle = value;
                Invalidate();
            }
        }

        /// <summary>
        /// We make BackColor = the accent, so children with BackColor = Transparent
        /// get the gradient painted behind them by WinForms.
        /// </summary>
        public void ApplyTheme()
        {
            this.BackColor = Theme.Accent;
            Invalidate(true);
        }

        /// <summary>Draws the gradient (and two soft decorative circles).</summary>
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);
            if (Width < 2 || Height < 2)
            {
                return;
            }
            Rectangle area = new Rectangle(0, 0, Width, Height);
            using (GraphicsPath path = DrawingHelper.RoundedRect(new RectangleF(0, 0, Width - 1, Height - 1), DrawingHelper.ScaleF(this, cornerRadius)))
            using (LinearGradientBrush brush = new LinearGradientBrush(area, Theme.Accent, Theme.Accent2, angle))
            {
                g.FillPath(brush, path);
                Region oldClip = g.Clip;
                g.SetClip(path);
                using (SolidBrush soft = new SolidBrush(Color.FromArgb(28, Color.White)))
                {
                    g.FillEllipse(soft, Width - Height * 0.6f, -Height * 0.25f, Height * 0.9f, Height * 0.9f);
                    g.FillEllipse(soft, -Height * 0.2f, Height * 0.65f, Height * 0.6f, Height * 0.6f);
                }
                g.Clip = oldClip;
            }
        }
    }

    /// <summary>The LearnSharp logo mark, drawn in code (see DrawingHelper.DrawLogo).</summary>
    [ToolboxItem(true)]
    public class LogoMark : Control, IThemeable
    {
        /// <summary>Sets up a double-buffered control.</summary>
        public LogoMark()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            this.Size = new Size(36, 36);
            this.Font = new Font(Theme.FontFamilySemibold, 11F);
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        /// <summary>Draws the logo square.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (BackColor != Color.Transparent)
            {
                g.Clear(DrawingHelper.GetParentBackColor(this));
            }
            DrawingHelper.SetHighQuality(g);
            int size = Math.Min(Width, Height) - 1;
            DrawingHelper.DrawLogo(g, new Rectangle(0, 0, size, size), Font);
        }
    }

    /// <summary>
    /// A read-only RichTextBox that shows C# code with SYNTAX HIGHLIGHTING:
    /// keywords blue, strings green, comments grey, numbers orange, Types yellow.
    /// It uses regular expressions to find each kind of word and colors it.
    /// </summary>
    [ToolboxItem(true)]
    public class CodeViewer : RichTextBox, IThemeable
    {
        private string code = "";

        // The C# keywords we color. \b means "word boundary", so "int" does not match inside "print".
        private static readonly Regex KeywordPattern = new Regex(
            @"\b(using|namespace|class|struct|interface|enum|public|private|protected|internal|static|void|int|double|decimal|float|long|bool|char|string|var|const|new|return|if|else|switch|case|default|break|continue|for|foreach|in|while|do|try|catch|finally|throw|true|false|null|this|base|virtual|override|abstract|sealed|get|set|out|ref|readonly|object|is|as)\b");
        private static readonly Regex TypePattern = new Regex(@"\b[A-Z][A-Za-z0-9_]*\b");
        private static readonly Regex NumberPattern = new Regex(@"\b\d+(\.\d+)?[mMfFdD]?\b");
        private static readonly Regex StringPattern = new Regex("\\$?@?\"(\"\"|[^\"\\n])*\"|'(\\\\.|[^'\\n])'");
        private static readonly Regex CommentPattern = new Regex(@"//[^\n]*");

        /// <summary>Sets up a read-only, borderless, monospace box.</summary>
        public CodeViewer()
        {
            this.ReadOnly = true;
            this.BorderStyle = BorderStyle.None;
            this.Font = new Font("Consolas", 10.5F);
            this.WordWrap = false;
            this.DetectUrls = false;
            this.BackColor = Theme.CodeBackground;
            this.ForeColor = Theme.CodeText;
            this.Cursor = Cursors.IBeam;
        }

        /// <summary>The code to show. Setting it highlights it at once.</summary>
        [Category("Appearance")]
        [DefaultValue("")]
        public string Code
        {
            get { return code; }
            set
            {
                code = value ?? "";
                Highlight();
            }
        }

        /// <summary>Re-colors the code with the theme's code colors.</summary>
        public void ApplyTheme()
        {
            Highlight();
        }

        /// <summary>
        /// Puts the code in the box, then colors it in layers. Later layers win:
        /// types, then keywords, then numbers, then strings, then comments
        /// (so a keyword INSIDE a string or comment ends up with the string/comment color).
        /// </summary>
        private void Highlight()
        {
            BackColor = Theme.CodeBackground;
            Text = code.Replace("\r\n", "\n");
            SelectAll();
            SelectionColor = Theme.CodeText;

            ColorMatches(TypePattern, Theme.CodeType);
            ColorMatches(KeywordPattern, Theme.CodeKeyword);
            ColorMatches(NumberPattern, Theme.CodeNumber);
            ColorMatches(StringPattern, Theme.CodeString);
            ColorMatches(CommentPattern, Theme.CodeComment);

            Select(0, 0);
        }

        /// <summary>Selects every match of the pattern and gives it the color.</summary>
        private void ColorMatches(Regex pattern, Color color)
        {
            foreach (Match match in pattern.Matches(Text))
            {
                Select(match.Index, match.Length);
                SelectionColor = color;
            }
        }
    }
}
