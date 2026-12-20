using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>What an answer card shows after the answer was checked.</summary>
    public enum OptionResult
    {
        /// <summary>Not checked yet.</summary>
        None,
        /// <summary>This is the correct answer (green).</summary>
        Correct,
        /// <summary>The user chose this and it is wrong (red).</summary>
        Wrong
    }

    /// <summary>
    /// A big clickable answer card for the quiz.
    /// INHERITANCE: it IS a RadioButton, so only one card in the same container can be checked -
    /// WinForms does that for us. We only change the painting: a rounded card with a letter circle
    /// (A, B, C, D), the answer text, and hover / selected / correct / wrong colors.
    /// </summary>
    [ToolboxItem(true)]
    public class OptionCard : RadioButton, IThemeable
    {
        private string letter = "A";
        private OptionResult result = OptionResult.None;
        private readonly Animation hoverAnimation = new Animation();

        /// <summary>Sets up an owner-painted radio button.</summary>
        public OptionCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.AutoSize = false;
            this.Size = new Size(500, 56);
            this.Cursor = Cursors.Hand;
            this.Font = new Font(Theme.FontFamilyName, 10.5F);
            hoverAnimation.Tick += new EventHandler(this.HoverAnimation_Tick);
        }

        /// <summary>The letter in the circle (A, B, C or D).</summary>
        [Category("Appearance")]
        [DefaultValue("A")]
        public string Letter
        {
            get { return letter; }
            set
            {
                letter = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Correct / Wrong coloring after checking the answer.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public OptionResult Result
        {
            get { return result; }
            set
            {
                result = value;
                Invalidate();
            }
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs eventargs)
        {
            base.OnMouseEnter(eventargs);
            hoverAnimation.AnimateTo(1f, 150);
        }

        protected override void OnMouseLeave(EventArgs eventargs)
        {
            base.OnMouseLeave(eventargs);
            hoverAnimation.AnimateTo(0f, 200);
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            Invalidate();
        }

        private void HoverAnimation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        /// <summary>Draws the card, the letter circle and the (wrapped) answer text.</summary>
        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            // Choose the colors: result colors win, then checked, then hover
            Color accent = Theme.Accent;
            if (result == OptionResult.Correct)
            {
                accent = Theme.Success;
            }
            else if (result == OptionResult.Wrong)
            {
                accent = Theme.Danger;
            }
            bool highlighted = Checked || result != OptionResult.None;

            Color border = Theme.Blend(Theme.Border, accent, highlighted ? 1f : hoverAnimation.Value * 0.6f);
            Color fill = highlighted
                ? Theme.Blend(Theme.Surface, accent, Theme.IsDark ? 0.2f : 0.09f)
                : Theme.Blend(Theme.Surface, Theme.SurfaceAlt, hoverAnimation.Value);

            RectangleF card = new RectangleF(1, 1, Width - 3, Height - 3);
            float radius = DrawingHelper.ScaleF(this, Theme.Radius);
            DrawingHelper.FillRounded(g, fill, card, radius);
            DrawingHelper.DrawRounded(g, border, highlighted ? 2f : 1f, card, radius);

            int circle = DrawingHelper.Scale(this, 32);
            Rectangle letterArea = new Rectangle(DrawingHelper.Scale(this, 14), (Height - circle) / 2, circle, circle);
            using (SolidBrush brush = new SolidBrush(highlighted ? accent : Theme.SurfaceAlt))
            {
                g.FillEllipse(brush, letterArea);
            }
            if (!highlighted)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    g.DrawEllipse(pen, letterArea);
                }
            }
            string mark = letter;
            if (result == OptionResult.Correct)
            {
                mark = "✓";
            }
            else if (result == OptionResult.Wrong)
            {
                mark = "✗";
            }
            DrawingHelper.DrawText(g, mark, Theme.BodyBold, highlighted ? Color.White : Theme.TextSecondary, letterArea,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            Rectangle textArea = new Rectangle(letterArea.Right + DrawingHelper.Scale(this, 14), 0,
                Width - letterArea.Right - DrawingHelper.Scale(this, 28), Height);
            DrawingHelper.DrawText(g, Text, Font, Enabled || highlighted ? Theme.TextPrimary : Theme.TextSecondary, textArea,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                RectangleF ring = card;
                ring.Inflate(-3, -3);
                DrawingHelper.DrawRounded(g, Theme.WithAlpha(accent, 120), 1f, ring, radius - 2);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                hoverAnimation.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
