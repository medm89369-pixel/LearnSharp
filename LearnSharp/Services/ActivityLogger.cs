using System;
using LearnSharp.Data;
using LearnSharp.Models;

namespace LearnSharp.Services
{
    /// <summary>
    /// Writes rows into the ActivityLog table with one short call, for example:
    /// ActivityLogger.Log(ActivityLogger.LessonUpdated, "Loops");
    /// The current user is taken from Session automatically.
    /// </summary>
    public static class ActivityLogger
    {
        // Action names as constants, so every screen writes exactly the same text.
        public const string SetupCompleted = "SetupCompleted";
        public const string Login = "Login";
        public const string LoginFailed = "LoginFailed";
        public const string AccountLocked = "AccountLocked";
        public const string Logout = "Logout";
        public const string AutoLogout = "AutoLogout";
        public const string Registered = "Registered";
        public const string AccessDenied = "AccessDenied";
        public const string LessonCreated = "LessonCreated";
        public const string LessonUpdated = "LessonUpdated";
        public const string LessonDeleted = "LessonDeleted";
        public const string SlideCreated = "SlideCreated";
        public const string SlideUpdated = "SlideUpdated";
        public const string SlideDeleted = "SlideDeleted";
        public const string QuestionCreated = "QuestionCreated";
        public const string QuestionUpdated = "QuestionUpdated";
        public const string QuestionDeleted = "QuestionDeleted";
        public const string CategoryCreated = "CategoryCreated";
        public const string CategoryUpdated = "CategoryUpdated";
        public const string CategoryDeleted = "CategoryDeleted";
        public const string UserCreated = "UserCreated";
        public const string UserUpdated = "UserUpdated";
        public const string UserDeleted = "UserDeleted";
        public const string PasswordReset = "PasswordReset";
        public const string PasswordChanged = "PasswordChanged";
        public const string SlidesCompleted = "SlidesCompleted";
        public const string QuizCompleted = "QuizCompleted";
        public const string BadgeEarned = "BadgeEarned";

        private static readonly ActivityLogRepository logRepository = new ActivityLogRepository();

        /// <summary>Logs an action of the user who is logged in now.</summary>
        public static void Log(string action, string details)
        {
            int userId = Session.IsLoggedIn ? Session.CurrentUser.Id : 0;
            Log(userId, action, details);
        }

        /// <summary>Logs an action of a specific user (0 = unknown user).</summary>
        public static void Log(int userId, string action, string details)
        {
            Log(userId, action, details, DateTime.Now);
        }

        /// <summary>Logs an action with a specific time (METHOD OVERLOADING: the other two Log methods end here).</summary>
        public static void Log(int userId, string action, string details, DateTime when)
        {
            ActivityLogEntry entry = new ActivityLogEntry();
            entry.UserId = userId;
            entry.Action = action;
            entry.Details = details ?? "";
            entry.CreatedAt = when;
            try
            {
                logRepository.Add(entry);
            }
            catch (DatabaseException)
            {
                // A failed log write must never stop the real action (saving a lesson, logging in...).
                // The action itself already succeeded, so we deliberately ignore this error.
            }
        }
    }
}
