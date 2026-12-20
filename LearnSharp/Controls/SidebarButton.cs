using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// One navigation item of the left sidebar: an icon, a text, a hover background and,
    /// when it is the current page, an accent "indicator bar" on the left.
    /// When the sidebar is collapsed (narrow) only the icon is drawn.
    /// INHERITANCE: it inherits directly from Control and draws everything in OnPaint.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("Click")]
    public class SidebarButton : Control, IThemeable
    {
        private string iconGlyph = Theme.IconHome;
        private bool isActive;
        private string pageKey = "";
        private readonly Animation hoverAnimation = new Animation();

        /// <summary>Sets up a double-buffered, focusable control with a hand cursor.</summary>
        public SidebarButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            this.Size = new Size(220, 44);
            this.Cursor = Cursors.Hand;
            this.Font = new Font(Theme.FontFamilyName, 10F);
            this.TabStop = true;
            hoverAnimation.Tick += new EventHandler(this.HoverAnimation_Tick);
        }

        /// <summary>Icon character from the icon font.</summary>
        [Category("Appearance")]
        [DefaultValue(Theme.IconHome)]
        public string IconGlyph
        {
            get { return iconGlyph; }
            set
            {
                iconGlyph = value ?? "";
                Invalidate();
            }
        }

        /// <summary>True when this button belongs to the page that is open now.</summary>
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool IsActive
        {
            get { return isActive; }
            set
            {
                isActive = value;
                Invalidate();
            }
        }

        /// <summary>A short name of the page this button opens (for example "home").</summary>
        [Category("Behavior")]
        [DefaultValue("")]
        public string PageKey
        {
            get { return pageKey; }
            set { pageKey = value ?? ""; }
        }

        /// <summary>True when the button is too narrow for its text (collapsed sidebar).</summary>
        [Browsable(false)]
        public bool IsCollapsed
        {
            get { return Width < DrawingHelper.Scale(this, 120); }
        }

        /// <summary>Repaints with the theme colors.</summary>
        public void ApplyTheme()
        {
            this.BackColor = Theme.Sidebar;
            Invalidate();
        }

        /// <summary>The text changes what we draw, so repaint.</summary>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hoverAnimation.AnimateTo(1f, 150);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hoverAnimation.AnimateTo(0f, 200);
        }

        /// <summary>Keyboard users can press Enter or Space to "click".</summary>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        private void HoverAnimation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        /// <summary>Draws background (active or hover), the indicator bar, the icon and the text.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Sidebar);
            DrawingHelper.SetHighQuality(g);

            int margin = DrawingHelper.Scale(this, 8);
            RectangleF pill = new RectangleF(margin, 2, Width - margin * 2, Height - 4);
            float radius = DrawingHelper.ScaleF(this, 8);

            Color back = Theme.Blend(Theme.Sidebar, Theme.SidebarHover, hoverAnimation.Value);
            if (isActive)
            {
                back = Theme.SidebarActive;
            }
            DrawingHelper.FillRounded(g, back, pill, radius);

            if (isActive)
            {
                // The accent indicator bar on the left edge
                float barHeight = Height * 0.5f;
                RectangleF bar = new RectangleF(2, (Height - barHeight) / 2, DrawingHelper.ScaleF(this, 4), barHeight);
                DrawingHelper.FillRounded(g, Theme.Accent, bar, 2);
            }

            if (Focused && ShowFocusCues)
            {
                DrawingHelper.DrawRounded(g, Theme.WithAlpha(Theme.Accent, 160), 1.2f, pill, radius);
            }

            Color textColor = Theme.SidebarText;
            if (isActive)
            {
                textColor = Theme.SidebarIsDark ? Color.White : Theme.Accent;
            }
            Color iconColor = isActive ? Theme.Accent : textColor;

            int iconWidth = DrawingHelper.Scale(this, 44);
            Rectangle iconArea;
            if (IsCollapsed)
            {
                iconArea = new Rectangle(0, 0, Width, Height);
            }
            else
            {
                iconArea = new Rectangle(margin + DrawingHelper.Scale(this, 4), 0, iconWidth, Height);
            }
            DrawingHelper.DrawIcon(g, iconGlyph, Theme.Icon, iconColor, iconArea);

            if (!IsCollapsed)
            {
                Rectangle textArea = new Rectangle(iconArea.Right, 0, Width - iconArea.Right - margin, Height);
                Font font = isActive ? Theme.BodyBold : Font;
                DrawingHelper.DrawText(g, Text, font, textColor, textArea,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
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
