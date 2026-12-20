using System.Text.RegularExpressions;

namespace LearnSharp.Services
{
    /// <summary>
    /// Small reusable checks for user input. They are static because they
    /// do not need any object state: Validator.IsEmpty(text).
    /// </summary>
    public static class Validator
    {
        /// <summary>True when the text is null, empty or only spaces.</summary>
        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        /// <summary>True when the trimmed text has at least the given number of characters.</summary>
        public static bool MinLength(string text, int length)
        {
            return text != null && text.Trim().Length >= length;
        }

        /// <summary>True when the trimmed text has at most the given number of characters.</summary>
        public static bool MaxLength(string text, int length)
        {
            return text == null || text.Trim().Length <= length;
        }

        /// <summary>
        /// A username may only contain letters, digits or underscore and must be 3-20 characters long.
        /// The regular expression: ^ start, [A-Za-z0-9_] allowed characters, {3,20} length, $ end.
        /// </summary>
        public static bool IsValidUsername(string username)
        {
            if (username == null)
            {
                return false;
            }
            return Regex.IsMatch(username, "^[A-Za-z0-9_]{3,20}$");
        }

        /// <summary>
        /// Password strength for the meter on the register screen:
        /// 0 = empty, 1 = weak, 2 = medium, 3 = strong.
        /// One point each for: length 8+, upper AND lower case, a digit, a symbol; then mapped to 1-3.
        /// </summary>
        public static int GetPasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return 0;
            }
            int points = 0;
            if (password.Length >= 8)
            {
                points++;
            }
            if (Regex.IsMatch(password, "[a-z]") && Regex.IsMatch(password, "[A-Z]"))
            {
                points++;
            }
            if (Regex.IsMatch(password, "[0-9]"))
            {
                points++;
            }
            if (Regex.IsMatch(password, "[^A-Za-z0-9]"))
            {
                points++;
            }
            if (password.Length < 6 || points <= 1)
            {
                return 1;
            }
            if (points <= 3)
            {
                return 2;
            }
            return 3;
        }

        /// <summary>A password must have at least 6 characters.</summary>
        public static bool IsValidPassword(string password)
        {
            return password != null && password.Length >= 6;
        }

        /// <summary>The admin password rule in words, shown under the password boxes and in errors.</summary>
        public const string AdminPasswordRule =
            "at least 8 characters, with a letter and a digit, and not a well-known password like admin123.";

        /// <summary>
        /// Passwords that follow "8 characters, a letter and a digit" but are on every attacker's
        /// list of the first passwords to try. Compared without upper/lower case.
        /// </summary>
        private static readonly string[] CommonPasswords =
        {
            "admin123", "admin1234", "administrator1", "password1", "password123", "passw0rd",
            "qwerty123", "welcome1", "welcome123", "letmein1", "abc12345", "abcd1234",
            "iloveyou1", "learnsharp1", "teacher1", "student1"
        };

        /// <summary>True when the password is on the list of well-known passwords.</summary>
        public static bool IsCommonPassword(string password)
        {
            if (password == null)
            {
                return false;
            }
            foreach (string common in CommonPasswords)
            {
                if (string.Equals(password, common, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// The stricter policy for ADMIN accounts: at least 8 characters, with at least one letter
        /// and at least one digit, and not a well-known password. An admin can change every lesson
        /// and every user, so a guessable admin password would put the whole system at risk.
        /// </summary>
        public static bool IsStrongAdminPassword(string password)
        {
            if (password == null || password.Length < 8)
            {
                return false;
            }
            if (IsCommonPassword(password))
            {
                return false;   // "admin123" has a letter and a digit, but it is the first guess of every attacker
            }
            return Regex.IsMatch(password, "[A-Za-z]") && Regex.IsMatch(password, "[0-9]");
        }
    }
}
