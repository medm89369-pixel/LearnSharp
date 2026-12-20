using System;
using LearnSharp.Services;

namespace LearnSharp.Models
{
    /// <summary>
    /// One row of the security / audit log: who did what and when.
    /// We log logins, failed logins and every admin create / update / delete,
    /// so an administrator can always find out what happened.
    /// </summary>
    public class ActivityLogEntry : BaseEntity
    {
        /// <summary>The user who did it. 0 = unknown (for example a failed login with a wrong username).</summary>
        public int UserId { get; set; }

        /// <summary>Username (filled by a JOIN, only for display).</summary>
        public string Username { get; set; }

        /// <summary>Short action name, for example "Login", "LoginFailed", "LessonUpdated".</summary>
        public string Action { get; set; }

        /// <summary>More information, for example the title of the lesson.</summary>
        public string Details { get; set; }

        /// <summary>When it happened.</summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>Creates an entry dated now.</summary>
        public ActivityLogEntry()
        {
            Username = "";
            Action = "";
            Details = "";
            CreatedAt = DateTime.Now;
        }

        /// <summary>Checks the entry (POLYMORPHISM: overrides BaseEntity).</summary>
        public override string Validate()
        {
            if (Validator.IsEmpty(Action))
            {
                return "The action is required.";
            }
            return "";
        }

        /// <summary>Short text such as "admin: LessonUpdated".</summary>
        public override string ToString()
        {
            return Username + ": " + Action;
        }
    }
}
