using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// A dashboard tile: a small colored icon, a title, a BIG number and a trend text.
    /// When a new value is set with SetValue() the number COUNTS UP from 0 with an animation.
    /// The whole tile is painted in OnPaint (no child controls), so it is light and flicker-free.
    /// </summary>
    [ToolboxItem(true)]
    public class StatCard : UserControl, IThemeable
    {
        private string title = "Title";
        private string iconGlyph = Theme.IconChart;
        private string trendText = "";
        private string suffix = "";
        private string displayText = "";
        private int decimals;
        private double value;
        private Color iconColor = Color.Empty;
        private readonly Animation countAnimation = new Animation();

        /// <summary>Sets up a double-buffered tile.</summary>
        public StatCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.Size = new Size(220, 120);
            countAnimation.Tick += new EventHandler(this.CountAnimation_Tick);
            countAnimation.SetValue(0);
        }

        /// <summary>Small text above the number, for example "Lessons completed".</summary>
        [Category("Stat")]
        [DefaultValue("Title")]
        public string Title
        {
            get { return title; }
            set
            {
                title = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Icon character drawn in the colored circle.</summary>
        [Category("Stat")]
        [DefaultValue(Theme.IconChart)]
        public string IconGlyph
        {
            get { return iconGlyph; }
            set
            {
                iconGlyph = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Small colored text under the number, for example "+3 this week".</summary>
        [Category("Stat")]
        [DefaultValue("")]
        public string TrendText
        {
            get { return trendText; }
            set
            {
                trendText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Text after the number, for example " %".</summary>
        [Category("Stat")]
        [DefaultValue("")]
        public string Suffix
        {
            get { return suffix; }
            set
            {
                suffix = value ?? "";
                Invalidate();
            }
        }

        /// <summary>How many decimals the number shows.</summary>
        [Category("Stat")]
        [DefaultValue(0)]
        public int Decimals
        {
            get { return decimals; }
            set
            {
                decimals = Math.Max(0, Math.Min(3, value));
                Invalidate();
            }
        }

        /// <summary>
        /// When not empty this text is shown INSTEAD of the number
        /// (for example the name of the best category).
        /// </summary>
        [Category("Stat")]
        [DefaultValue("")]
        public string DisplayText
        {
            get { return displayText; }
            set
            {
                displayText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Color of the icon circle. Empty = accent color.</summary>
        [Category("Stat")]
        public Color IconColor
        {
            get { return iconColor; }
            set
            {
                iconColor = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeIconColor() { return !iconColor.IsEmpty; }
        private void ResetIconColor() { IconColor = Color.Empty; }

        /// <summary>The final value (without animation).</summary>
        [Category("Stat")]
        [DefaultValue(0.0)]
        public double Value
        {
            get { return value; }
            set
            {
                this.value = value;
                countAnimation.SetValue((float)value);
            }
        }

        /// <summary>Sets a new value and lets the number count up from 0 (400 ms).</summary>
        public void SetValue(double newValue)
        {
            value = newValue;
            countAnimation.SetValue(0);
            countAnimation.AnimateTo((float)newValue, 400);
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            this.BackColor = DrawingHelper.GetParentBackColor(this);
            Invalidate();
        }

        private void CountAnimation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        /// <summary>Draws the card, icon circle, title, animated number and trend.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            int shadow = DrawingHelper.Scale(this, 5);
            RectangleF card = new RectangleF(shadow, shadow / 2f, Width - shadow * 2 - 1, Height - shadow * 2 - 1);
            float radius = DrawingHelper.ScaleF(this, Theme.RadiusLarge);
            DrawingHelper.DrawShadow(g, card, radius, shadow);
            DrawingHelper.FillRounded(g, Theme.Surface, card, radius);
            DrawingHelper.DrawRounded(g, Theme.Border, 1f, card, radius);

            int pad = DrawingHelper.Scale(this, 16);
            int circle = DrawingHelper.Scale(this, 38);
            Color color = iconColor.IsEmpty ? Theme.Accent : iconColor;

            // Icon in a soft colored circle (top right)
            Rectangle iconArea = new Rectangle((int)card.Right - pad - circle, (int)card.Top + pad, circle, circle);
            using (SolidBrush brush = new SolidBrush(Theme.WithAlpha(color, Theme.IsDark ? 60 : 35)))
            {
                g.FillEllipse(brush, iconArea);
            }
            DrawingHelper.DrawIcon(g, iconGlyph, Theme.Icon, color, iconArea);

            // Title
            Rectangle titleArea = new Rectangle((int)card.Left + pad, (int)card.Top + pad, iconArea.Left - (int)card.Left - pad * 2 + pad / 2, DrawingHelper.Scale(this, 20));
            DrawingHelper.DrawText(g, title, Theme.Caption, Theme.TextSecondary, titleArea,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // The big number (or text)
            string text;
            if (displayText.Length > 0)
            {
                text = displayText;
            }
            else
            {
                text = Math.Round(countAnimation.Value, decimals).ToString("N" + decimals) + suffix;
            }
            Font valueFont = displayText.Length > 0 && displayText.Length > 8 ? Theme.H2 : Theme.H1;
            Rectangle valueArea = new Rectangle((int)card.Left + pad, titleArea.Bottom + DrawingHelper.Scale(this, 2),
                (int)card.Width - pad * 2, DrawingHelper.Scale(this, 40));
            DrawingHelper.DrawText(g, text, valueFont, Theme.TextPrimary, valueArea,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // Trend text at the bottom
            if (trendText.Length > 0)
            {
                Rectangle trendArea = new Rectangle((int)card.Left + pad, valueArea.Bottom,
                    (int)card.Width - pad * 2, (int)card.Bottom - valueArea.Bottom - DrawingHelper.Scale(this, 6));
                DrawingHelper.DrawText(g, trendText, Theme.Caption, color, trendArea,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                countAnimation.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
