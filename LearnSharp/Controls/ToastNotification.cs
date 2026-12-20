using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>The kind of toast message (decides its color and icon).</summary>
    public enum ToastType
    {
        /// <summary>Green check: something was saved.</summary>
        Success,
        /// <summary>Red: something went wrong.</summary>
        Error,
        /// <summary>Blue: neutral information.</summary>
        Info,
        /// <summary>Amber: a badge or a warning.</summary>
        Warning
    }

    /// <summary>
    /// A small message that slides in at the bottom-right of the screen and fades out after 3 seconds.
    /// We use it instead of MessageBox for SUCCESS messages, because it does not stop the user.
    /// (Confirmations like "Delete?" still use MessageBox, because there we WANT to stop the user.)
    ///
    /// INHERITANCE: a toast IS a Form, just without border, without taskbar button and always on top.
    /// Use it with one line: ToastNotification.Show("Lesson saved", ToastType.Success);
    /// </summary>
    public class ToastNotification : Form
    {
        // All toasts that are visible now, so a new one is placed above the older ones.
        private static readonly List<ToastNotification> openToasts = new List<ToastNotification>();

        private readonly string title;
        private readonly string message;
        private readonly ToastType type;
        private readonly Animation slideAnimation = new Animation();
        private readonly Timer stayTimer = new Timer();
        private bool closing;
        private int targetX;

        /// <summary>Shows a toast with a title chosen from the type.</summary>
        public static void Show(string message, ToastType type)
        {
            string title;
            switch (type)
            {
                case ToastType.Success: title = "Success"; break;
                case ToastType.Error: title = "Something went wrong"; break;
                case ToastType.Warning: title = "Heads up"; break;
                default: title = "Info"; break;
            }
            Show(title, message, type);
        }

        /// <summary>Shows a toast with its own title.</summary>
        public static void Show(string title, string message, ToastType type)
        {
            ToastNotification toast = new ToastNotification(title, message, type);
            toast.ShowToast();
        }

        /// <summary>Creates the toast window (private: always use the static Show methods).</summary>
        private ToastNotification(string title, string message, ToastType type)
        {
            this.title = title;
            this.message = message;
            this.type = type;

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.DoubleBuffered = true;
            this.Size = new Size(DrawingHelper.Scale(this, 360), DrawingHelper.Scale(this, 78));
            this.BackColor = Theme.Surface;
            this.Opacity = 0;
            this.Cursor = Cursors.Hand;

            slideAnimation.Tick += new EventHandler(this.SlideAnimation_Tick);
            slideAnimation.Finished += new EventHandler(this.SlideAnimation_Finished);
            stayTimer.Interval = 3000;   // the toast stays 3 seconds
            stayTimer.Tick += new EventHandler(this.StayTimer_Tick);
        }

        /// <summary>The toast must not steal the keyboard focus from the user's window.</summary>
        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        /// <summary>Asks Windows for a drop shadow (CS_DROPSHADOW) and a tool window (no Alt+Tab entry).</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x20000;
                const int WS_EX_TOOLWINDOW = 0x80;
                CreateParams parameters = base.CreateParams;
                parameters.ClassStyle |= CS_DROPSHADOW;
                parameters.ExStyle |= WS_EX_TOOLWINDOW;
                return parameters;
            }
        }

        /// <summary>Places the toast bottom-right (above older toasts) and starts the slide-in.</summary>
        private void ShowToast()
        {
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            Form active = Form.ActiveForm;
            if (active != null)
            {
                screen = Screen.FromControl(active).WorkingArea;
            }

            int gap = DrawingHelper.Scale(this, 12);
            int y = screen.Bottom - Height - gap;
            foreach (ToastNotification other in openToasts)
            {
                y = Math.Min(y, other.Top - Height - gap);
            }
            targetX = screen.Right - Width - gap;
            Location = new Point(targetX + DrawingHelper.Scale(this, 60), y);

            openToasts.Add(this);
            WindowEffects.RoundCorners(this);
            Show();
            // Slide in: Value goes 0 -> 1 in 250 ms; it moves the window and raises the opacity
            slideAnimation.AnimateTo(1f, 250);
        }

        /// <summary>One animation step: move and fade.</summary>
        private void SlideAnimation_Tick(object sender, EventArgs e)
        {
            float progress = slideAnimation.Value;
            Opacity = Math.Max(0, Math.Min(1, progress));
            if (!closing)
            {
                Left = targetX + (int)((1 - progress) * DrawingHelper.Scale(this, 60));
            }
        }

        /// <summary>After sliding in: wait 3 s. After fading out: close.</summary>
        private void SlideAnimation_Finished(object sender, EventArgs e)
        {
            if (closing)
            {
                Close();
            }
            else
            {
                stayTimer.Start();
            }
        }

        private void StayTimer_Tick(object sender, EventArgs e)
        {
            stayTimer.Stop();
            StartFadeOut();
        }

        /// <summary>Fade out in 300 ms (Value 1 -> 0), then close.</summary>
        private void StartFadeOut()
        {
            if (closing)
            {
                return;
            }
            closing = true;
            slideAnimation.AnimateTo(0f, 300);
        }

        /// <summary>Clicking the toast closes it early.</summary>
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            stayTimer.Stop();
            StartFadeOut();
        }

        /// <summary>Removes the toast from the list when it is closed.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            openToasts.Remove(this);
            base.OnFormClosed(e);
        }

        /// <summary>The color of this toast type.</summary>
        private Color GetTypeColor()
        {
            switch (type)
            {
                case ToastType.Success: return Theme.Success;
                case ToastType.Error: return Theme.Danger;
                case ToastType.Warning: return Theme.Warning;
                default: return Theme.Info;
            }
        }

        /// <summary>The icon of this toast type.</summary>
        private string GetTypeIcon()
        {
            switch (type)
            {
                case ToastType.Success: return Theme.IconCheck;
                case ToastType.Error: return Theme.IconClose;
                case ToastType.Warning: return Theme.IconStar;
                default: return Theme.IconInfo;
            }
        }

        /// <summary>Draws the colored stripe, the icon circle, the title and the message.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            DrawingHelper.SetHighQuality(g);
            g.Clear(Theme.Surface);

            Color color = GetTypeColor();
            using (SolidBrush stripe = new SolidBrush(color))
            {
                g.FillRectangle(stripe, 0, 0, DrawingHelper.Scale(this, 5), Height);
            }
            using (Pen border = new Pen(Theme.Border))
            {
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            }

            int circle = DrawingHelper.Scale(this, 36);
            Rectangle iconArea = new Rectangle(DrawingHelper.Scale(this, 20), (Height - circle) / 2, circle, circle);
            using (SolidBrush soft = new SolidBrush(Theme.WithAlpha(color, 40)))
            {
                g.FillEllipse(soft, iconArea);
            }
            DrawingHelper.DrawIcon(g, GetTypeIcon(), Theme.Icon, color, iconArea);

            int textLeft = iconArea.Right + DrawingHelper.Scale(this, 14);
            int textWidth = Width - textLeft - DrawingHelper.Scale(this, 12);
            DrawingHelper.DrawText(g, title, Theme.BodyBold, Theme.TextPrimary,
                new Rectangle(textLeft, DrawingHelper.Scale(this, 14), textWidth, DrawingHelper.Scale(this, 22)),
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            DrawingHelper.DrawText(g, message, Theme.Caption, Theme.TextSecondary,
                new Rectangle(textLeft, DrawingHelper.Scale(this, 36), textWidth, Height - DrawingHelper.Scale(this, 40)),
                TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                slideAnimation.Dispose();
                stayTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
