using System;
using LearnSharp.Services;

namespace LearnSharp.Models
{
    /// <summary>
    /// A person who can log in to the application (an Admin or a Student).
    /// </summary>
    public class User : BaseEntity
    {
        /// <summary>Role name used for administrators.</summary>
        public const string RoleAdmin = "Admin";

        /// <summary>Role name used for students.</summary>
        public const string RoleStudent = "Student";

        // ENCAPSULATION: the field is private, only the property below can change it,
        // and the property refuses any value that is not a known role.
        private string role = RoleStudent;

        /// <summary>Unique login name.</summary>
        public string Username { get; set; }

        /// <summary>SHA-256 hash of (salt + password). We never store the real password.</summary>
        public string PasswordHash { get; set; }

        /// <summary>Random value mixed into the password before hashing.</summary>
        public string Salt { get; set; }

        /// <summary>The person's full name, shown on screens.</summary>
        public string FullName { get; set; }

        /// <summary>"Admin" or "Student". Any other value throws an exception.</summary>
        public string Role
        {
            get { return role; }
            set
            {
                if (value != RoleAdmin && value != RoleStudent)
                {
                    throw new ArgumentException("Role must be Admin or Student.");
                }
                role = value;
            }
        }

        /// <summary>Deactivated users cannot log in.</summary>
        public bool IsActive { get; set; }

        /// <summary>When the account was created.</summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>Experience points earned by learning (slides, quizzes).</summary>
        public int Xp { get; set; }

        /// <summary>How many days in a row the user has been learning.</summary>
        public int StreakDays { get; set; }

        /// <summary>The last day the user was active (null = never). Used for the streak.</summary>
        public DateTime? LastActiveDate { get; set; }

        /// <summary>Wrong passwords in a row. After 5 the account is locked for 5 minutes.</summary>
        public int FailedAttempts { get; set; }

        /// <summary>The account is locked until this time (null = not locked).</summary>
        public DateTime? LockedUntil { get; set; }

        /// <summary>True while the account is locked because of too many wrong passwords.</summary>
        public bool IsLocked
        {
            get { return LockedUntil.HasValue && LockedUntil.Value > DateTime.Now; }
        }

        /// <summary>True when this user is an administrator.</summary>
        public bool IsAdmin
        {
            get { return role == RoleAdmin; }
        }

        /// <summary>Creates an active student account with the current date.</summary>
        public User()
        {
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        /// <summary>Checks the name fields of the user (POLYMORPHISM: overrides BaseEntity).</summary>
        public override string Validate()
        {
            if (Validator.IsEmpty(FullName))
            {
                return "Full name is required.";
            }
            if (!Validator.MinLength(FullName, 3))
            {
                return "Full name must have at least 3 characters.";
            }
            if (!Validator.IsValidUsername(Username))
            {
                return "Username must be 3-20 characters: letters, digits or underscore only.";
            }
            return "";
        }

        /// <summary>Text shown when the object is displayed in a list or ComboBox.</summary>
        public override string ToString()
        {
            return FullName + " (" + Username + ")";
        }
    }
}
