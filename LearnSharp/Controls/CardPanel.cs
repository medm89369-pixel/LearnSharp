using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// A rounded "card" with a soft shadow, used everywhere to group controls.
    /// INHERITANCE: it is a Panel, so in the Designer you can drop controls into it.
    ///
    /// Trick: the panel's BackColor is the CARD color, so every child (Label, CheckBox...)
    /// automatically gets the card color as its background. Outside the rounded corners
    /// we paint the parent's color, so the corners look transparent.
    /// </summary>
    [ToolboxItem(true)]
    public class CardPanel : Panel, IThemeable
    {
        private int cornerRadius = Theme.RadiusLarge;
        private int shadowDepth = 6;
        private bool showBorder = true;
        private Color cardColor = Color.Empty;
        private Color accentStripe = Color.Empty;

        /// <summary>Double buffered (no flicker) and redrawn when resized.</summary>
        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.Padding = new Padding(16);
            this.Size = new Size(300, 180);
            this.BackColor = Theme.Surface;
        }

        /// <summary>How round the corners are.</summary>
        [Category("Appearance")]
        [DefaultValue(Theme.RadiusLarge)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                cornerRadius = Math.Max(0, value);
                Invalidate();
            }
        }

        /// <summary>Size of the soft shadow in pixels (0 = no shadow).</summary>
        [Category("Appearance")]
        [DefaultValue(6)]
        public int ShadowDepth
        {
            get { return shadowDepth; }
            set
            {
                shadowDepth = Math.Max(0, value);
                PerformLayout();
                Invalidate();
            }
        }

        /// <summary>Draw a thin border around the card.</summary>
        [Category("Appearance")]
        [DefaultValue(true)]
        public bool ShowBorder
        {
            get { return showBorder; }
            set
            {
                showBorder = value;
                Invalidate();
            }
        }

        /// <summary>Optional fixed card color. Empty = the theme's Surface color.</summary>
        [Category("Appearance")]
        public Color CardColor
        {
            get { return cardColor; }
            set
            {
                cardColor = value;
                ApplyTheme();
            }
        }

        /// <summary>Optional colored line on the left side of the card (empty = none).</summary>
        [Category("Appearance")]
        public Color AccentStripe
        {
            get { return accentStripe; }
            set
            {
                accentStripe = value;
                Invalidate();
            }
        }

        // The Designer saves CardColor / AccentStripe only when they are not empty.
        private bool ShouldSerializeCardColor() { return !cardColor.IsEmpty; }
        private void ResetCardColor() { CardColor = Color.Empty; }
        private bool ShouldSerializeAccentStripe() { return !accentStripe.IsEmpty; }
        private void ResetAccentStripe() { AccentStripe = Color.Empty; }

        /// <summary>
        /// BackColor always comes from the theme (ApplyTheme), so the Designer must not save it.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        /// <summary>The color the card is filled with now.</summary>
        [Browsable(false)]
        public Color EffectiveCardColor
        {
            get { return cardColor.IsEmpty ? Theme.Surface : cardColor; }
        }

        /// <summary>Takes the card color from the theme and repaints.</summary>
        public void ApplyTheme()
        {
            this.BackColor = EffectiveCardColor;
            this.ForeColor = Theme.TextPrimary;
            Invalidate();
        }

        /// <summary>
        /// The area where child controls are placed: inside the padding AND inside the shadow,
        /// so docked children never cover the shadow.
        /// </summary>
        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle area = base.DisplayRectangle;
                int margin = DrawingHelper.Scale(this, shadowDepth);
                return new Rectangle(area.X + margin, area.Y + margin / 2,
                    Math.Max(0, area.Width - margin * 2), Math.Max(0, area.Height - margin * 2));
            }
        }

        /// <summary>The rectangle of the card body (inside the shadow).</summary>
        protected RectangleF GetCardRectangle()
        {
            float margin = DrawingHelper.ScaleF(this, shadowDepth);
            return new RectangleF(margin, margin / 2f, Width - margin * 2 - 1, Height - margin * 2 - 1);
        }

        /// <summary>Paints parent color, then the shadow, the card and its border.</summary>
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            RectangleF card = GetCardRectangle();
            float radius = DrawingHelper.ScaleF(this, cornerRadius);
            DrawingHelper.DrawShadow(g, card, radius, DrawingHelper.Scale(this, shadowDepth));
            DrawingHelper.FillRounded(g, EffectiveCardColor, card, radius);

            if (!accentStripe.IsEmpty)
            {
                // Clip to the rounded card so the stripe follows the round corners
                using (System.Drawing.Drawing2D.GraphicsPath path = DrawingHelper.RoundedRect(card, radius))
                {
                    Region oldClip = g.Clip;
                    g.SetClip(path);
                    using (SolidBrush brush = new SolidBrush(accentStripe))
                    {
                        g.FillRectangle(brush, card.X, card.Y, DrawingHelper.ScaleF(this, 4), card.Height);
                    }
                    g.Clip = oldClip;
                }
            }

            if (showBorder)
            {
                DrawingHelper.DrawRounded(g, Theme.WithAlpha(Theme.Border, Theme.IsDark ? 255 : 200), 1f, card, radius);
            }
        }

        /// <summary>When the parent changes color the corners must be repainted.</summary>
        protected override void OnParentBackColorChanged(EventArgs e)
        {
            base.OnParentBackColorChanged(e);
            Invalidate();
        }
    }
}
