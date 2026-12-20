using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// Small drawing tools shared by all custom controls: rounded rectangles,
    /// soft shadows, icons and DPI scaling. Keeping them here avoids repeating
    /// the same GDI+ code in every control.
    /// </summary>
    public static class DrawingHelper
    {
        /// <summary>
        /// Builds a rectangle with round corners as a GraphicsPath
        /// (four quarter-circle arcs joined by straight lines).
        /// The caller must Dispose the path (we always use "using").
        /// </summary>
        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (diameter <= 1)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Fills a rounded rectangle with one color.</summary>
        public static void FillRounded(Graphics g, Color color, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPath(brush, path);
            }
        }

        /// <summary>Draws the outline of a rounded rectangle.</summary>
        public static void DrawRounded(Graphics g, Color color, float width, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
            using (Pen pen = new Pen(color, width))
            {
                g.DrawPath(pen, path);
            }
        }

        /// <summary>
        /// Draws a soft shadow under a card: several rounded rectangles on top of each other,
        /// each a little bigger and more transparent. Together they look like a blur.
        /// </summary>
        public static void DrawShadow(Graphics g, RectangleF cardRect, float radius, int depth)
        {
            if (depth <= 0)
            {
                return;
            }
            int baseAlpha = Theme.IsDark ? 40 : 14;
            for (int i = depth; i >= 1; i--)
            {
                RectangleF layer = cardRect;
                layer.Inflate(i * 0.8f, i * 0.8f);
                layer.Offset(0, depth / 3f);
                int alpha = baseAlpha * (depth - i + 1) / depth;
                FillRounded(g, Theme.WithAlpha(Theme.Shadow, alpha), layer, radius + i);
            }
        }

        /// <summary>Turns on anti-aliasing so circles and curves have smooth edges.</summary>
        public static void SetHighQuality(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        /// <summary>
        /// Converts a size in "design pixels" (100 % scaling) to real pixels for this control's screen.
        /// At 150 % scaling DeviceDpi is 144, so 10 becomes 15. This keeps custom drawing sharp on High DPI.
        /// </summary>
        public static int Scale(Control control, int value)
        {
            return (int)Math.Round(value * control.DeviceDpi / 96f);
        }

        /// <summary>Same as Scale(), for float values.</summary>
        public static float ScaleF(Control control, float value)
        {
            return value * control.DeviceDpi / 96f;
        }

        /// <summary>Draws one icon (a character of the icon font) centered in a rectangle.</summary>
        public static void DrawIcon(Graphics g, string glyph, Font font, Color color, Rectangle area)
        {
            if (string.IsNullOrEmpty(glyph))
            {
                return;
            }
            TextRenderer.DrawText(g, glyph, font, area, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        /// <summary>Draws text inside a rectangle with the given alignment flags.</summary>
        public static void DrawText(Graphics g, string text, Font font, Color color, Rectangle area, TextFormatFlags flags)
        {
            TextRenderer.DrawText(g, text, font, area, color, flags | TextFormatFlags.NoPrefix);
        }

        /// <summary>Returns the background color of the parent (used to paint outside rounded corners).</summary>
        public static Color GetParentBackColor(Control control)
        {
            if (control.Parent != null)
            {
                return control.Parent.BackColor;
            }
            return Theme.Background;
        }

        /// <summary>
        /// Draws the LearnSharp logo: a rounded square with an accent gradient and "C#" inside.
        /// It is drawn in code, so it is always sharp at any size and needs no image file.
        /// </summary>
        public static void DrawLogo(Graphics g, Rectangle area, Font font)
        {
            if (area.Width <= 2 || area.Height <= 2)
            {
                return;
            }
            using (GraphicsPath path = RoundedRect(area, area.Width / 4f))
            using (LinearGradientBrush brush = new LinearGradientBrush(area, Theme.Accent, Theme.Accent2, 45f))
            {
                g.FillPath(brush, path);
            }
            DrawText(g, "C#", font, Color.White, area,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>Gets up to two initials from a full name, for example "Ana Martin" gives "AM".</summary>
        public static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return "?";
            }
            string[] parts = fullName.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = parts[0].Substring(0, 1);
            if (parts.Length > 1)
            {
                initials += parts[parts.Length - 1].Substring(0, 1);
            }
            return initials.ToUpper();
        }
    }
}
