using System.Windows.Forms;

namespace LearnSharp.Services
{
    /// <summary>
    /// The ONE role check used by every admin window (AdminPageForm and AddUserDialog).
    /// SECURITY (defense in depth): the student shell has no admin buttons at all, but if somebody
    /// still found a way to open an admin window, the window asks this class first and closes itself.
    /// Keeping the check in one place means it is written once, and the security tests can call it.
    /// </summary>
    public static class AccessGuard
    {
        /// <summary>
        /// True (normal app): show an "Access denied" MessageBox when the check fails.
        /// The security test program sets it to false, because nobody is there to click OK.
        /// </summary>
        public static bool ShowMessages = true;

        /// <summary>
        /// Returns true when the logged-in user is an admin. Otherwise it writes "AccessDenied"
        /// (with the window name) into the activity log, shows a message and returns false.
        /// </summary>
        public static bool RequireAdmin(string windowName)
        {
            if (Session.IsAdmin)
            {
                return true;
            }
            ActivityLogger.Log(ActivityLogger.AccessDenied, windowName);
            if (ShowMessages)
            {
                MessageBox.Show("This window is only for administrators.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            return false;
        }
    }
}
