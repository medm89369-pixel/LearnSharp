using System;
using System.Windows.Forms;

namespace LearnSharp.Services
{
    /// <summary>
    /// Watches the keyboard and the mouse of the WHOLE application to detect inactivity
    /// (used for the automatic logout after 15 minutes).
    ///
    /// HOW: it implements IMessageFilter. After Application.AddMessageFilter(monitor),
    /// Windows gives us every message (key press, mouse move...) BEFORE any form sees it.
    /// We only remember the time and return false, so the message continues normally.
    /// </summary>
    public class IdleMonitor : IMessageFilter
    {
        // Windows message numbers for keyboard and mouse input
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MOUSEWHEEL = 0x020A;

        /// <summary>When the user last touched the keyboard or mouse.</summary>
        public DateTime LastActivity { get; private set; }

        /// <summary>Starts counting from now.</summary>
        public IdleMonitor()
        {
            LastActivity = DateTime.Now;
        }

        /// <summary>How long the user has done nothing.</summary>
        public TimeSpan IdleTime
        {
            get { return DateTime.Now - LastActivity; }
        }

        /// <summary>Called by WinForms for every message. Returning false = do not block it.</summary>
        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_KEYDOWN || m.Msg == WM_MOUSEMOVE || m.Msg == WM_LBUTTONDOWN ||
                m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MOUSEWHEEL)
            {
                LastActivity = DateTime.Now;
            }
            return false;
        }
    }
}
