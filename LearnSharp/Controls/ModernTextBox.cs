using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// A text box with round corners, a placeholder, an icon on the left, an accent border
    /// when it has the focus, an error state (red border + message under it) and, for passwords,
    /// an eye button that shows / hides the text.
    ///
    /// It INHERITS UserControl and CONTAINS a normal borderless TextBox (COMPOSITION):
    /// the inner TextBox does the typing, we draw the nice frame around it.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("TextChanged")]
    [DefaultProperty("Text")]
    public class ModernTextBox : UserControl, IThemeable
    {
        private readonly TextBox innerTextBox = new TextBox();
        private string iconGlyph = "";
        private string errorText = "";
        private string hintText = "";
        private bool isPassword;
        private bool passwordVisible;
        private bool showErrorArea;
        private bool isFocused;
        private bool isHovered;
        private bool eyeHovered;

        /// <summary>Height reserved under the box for the error message.</summary>
        private const int ErrorAreaHeight = 20;

        /// <summary>Height of the box itself when it is a single line.</summary>
        private const int BoxHeight = 40;

        /// <summary>Creates the box and wires the events of the inner TextBox.</summary>
        public ModernTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.Font = new Font(Theme.FontFamilyName, 10F);
            this.Size = new Size(260, BoxHeight);
            this.Padding = new Padding(0);

            innerTextBox.BorderStyle = BorderStyle.None;
            innerTextBox.Font = this.Font;
            innerTextBox.TextChanged += new EventHandler(this.InnerTextBox_TextChanged);
            innerTextBox.Enter += new EventHandler(this.InnerTextBox_Enter);
            innerTextBox.Leave += new EventHandler(this.InnerTextBox_Leave);
            innerTextBox.KeyDown += new KeyEventHandler(this.InnerTextBox_KeyDown);
            innerTextBox.KeyUp += new KeyEventHandler(this.InnerTextBox_KeyUp);
            innerTextBox.KeyPress += new KeyPressEventHandler(this.InnerTextBox_KeyPress);
            innerTextBox.MouseEnter += new EventHandler(this.InnerTextBox_MouseEnter);
            innerTextBox.MouseLeave += new EventHandler(this.InnerTextBox_MouseLeave);
            this.Controls.Add(innerTextBox);
            this.Cursor = Cursors.IBeam;
            ApplyTheme();
        }

        // ---------------- Properties (visible in the Designer's Properties window) ----------------

        /// <summary>The typed text. UserControl hides Text by default, so we show it again.</summary>
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("Appearance")]
        public override string Text
        {
            get { return innerTextBox.Text; }
            set { innerTextBox.Text = value; }
        }

        /// <summary>Grey text shown while the box is empty, for example "Enter your username".</summary>
        [Category("Appearance")]
        [DefaultValue("")]
        public string PlaceholderText
        {
            get { return innerTextBox.PlaceholderText; }
            set { innerTextBox.PlaceholderText = value ?? ""; }
        }

        /// <summary>Icon character drawn on the left side (empty = no icon).</summary>
        [Category("Appearance")]
        [DefaultValue("")]
        public string IconGlyph
        {
            get { return iconGlyph; }
            set
            {
                iconGlyph = value ?? "";
                PerformLayout();
                Invalidate();
            }
        }

        /// <summary>When true the text is hidden with dots and an eye button appears.</summary>
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool IsPassword
        {
            get { return isPassword; }
            set
            {
                isPassword = value;
                passwordVisible = false;
                innerTextBox.UseSystemPasswordChar = value;
                PerformLayout();
                Invalidate();
            }
        }

        /// <summary>When true, space for the error message is kept under the box.</summary>
        [Category("Appearance")]
        [DefaultValue(false)]
        public bool ShowErrorArea
        {
            get { return showErrorArea; }
            set
            {
                showErrorArea = value;
                PerformLayout();
                Invalidate();
            }
        }

        /// <summary>Error message. Not empty = red border and the message is shown under the box.</summary>
        [Category("Appearance")]
        [DefaultValue("")]
        public string ErrorText
        {
            get { return errorText; }
            set
            {
                errorText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>
        /// A neutral hint shown in the error area when there is no error
        /// (for example "Caps Lock is on"). Drawn in the warning color.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string HintText
        {
            get { return hintText; }
            set
            {
                hintText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>True when ErrorText is not empty.</summary>
        [Browsable(false)]
        public bool HasError
        {
            get { return errorText.Length > 0; }
        }

        /// <summary>Allows several lines of text (for lesson content in admin pages).</summary>
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool Multiline
        {
            get { return innerTextBox.Multiline; }
            set
            {
                innerTextBox.Multiline = value;
                innerTextBox.AcceptsReturn = value;
                innerTextBox.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
                PerformLayout();
            }
        }

        /// <summary>When true the user can read but not change the text.</summary>
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get { return innerTextBox.ReadOnly; }
            set { innerTextBox.ReadOnly = value; }
        }

        /// <summary>Maximum number of characters.</summary>
        [Category("Behavior")]
        [DefaultValue(32767)]
        public int MaxLength
        {
            get { return innerTextBox.MaxLength; }
            set { innerTextBox.MaxLength = value; }
        }

        /// <summary>Use the monospace code font (for code examples).</summary>
        [Category("Appearance")]
        [DefaultValue(false)]
        public bool UseCodeFont
        {
            get { return innerTextBox.Font == Theme.Code; }
            set { innerTextBox.Font = value ? Theme.Code : this.Font; }
        }

        /// <summary>The inner TextBox, for the rare cases a form needs it (for example SelectAll).</summary>
        [Browsable(false)]
        public TextBox InnerTextBox
        {
            get { return innerTextBox; }
        }

        // ---------------- Public methods ----------------

        /// <summary>Removes the error message.</summary>
        public void ClearError()
        {
            ErrorText = "";
        }

        /// <summary>Empties the text.</summary>
        public void Clear()
        {
            innerTextBox.Clear();
        }

        /// <summary>Selects all text (useful after a wrong password).</summary>
        public void SelectAll()
        {
            innerTextBox.SelectAll();
        }

        /// <summary>Applies the theme colors to the inner TextBox and repaints the frame.</summary>
        public void ApplyTheme()
        {
            this.BackColor = DrawingHelper.GetParentBackColor(this);
            innerTextBox.BackColor = Theme.InputBackground;
            innerTextBox.ForeColor = Theme.TextPrimary;
            Invalidate();
        }

        // ---------------- Layout ----------------

        /// <summary>The rectangle of the visible box (without the error area).</summary>
        private Rectangle GetBoxRectangle()
        {
            int errorSpace = showErrorArea ? DrawingHelper.Scale(this, ErrorAreaHeight) : 0;
            return new Rectangle(0, 0, Width - 1, Math.Max(10, Height - errorSpace - 1));
        }

        /// <summary>The square where the eye icon is drawn.</summary>
        private Rectangle GetEyeRectangle()
        {
            Rectangle box = GetBoxRectangle();
            int size = DrawingHelper.Scale(this, 36);
            return new Rectangle(box.Right - size, box.Top, size, Math.Min(box.Height, DrawingHelper.Scale(this, BoxHeight)));
        }

        /// <summary>Places the inner TextBox inside the frame, leaving room for the icons.</summary>
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Rectangle box = GetBoxRectangle();
            int left = DrawingHelper.Scale(this, string.IsNullOrEmpty(iconGlyph) ? 12 : 38);
            int right = DrawingHelper.Scale(this, isPassword ? 38 : 12);
            int textHeight = innerTextBox.PreferredHeight;

            if (innerTextBox.Multiline)
            {
                int pad = DrawingHelper.Scale(this, 9);
                innerTextBox.SetBounds(left, pad, Math.Max(10, box.Width - left - right), Math.Max(10, box.Height - pad * 2));
            }
            else
            {
                int top = box.Top + (Math.Min(box.Height, DrawingHelper.Scale(this, BoxHeight)) - textHeight) / 2;
                innerTextBox.SetBounds(left, top, Math.Max(10, box.Width - left - right), textHeight);
            }
        }

        /// <summary>Clicking anywhere in the frame puts the cursor in the text.</summary>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (isPassword && GetEyeRectangle().Contains(e.Location))
            {
                TogglePasswordVisible();
                return;
            }
            innerTextBox.Focus();
        }

        /// <summary>Hand cursor over the eye button, text cursor elsewhere.</summary>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool overEye = isPassword && GetEyeRectangle().Contains(e.Location);
            Cursor = overEye ? Cursors.Hand : Cursors.IBeam;
            if (overEye != eyeHovered)
            {
                eyeHovered = overEye;
                Invalidate();
            }
        }

        /// <summary>Hover highlight of the border.</summary>
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        /// <summary>Remove the hover highlight.</summary>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            eyeHovered = false;
            Invalidate();
        }

        /// <summary>When the UserControl gets the focus (Tab key), pass it to the inner TextBox.</summary>
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            innerTextBox.Focus();
        }

        /// <summary>The parent's color may change (theme), so we repaint the corners.</summary>
        protected override void OnParentBackColorChanged(EventArgs e)
        {
            base.OnParentBackColorChanged(e);
            ApplyTheme();
        }

        /// <summary>Shows or hides the password characters.</summary>
        private void TogglePasswordVisible()
        {
            passwordVisible = !passwordVisible;
            innerTextBox.UseSystemPasswordChar = !passwordVisible;
            innerTextBox.Focus();
            innerTextBox.SelectionStart = innerTextBox.TextLength;
            Invalidate();
        }

        // ---------------- Events of the inner TextBox ----------------

        private void InnerTextBox_TextChanged(object sender, EventArgs e)
        {
            // Typing removes an old error message automatically
            if (errorText.Length > 0)
            {
                ErrorText = "";
            }
            OnTextChanged(e);   // raise OUR TextChanged event for the form
        }

        private void InnerTextBox_Enter(object sender, EventArgs e)
        {
            isFocused = true;
            Invalidate();
        }

        private void InnerTextBox_Leave(object sender, EventArgs e)
        {
            isFocused = false;
            Invalidate();
        }

        private void InnerTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            OnKeyDown(e);
        }

        private void InnerTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            OnKeyUp(e);
        }

        private void InnerTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            OnKeyPress(e);
        }

        private void InnerTextBox_MouseEnter(object sender, EventArgs e)
        {
            isHovered = true;
            Invalidate();
        }

        private void InnerTextBox_MouseLeave(object sender, EventArgs e)
        {
            isHovered = false;
            Invalidate();
        }

        // ---------------- Painting ----------------

        /// <summary>Draws the rounded frame, the icon, the eye button and the error message.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            Rectangle box = GetBoxRectangle();
            float radius = DrawingHelper.ScaleF(this, Theme.Radius);
            RectangleF frame = new RectangleF(box.X + 0.5f, box.Y + 0.5f, box.Width - 1, box.Height - 1);

            // Border color tells the state: error (red) > focused (accent) > hover > normal
            Color border = Theme.Border;
            float borderWidth = 1f;
            if (HasError)
            {
                border = Theme.Danger;
                borderWidth = 1.5f;
            }
            else if (isFocused)
            {
                border = Theme.Accent;
                borderWidth = 1.8f;
            }
            else if (isHovered)
            {
                border = Theme.Blend(Theme.Border, Theme.Accent, 0.45f);
            }

            Color fill = Enabled ? Theme.InputBackground : Theme.SurfaceAlt;
            DrawingHelper.FillRounded(g, fill, frame, radius);
            if (isFocused && !HasError)
            {
                // A soft glow around the focused box
                RectangleF glow = frame;
                glow.Inflate(-0.5f, -0.5f);
                DrawingHelper.DrawRounded(g, Theme.WithAlpha(Theme.Accent, 50), 4f, glow, radius);
            }
            DrawingHelper.DrawRounded(g, border, borderWidth, frame, radius);

            int lineHeight = Math.Min(box.Height, DrawingHelper.Scale(this, BoxHeight));
            if (!string.IsNullOrEmpty(iconGlyph))
            {
                Color iconColor = isFocused ? Theme.Accent : Theme.TextMuted;
                DrawingHelper.DrawIcon(g, iconGlyph, Theme.IconSmall, iconColor,
                    new Rectangle(box.X + DrawingHelper.Scale(this, 6), box.Y, DrawingHelper.Scale(this, 30), lineHeight));
            }

            if (isPassword)
            {
                string eye = passwordVisible ? Theme.IconEyeOff : Theme.IconEye;
                Color eyeColor = eyeHovered ? Theme.Accent : Theme.TextMuted;
                DrawingHelper.DrawIcon(g, eye, Theme.IconSmall, eyeColor, GetEyeRectangle());
            }

            if (showErrorArea)
            {
                Rectangle messageArea = new Rectangle(DrawingHelper.Scale(this, 4), box.Bottom + 2,
                    Width - DrawingHelper.Scale(this, 4), Height - box.Bottom - 2);
                if (HasError)
                {
                    DrawingHelper.DrawText(g, errorText, Theme.Caption, Theme.Danger, messageArea,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
                else if (hintText.Length > 0)
                {
                    DrawingHelper.DrawText(g, hintText, Theme.Caption, Theme.Warning, messageArea,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }

        /// <summary>The inner TextBox uses the same font as the control.</summary>
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (innerTextBox.Font != Theme.Code)
            {
                innerTextBox.Font = this.Font;
            }
            PerformLayout();
        }

        /// <summary>Disabled look for the inner TextBox too.</summary>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            innerTextBox.BackColor = Enabled ? Theme.InputBackground : Theme.SurfaceAlt;
            Invalidate();
        }
    }
}
