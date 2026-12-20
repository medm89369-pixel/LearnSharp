using LearnSharp.Models;

namespace LearnSharp.Services
{
    /// <summary>
    /// Remembers who is logged in. It is static, so every form can read
    /// Session.CurrentUser without passing it around.
    /// ENCAPSULATION: CurrentUser has a PRIVATE setter, so other classes can read it
    /// but only change it through Start() and End().
    /// </summary>
    public static class Session
    {
        /// <summary>The logged-in user, or null when nobody is logged in.</summary>
        public static User CurrentUser { get; private set; }

        /// <summary>True when somebody is logged in.</summary>
        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        /// <summary>True when the logged-in user is an administrator.</summary>
        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.IsAdmin; }
        }

        /// <summary>Starts a session after a successful login.</summary>
        public static void Start(User user)
        {
            CurrentUser = user;
        }

        /// <summary>Ends the session (logout).</summary>
        public static void End()
        {
            CurrentUser = null;
        }
    }
}
