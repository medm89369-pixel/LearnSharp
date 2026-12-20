using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LearnSharp.Controls
{
    /// <summary>
    /// Helpers for borderless windows (login and toasts):
    /// - RoundCorners asks Windows 11 to draw the window with round corners and its shadow.
    ///   (On Windows 10 the call simply does nothing, the window stays square.)
    /// - MakeDraggable lets the user move a borderless window by dragging any panel.
    /// </summary>
    public static class WindowEffects
    {
        // DwmSetWindowAttribute is a Windows function (in dwmapi.dll). DllImport lets C# call it.
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;

        /// <summary>Asks Windows 11 for round corners. Errors are ignored (older Windows).</summary>
        public static void RoundCorners(Form form)
        {
            try
            {
                int preference = DWMWCP_ROUND;
                DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
            }
            catch (DllNotFoundException)
            {
                // Very old Windows without DWM: keep square corners
            }
            catch (EntryPointNotFoundException)
            {
            }
        }

        /// <summary>
        /// Makes a borderless form movable: while the left mouse button is held down on the
        /// given control, every mouse move moves the form by the same distance.
        /// </summary>
        public static void MakeDraggable(Control dragHandle)
        {
            WindowDragger dragger = new WindowDragger();
            dragHandle.MouseDown += new MouseEventHandler(dragger.OnMouseDown);
            dragHandle.MouseMove += new MouseEventHandler(dragger.OnMouseMove);
            dragHandle.MouseUp += new MouseEventHandler(dragger.OnMouseUp);
        }

        /// <summary>Remembers where the drag started (one small object per drag handle).</summary>
        private class WindowDragger
        {
            private bool dragging;
            private Point startMouse;
            private Point startForm;

            public void OnMouseDown(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left)
                {
                    return;
                }
                Form form = ((Control)sender).FindForm();
                dragging = true;
                startMouse = Cursor.Position;
                startForm = form.Location;
            }

            public void OnMouseMove(object sender, MouseEventArgs e)
            {
                if (!dragging)
                {
                    return;
                }
                Form form = ((Control)sender).FindForm();
                Point now = Cursor.Position;
                form.Location = new Point(startForm.X + now.X - startMouse.X, startForm.Y + now.Y - startMouse.Y);
            }

            public void OnMouseUp(object sender, MouseEventArgs e)
            {
                dragging = false;
            }
        }
    }
}
