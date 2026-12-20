using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// An on/off switch. INHERITANCE: it IS a CheckBox (Checked, CheckedChanged still work),
    /// we only paint it as a modern pill with a knob that slides (150 ms animation).
    /// Used for the theme toggle, "Remember me" and "Active" on the users page.
    /// </summary>
    [ToolboxItem(true)]
    public class ToggleSwitch : CheckBox, IThemeable
    {
        private readonly Animation knobAnimation = new Animation();

        /// <summary>Sets up a double-buffered, owner-painted check box.</summary>
        public ToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.AutoSize = false;
            this.Size = new Size(160, 28);
            this.Cursor = Cursors.Hand;
            this.Font = new Font(Theme.FontFamilyName, 10F);
            knobAnimation.Tick += new EventHandler(this.KnobAnimation_Tick);
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        /// <summary>Slide the knob to the new side.</summary>
        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            if (IsHandleCreated)
            {
                knobAnimation.AnimateTo(Checked ? 1f : 0f, 150);
            }
            else
            {
                knobAnimation.SetValue(Checked ? 1f : 0f);
            }
        }

        /// <summary>The first time the control is shown, the knob jumps to the right side.</summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            knobAnimation.SetValue(Checked ? 1f : 0f);
        }

        private void KnobAnimation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        /// <summary>Draws the pill track, the white knob and the text on the right.</summary>
        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            int trackHeight = DrawingHelper.Scale(this, 22);
            int trackWidth = DrawingHelper.Scale(this, 42);
            RectangleF track = new RectangleF(1, (Height - trackHeight) / 2f, trackWidth, trackHeight);
            float progress = knobAnimation.Value;

            Color off = Theme.Blend(Theme.Border, Theme.TextMuted, 0.4f);
            Color on = Enabled ? Theme.Accent : Theme.TextMuted;
            DrawingHelper.FillRounded(g, Theme.Blend(off, on, progress), track, trackHeight / 2f);

            float knobSize = trackHeight - DrawingHelper.ScaleF(this, 6);
            float knobX = track.X + 3 + (trackWidth - knobSize - 6) * progress;
            using (SolidBrush knob = new SolidBrush(Color.White))
            {
                g.FillEllipse(knob, knobX, track.Y + 3, knobSize, knobSize);
            }

            if (Text.Length > 0)
            {
                Rectangle textArea = new Rectangle(trackWidth + DrawingHelper.Scale(this, 10), 0,
                    Width - trackWidth - DrawingHelper.Scale(this, 10), Height);
                DrawingHelper.DrawText(g, Text, Font, Enabled ? ForeColor : Theme.TextMuted, textArea,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            if (Focused && ShowFocusCues)
            {
                RectangleF ring = track;
                ring.Inflate(2, 2);
                DrawingHelper.DrawRounded(g, Theme.WithAlpha(Theme.Accent, 140), 1.2f, ring, ring.Height / 2);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                knobAnimation.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
