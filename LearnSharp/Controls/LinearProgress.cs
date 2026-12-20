using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// A thin rounded progress bar (the normal ProgressBar looks old and cannot be colored).
    /// Used for the XP level bar, the quiz progress and the password strength meter.
    /// Changing Value animates the bar smoothly (300 ms).
    /// </summary>
    [ToolboxItem(true)]
    public class LinearProgress : Control, IThemeable
    {
        private int maximum = 100;
        private int value;
        private Color barColor = Color.Empty;
        private readonly Animation fillAnimation = new Animation();

        /// <summary>Sets up a double-buffered control.</summary>
        public LinearProgress()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.Size = new Size(200, 8);
            this.TabStop = false;
            fillAnimation.Tick += new EventHandler(this.FillAnimation_Tick);
        }

        /// <summary>The value of a full bar. Must be at least 1.</summary>
        [Category("Progress")]
        [DefaultValue(100)]
        public int Maximum
        {
            get { return maximum; }
            set
            {
                maximum = Math.Max(1, value);
                Invalidate();
            }
        }

        /// <summary>The current value (0..Maximum). Animated.</summary>
        [Category("Progress")]
        [DefaultValue(0)]
        public int Value
        {
            get { return value; }
            set
            {
                this.value = Math.Max(0, Math.Min(maximum, value));
                if (IsHandleCreated && Visible)
                {
                    fillAnimation.AnimateTo(this.value, 300);
                }
                else
                {
                    fillAnimation.SetValue(this.value);
                }
            }
        }

        /// <summary>Bar color. Empty = accent.</summary>
        [Category("Progress")]
        public Color BarColor
        {
            get { return barColor; }
            set
            {
                barColor = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeBarColor() { return !barColor.IsEmpty; }
        private void ResetBarColor() { BarColor = Color.Empty; }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        private void FillAnimation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        /// <summary>Draws the grey track and the colored part.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            RectangleF track = new RectangleF(0, 0, Width - 1, Height - 1);
            float radius = Height / 2f;
            DrawingHelper.FillRounded(g, Theme.Border, track, radius);

            float fill = (Width - 1) * fillAnimation.Value / maximum;
            if (fill >= 1)
            {
                Color color = barColor.IsEmpty ? Theme.Accent : barColor;
                DrawingHelper.FillRounded(g, color, new RectangleF(0, 0, Math.Max(fill, Height), Height - 1), radius);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                fillAnimation.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
