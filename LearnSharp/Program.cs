using System;
using System.Threading;
using System.Windows.Forms;
using LearnSharp.Data;
using LearnSharp.Forms;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp
{
    /// <summary>
    /// The entry point of the application.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Main: sets up the global error handlers, prepares the database and the theme,
        /// then shows Login and ROUTES BY ROLE: Admins get the AdminShellForm, Students the
        /// StudentShellForm. After "Log out" (or the automatic logout) the login appears again.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // Global safety net: any error we did not catch ends up here instead of crashing.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            ApplicationConfiguration.Initialize();

            try
            {
                // Creates learnsharp.db (tables + the built-in course) if it does not exist yet,
                // or upgrades an older database file. No user accounts are created here.
                Database.Initialize();
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(ex.Message + "\n\nThe application will now close.", "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // The light / dark choice is saved in settings.ini
            AppSettings.Load();
            Theme.SetDark(AppSettings.DarkMode);

            // FIRST-RUN SETUP: a fresh installation has no admin and NO default password.
            // The person who installs the app creates the administrator account now.
            string usernameToPrefill;
            if (!RunFirstSetupIfNeeded(out usernameToPrefill))
            {
                return;   // the setup window was closed without creating an admin
            }

            bool keepRunning = true;
            while (keepRunning)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    loginForm.PrefilledUsername = usernameToPrefill;
                    usernameToPrefill = "";   // only for the very first login after the setup
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;   // the user closed the login window
                    }
                }

                // ROLE ROUTING: two completely separate windows
                using (ShellForm shell = CreateShellForCurrentUser())
                {
                    Application.Run(shell);
                    // Show the login again only if the user logged out (not on Exit)
                    keepRunning = shell.LoggedOut;
                }
                Session.End();
            }
        }

        /// <summary>
        /// Shows FirstRunSetupForm when there is no admin account yet. Returns false when the
        /// user closed it without creating one (then the app must exit, because nobody could
        /// manage it). createdUsername is the new admin's username ("" when no setup was needed).
        /// </summary>
        private static bool RunFirstSetupIfNeeded(out string createdUsername)
        {
            createdUsername = "";
            try
            {
                if (new UserRepository().CountAdmins() > 0)
                {
                    return true;
                }
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            using (FirstRunSetupForm setupForm = new FirstRunSetupForm())
            {
                if (setupForm.ShowDialog() != DialogResult.OK)
                {
                    return false;
                }
                createdUsername = setupForm.CreatedUsername;
                return true;
            }
        }

        /// <summary>Admins get the admin console, everybody else the student app.</summary>
        private static ShellForm CreateShellForCurrentUser()
        {
            if (Session.IsAdmin)
            {
                return new AdminShellForm();
            }
            Theme.AdminMode = false;
            return new StudentShellForm();
        }

        /// <summary>Errors on the UI thread (for example inside a button click).</summary>
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowFriendlyError(e.Exception);
        }

        /// <summary>Errors on any other thread. After this event .NET may still close the app.</summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowFriendlyError(e.ExceptionObject as Exception);
        }

        /// <summary>Shows a short, friendly message - never the technical stack trace.</summary>
        private static void ShowFriendlyError(Exception exception)
        {
            string message = "Sorry, something went wrong.";
            if (exception is DatabaseException || exception is UnauthorizedAccessException)
            {
                message = exception.Message;
            }
            MessageBox.Show(message + "\n\nPlease try again. If the problem continues, restart the application.",
                "Unexpected error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
