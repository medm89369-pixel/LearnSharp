using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// A ring that shows a percentage, with the number in the middle.
    /// Used for course completion, category progress, the quiz score and the quiz timer.
    /// AnimateTo() makes the ring "sweep" to the new value.
    /// </summary>
    [ToolboxItem(true)]
    public class CircularProgress : Control, IThemeable
    {
        private float value;
        private int thickness = 10;
        private string centerText = "";
        private string subText = "";
        private Color progressColor = Color.Empty;
        private readonly Animation sweepAnimation = new Animation();

        /// <summary>Sets up a double-buffered control.</summary>
        public CircularProgress()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            this.Size = new Size(120, 120);
            sweepAnimation.Tick += new EventHandler(this.SweepAnimation_Tick);
        }

        /// <summary>The value from 0 to 100. Values outside are cut to that range (ENCAPSULATION).</summary>
        [Category("Progress")]
        [DefaultValue(0f)]
        public float Value
        {
            get { return value; }
            set
            {
                this.value = Math.Max(0, Math.Min(100, value));
                sweepAnimation.SetValue(this.value);
            }
        }

        /// <summary>Width of the ring in pixels.</summary>
        [Category("Progress")]
        [DefaultValue(10)]
        public int Thickness
        {
            get { return thickness; }
            set
            {
                thickness = Math.Max(2, value);
                Invalidate();
            }
        }

        /// <summary>Text in the middle. Empty = the percentage ("75%").</summary>
        [Category("Progress")]
        [DefaultValue("")]
        public string CenterText
        {
            get { return centerText; }
            set
            {
                centerText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Small text under the center text, for example "completed".</summary>
        [Category("Progress")]
        [DefaultValue("")]
        public string SubText
        {
            get { return subText; }
            set
            {
                subText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Ring color. Empty = accent color.</summary>
        [Category("Progress")]
        public Color ProgressColor
        {
            get { return progressColor; }
            set
            {
                progressColor = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeProgressColor() { return !progressColor.IsEmpty; }
        private void ResetProgressColor() { ProgressColor = Color.Empty; }

        /// <summary>Sweeps the ring from its current value to the new one (400 ms).</summary>
        public void AnimateTo(float newValue)
        {
            value = Math.Max(0, Math.Min(100, newValue));
            sweepAnimation.AnimateTo(value, 400);
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        private void SweepAnimation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        /// <summary>Draws the grey track ring, the colored arc and the text in the middle.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            float ring = DrawingHelper.ScaleF(this, thickness);
            float size = Math.Min(Width, Height) - ring - 2;
            if (size <= 4)
            {
                return;
            }
            RectangleF circle = new RectangleF((Width - size) / 2f, (Height - size) / 2f, size, size);

            using (Pen track = new Pen(Theme.Blend(Theme.Border, DrawingHelper.GetParentBackColor(this), 0.2f), ring))
            {
                g.DrawEllipse(track, circle);
            }

            float shown = sweepAnimation.Value;
            if (shown > 0.1f)
            {
                Color color = progressColor.IsEmpty ? Theme.Accent : progressColor;
                using (Pen arc = new Pen(color, ring))
                {
                    arc.StartCap = LineCap.Round;
                    arc.EndCap = LineCap.Round;
                    // -90 degrees = start at the top; 100 % = 360 degrees
                    g.DrawArc(arc, circle, -90, shown * 3.6f);
                }
            }

            string text = centerText.Length > 0 ? centerText : Math.Round(shown) + "%";
            Font bigFont = size > DrawingHelper.Scale(this, 100) ? Theme.H1 : Theme.H3;
            Rectangle middle = Rectangle.Round(circle);
            if (subText.Length > 0)
            {
                int half = middle.Height / 2;
                Rectangle top = new Rectangle(middle.X, middle.Y, middle.Width, half + DrawingHelper.Scale(this, 4));
                Rectangle bottom = new Rectangle(middle.X, middle.Y + half + DrawingHelper.Scale(this, 2), middle.Width, half);
                DrawingHelper.DrawText(g, text, bigFont, Theme.TextPrimary, top, TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
                DrawingHelper.DrawText(g, subText, Theme.Caption, Theme.TextSecondary, bottom, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);
            }
            else
            {
                DrawingHelper.DrawText(g, text, bigFont, Theme.TextPrimary, middle,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                sweepAnimation.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
