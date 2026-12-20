using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>The four (plus one) looks of a RoundedButton.</summary>
    public enum ButtonVariant
    {
        /// <summary>Filled with the accent color: the main action of a screen.</summary>
        Primary,
        /// <summary>Light background with a border: normal actions.</summary>
        Secondary,
        /// <summary>Red: dangerous actions such as Delete.</summary>
        Danger,
        /// <summary>No background until hovered: small toolbar actions.</summary>
        Ghost,
        /// <summary>Green: positive actions such as Check answer.</summary>
        Success
    }

    /// <summary>
    /// A modern button with round corners, hover/pressed color animation and an optional icon.
    /// INHERITANCE: it IS a Button (so Click, AcceptButton, DialogResult, TabIndex all still work);
    /// we only OVERRIDE OnPaint to draw it our own way (POLYMORPHISM).
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("Click")]
    public class RoundedButton : Button, IThemeable
    {
        private ButtonVariant variant = ButtonVariant.Primary;
        private string iconGlyph = "";
        private int cornerRadius = Theme.Radius;
        private bool isLoading;
        private bool isPressed;
        private float spinnerAngle;

        // 0 = normal color, 1 = hover color. Animated so the color changes smoothly (about 150 ms).
        private readonly Animation hoverAnimation = new Animation();
        // Separate timer for the spinning loading indicator.
        private readonly Timer spinnerTimer = new Timer();

        /// <summary>Sets up a flat, double-buffered button with a hand cursor.</summary>
        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.UseVisualStyleBackColor = false;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(130, 40);
            this.Font = new Font(Theme.FontFamilySemibold, 10F);

            hoverAnimation.Tick += new EventHandler(this.Animation_Tick);
            spinnerTimer.Interval = 30;
            spinnerTimer.Tick += new EventHandler(this.SpinnerTimer_Tick);
        }

        /// <summary>Which look the button has (Primary, Secondary, Danger, Ghost, Success).</summary>
        [Category("Appearance")]
        [DefaultValue(ButtonVariant.Primary)]
        [Description("The look of the button.")]
        public ButtonVariant Variant
        {
            get { return variant; }
            set
            {
                variant = value;
                Invalidate();
            }
        }

        /// <summary>
        /// One character of the icon font (Segoe Fluent Icons), drawn left of the text.
        /// Example: "\uE74E" is the save icon. Empty = no icon.
        /// </summary>
        [Category("Appearance")]
        [DefaultValue("")]
        [Description("Icon character from the Segoe Fluent Icons / MDL2 font.")]
        public string IconGlyph
        {
            get { return iconGlyph; }
            set
            {
                iconGlyph = value ?? "";
                Invalidate();
            }
        }

        /// <summary>How round the corners are, in pixels.</summary>
        [Category("Appearance")]
        [DefaultValue(Theme.Radius)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set
            {
                cornerRadius = Math.Max(0, value);
                Invalidate();
            }
        }

        /// <summary>
        /// While true the button shows a spinner and ignores clicks
        /// (used by "Sign in" while we check the password).
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get { return isLoading; }
            set
            {
                isLoading = value;
                if (isLoading)
                {
                    spinnerTimer.Start();
                }
                else
                {
                    spinnerTimer.Stop();
                }
                Invalidate();
                Update();   // repaint now, even if the UI thread is busy right after this
            }
        }

        /// <summary>Repaints with the current theme colors.</summary>
        public void ApplyTheme()
        {
            Invalidate();
        }

        // ---------------- Mouse states ----------------

        /// <summary>Mouse entered: animate toward the hover color.</summary>
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hoverAnimation.AnimateTo(1f, 150);
        }

        /// <summary>Mouse left: animate back to the normal color.</summary>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isPressed = false;
            hoverAnimation.AnimateTo(0f, 200);
        }

        /// <summary>Show the pressed (darker) color.</summary>
        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            isPressed = true;
            Invalidate();
        }

        /// <summary>Back to the hover color.</summary>
        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            isPressed = false;
            Invalidate();
        }

        /// <summary>Ignore clicks while loading.</summary>
        protected override void OnClick(EventArgs e)
        {
            if (isLoading)
            {
                return;
            }
            base.OnClick(e);
        }

        /// <summary>A disabled button must look grey.</summary>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        private void Animation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void SpinnerTimer_Tick(object sender, EventArgs e)
        {
            spinnerAngle = (spinnerAngle + 18) % 360;
            Invalidate();
        }

        // ---------------- Colors ----------------

        /// <summary>The background color for the current variant and state.</summary>
        private Color GetBackColor()
        {
            if (!Enabled)
            {
                return variant == ButtonVariant.Ghost ? Color.Transparent : Theme.Blend(Theme.Border, Theme.Surface, 0.3f);
            }

            Color normal;
            Color hover;
            switch (variant)
            {
                case ButtonVariant.Secondary:
                    normal = Theme.SurfaceAlt;
                    hover = Theme.AccentSoft;
                    break;
                case ButtonVariant.Danger:
                    normal = Theme.Danger;
                    hover = Theme.Blend(Theme.Danger, Color.Black, 0.12f);
                    break;
                case ButtonVariant.Success:
                    normal = Theme.Success;
                    hover = Theme.Blend(Theme.Success, Color.Black, 0.12f);
                    break;
                case ButtonVariant.Ghost:
                    normal = Theme.WithAlpha(Theme.AccentSoft, 0);
                    hover = Theme.AccentSoft;
                    break;
                default:
                    normal = Theme.Accent;
                    hover = Theme.AccentHover;
                    break;
            }

            Color color = Theme.Blend(normal, hover, hoverAnimation.Value);
            if (isPressed)
            {
                color = Theme.Blend(color, Color.Black, 0.12f);
            }
            return color;
        }

        /// <summary>The text/icon color for the current variant and state.</summary>
        private Color GetTextColor()
        {
            if (!Enabled)
            {
                return Theme.TextMuted;
            }
            switch (variant)
            {
                case ButtonVariant.Secondary:
                    return Theme.TextPrimary;
                case ButtonVariant.Ghost:
                    return Theme.Blend(Theme.TextSecondary, Theme.Accent, hoverAnimation.Value);
                case ButtonVariant.Primary:
                    return Theme.OnAccent;
                default:
                    return Color.White;
            }
        }

        // ---------------- Painting ----------------

        /// <summary>
        /// POLYMORPHISM: we replace the normal Button drawing.
        /// 1) paint the parent color (visible in the round corners), 2) the rounded background,
        /// 3) a border for Secondary, 4) icon + text (or the spinner), 5) a focus ring for keyboard users.
        /// </summary>
        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            float radius = DrawingHelper.ScaleF(this, cornerRadius);
            RectangleF body = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

            Color back = GetBackColor();
            if (back.A > 0)
            {
                DrawingHelper.FillRounded(g, back, body, radius);
            }
            if (variant == ButtonVariant.Secondary && Enabled)
            {
                DrawingHelper.DrawRounded(g, Theme.Blend(Theme.Border, Theme.Accent, hoverAnimation.Value * 0.6f), 1f, body, radius);
            }

            Color textColor = GetTextColor();
            if (isLoading)
            {
                DrawSpinner(g, textColor);
            }
            else
            {
                DrawContent(g, textColor);
            }

            if (Focused && ShowFocusCues)
            {
                RectangleF ring = body;
                ring.Inflate(-2.5f, -2.5f);
                DrawingHelper.DrawRounded(g, Theme.WithAlpha(variant == ButtonVariant.Primary ? Color.White : Theme.Accent, 180),
                    1.5f, ring, Math.Max(1, radius - 2));
            }
        }

        /// <summary>Draws the icon and the text centered together.</summary>
        private void DrawContent(Graphics g, Color color)
        {
            Size textSize = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding);
            int iconSize = string.IsNullOrEmpty(iconGlyph) ? 0 : DrawingHelper.Scale(this, 18);
            int gap = (iconSize > 0 && Text.Length > 0) ? DrawingHelper.Scale(this, 8) : 0;
            int totalWidth = iconSize + gap + (Text.Length > 0 ? textSize.Width : 0);
            int x = (Width - totalWidth) / 2;

            if (iconSize > 0)
            {
                DrawingHelper.DrawIcon(g, iconGlyph, Theme.IconSmall, color, new Rectangle(x, 0, iconSize, Height));
            }
            if (Text.Length > 0)
            {
                Rectangle textArea = new Rectangle(x + iconSize + gap, 0, textSize.Width + 2, Height);
                DrawingHelper.DrawText(g, Text, Font, color, textArea,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            }
        }

        /// <summary>The loading indicator: an arc that turns around (the angle changes every 30 ms).</summary>
        private void DrawSpinner(Graphics g, Color color)
        {
            int size = DrawingHelper.Scale(this, 18);
            Rectangle circle = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);
            using (Pen pen = new Pen(color, DrawingHelper.ScaleF(this, 2.5f)))
            {
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawArc(pen, circle, spinnerAngle, 270);
            }
        }

        /// <summary>Frees the timers together with the button.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                hoverAnimation.Dispose();
                spinnerTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
