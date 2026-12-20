using System;
using System.Security.Cryptography;
using System.Text;
using LearnSharp.Data;
using LearnSharp.Models;

namespace LearnSharp.Services
{
    /// <summary>
    /// Everything about passwords and accounts: login, register, create user, reset password.
    ///
    /// WHY WE NEVER STORE PLAIN PASSWORDS: if somebody steals the database file, they would
    /// see every password, and many people reuse passwords on other sites. So we only store
    /// a HASH: a one-way "fingerprint" of the password. We can check a password by hashing it
    /// again and comparing, but nobody can turn the hash back into the password.
    ///
    /// WHY A SALT: two users with the same password would have the same hash, and attackers
    /// have huge pre-computed tables of hashes for common passwords. A random salt per user
    /// makes every hash unique, so those tables are useless.
    ///
    /// WHY PBKDF2 AND NOT ONE SHA-256 (security audit fix 1): SHA-256 is designed to be FAST.
    /// A graphics card can try billions of SHA-256 guesses per second against a stolen database.
    /// PBKDF2 repeats the hash 100,000 times, so every single guess costs 100,000 times more.
    /// Old SHA-256 hashes still work and are upgraded automatically at the next successful login.
    ///
    /// ENCAPSULATION: the hashing methods are private; other classes can only call
    /// Login / Register / CreateUser / ResetPassword.
    /// </summary>
    public class AuthService
    {
        private readonly UserRepository userRepository = new UserRepository();

        /// <summary>After this many wrong passwords in a row the account is locked...</summary>
        public const int MaxFailedAttempts = 5;

        /// <summary>...for this many minutes. This stops "brute force" guessing of passwords.</summary>
        public const int LockMinutes = 5;

        /// <summary>
        /// The ONE message for "unknown username" AND "wrong password" (security audit fix 2).
        /// If the two cases gave different answers, an attacker could try names one by one,
        /// learn which accounts exist ("username enumeration") and then attack only those.
        /// </summary>
        public const string WrongCredentialsMessage = "Wrong username or password.";

        /// <summary>
        /// How many times PBKDF2 repeats the hash. THE TRADE-OFF:
        /// - a real user pays this once per login: about 10-50 ms, nobody notices it;
        /// - an attacker with a stolen database pays it for EVERY guess, so instead of billions
        ///   of guesses per second they only get a few thousand.
        /// The number is saved inside every hash ("pbkdf2$100000$..."), so it can be raised in a
        /// later version and the old hashes still work.
        /// </summary>
        public const int Pbkdf2Iterations = 100000;

        /// <summary>Start of every hash made with PBKDF2. A hash without it is the old SHA-256 format.</summary>
        private const string Pbkdf2Prefix = "pbkdf2$";

        /// <summary>Length of the PBKDF2 result: 32 bytes = 256 bits, the same size as SHA-256.</summary>
        private const int HashSizeBytes = 32;

        /// <summary>
        /// A fixed salt that belongs to no account. It is used only to spend the same time on an
        /// unknown username as on a real one (see Login).
        /// </summary>
        private static readonly string DummySalt = Convert.ToBase64String(new byte[16]);

        /// <summary>
        /// Checks the username and password. Returns the User on success, or null and
        /// a friendly message in errorMessage on failure.
        /// SECURITY: every success and failure is written to the activity log, and after
        /// 5 wrong passwords the account is locked for 5 minutes. "Unknown username" and
        /// "wrong password" give the same message AND take about the same time.
        /// </summary>
        public User Login(string username, string password, out string errorMessage)
        {
            errorMessage = "";
            if (Validator.IsEmpty(username) || Validator.IsEmpty(password))
            {
                errorMessage = "Please enter your username and password.";
                return null;
            }

            User user = userRepository.GetByUsername(username.Trim());
            if (user == null)
            {
                // TIMING ATTACK PROTECTION: checking a real password costs one slow PBKDF2 hash.
                // If we answered "unknown user" instantly, an attacker could measure the answer time
                // and still find out which usernames exist. So we do the same slow work and ignore it.
                HashPassword(password, DummySalt);
                ActivityLogger.Log(0, ActivityLogger.LoginFailed, "Unknown username: " + username.Trim());
                errorMessage = WrongCredentialsMessage;
                return null;
            }

            if (user.IsLocked)
            {
                // The user must know they have to wait, so we say the account is locked. But we do
                // NOT check the password during the lock, so this message never tells whether it was right.
                int minutes = (int)Math.Ceiling((user.LockedUntil.Value - DateTime.Now).TotalMinutes);
                errorMessage = "This account is temporarily locked after too many failed sign-ins. " +
                               "Please try again in " + minutes + " minute(s).";
                return null;
            }

            if (!VerifyPassword(password, user.Salt, user.PasswordHash))
            {
                RegisterFailedAttempt(user);
                errorMessage = WrongCredentialsMessage;
                return null;
            }

            // The password is right. Only NOW do we know the plain password, so this is the one
            // moment we can upgrade an old SHA-256 hash to PBKDF2.
            UpgradeHashIfNeeded(user, password);

            if (!user.IsActive)
            {
                ActivityLogger.Log(user.Id, ActivityLogger.LoginFailed, "Deactivated account");
                errorMessage = "This account is deactivated. Please contact the administrator.";
                return null;
            }

            // Success: the counter starts again from 0
            if (user.FailedAttempts > 0 || user.LockedUntil.HasValue)
            {
                userRepository.UpdateLoginState(user.Id, 0, null);
                user.FailedAttempts = 0;
                user.LockedUntil = null;
            }
            ActivityLogger.Log(user.Id, ActivityLogger.Login, user.Role);
            return user;
        }

        /// <summary>
        /// Counts a wrong password; at the 5th one the account is locked for 5 minutes.
        /// The counter lives only in the database and the activity log. The user always sees the
        /// same "Wrong username or password." (no "3 attempts left"), because a counter would
        /// prove that the username exists.
        /// </summary>
        private void RegisterFailedAttempt(User user)
        {
            int failed = user.FailedAttempts + 1;
            if (failed >= MaxFailedAttempts)
            {
                userRepository.UpdateLoginState(user.Id, 0, DateTime.Now.AddMinutes(LockMinutes));
                ActivityLogger.Log(user.Id, ActivityLogger.AccountLocked, MaxFailedAttempts + " wrong passwords");
                return;
            }
            userRepository.UpdateLoginState(user.Id, failed, null);
            ActivityLogger.Log(user.Id, ActivityLogger.LoginFailed, "Wrong password (" + failed + " of " + MaxFailedAttempts + ")");
        }

        /// <summary>
        /// UPGRADE ON LOGIN: if the stored hash is still the old SHA-256 format, the (correct)
        /// password is hashed again with PBKDF2 and a NEW salt and saved. The user notices nothing.
        /// </summary>
        private void UpgradeHashIfNeeded(User user, string password)
        {
            if (IsPbkdf2Hash(user.PasswordHash))
            {
                return;   // already the modern format
            }
            string salt = GenerateSalt();
            string hash = HashPassword(password, salt);
            userRepository.UpdatePassword(user.Id, hash, salt);
            user.Salt = salt;
            user.PasswordHash = hash;
        }

        /// <summary>
        /// Lets a logged-in user change their OWN password. The old password must be correct.
        /// Returns "" on success, otherwise the error message.
        /// </summary>
        public string ChangePassword(User user, string oldPassword, string newPassword, string confirmPassword)
        {
            User fresh = userRepository.GetById(user.Id);
            if (fresh == null || !VerifyPassword(oldPassword ?? "", fresh.Salt, fresh.PasswordHash))
            {
                return "The current password is not correct.";
            }
            if (newPassword != confirmPassword)
            {
                return "The two new passwords do not match.";
            }
            string error = ResetPassword(user.Id, newPassword);
            if (error == "")
            {
                ActivityLogger.Log(user.Id, ActivityLogger.PasswordChanged, "");
            }
            return error;
        }

        /// <summary>
        /// Registers a new STUDENT account. Returns "" on success, otherwise the error message.
        /// </summary>
        public string Register(string fullName, string username, string password, string confirmPassword)
        {
            if (Validator.IsEmpty(fullName) || Validator.IsEmpty(username) ||
                Validator.IsEmpty(password) || Validator.IsEmpty(confirmPassword))
            {
                return "All fields are required.";
            }
            if (!Validator.MinLength(fullName, 3))
            {
                return "Full name must have at least 3 characters.";
            }
            if (!Validator.IsValidUsername(username.Trim()))
            {
                return "Username must be 3-20 characters: letters, digits or underscore only.";
            }
            if (!Validator.IsValidPassword(password))
            {
                return "Password must have at least 6 characters.";
            }
            if (password != confirmPassword)
            {
                return "The two passwords do not match.";
            }
            if (userRepository.UsernameExists(username.Trim()))
            {
                return "This username is already taken. Please choose another one.";
            }

            // New accounts are always students; only an admin can promote them.
            int newId = CreateUser(fullName.Trim(), username.Trim(), password, User.RoleStudent);
            ActivityLogger.Log(newId, ActivityLogger.Registered, username.Trim());
            return "";
        }

        /// <summary>
        /// Checks the data of an account that an ADMIN creates (first-run setup or "Add user").
        /// Admin accounts must follow the strong password policy (Validator.IsStrongAdminPassword),
        /// student accounts the normal one. Returns "" when everything is fine, otherwise the error.
        /// </summary>
        public string ValidateNewAccount(string fullName, string username, string password, string role)
        {
            if (!Validator.MinLength(fullName, 3))
            {
                return "Full name must have at least 3 characters.";
            }
            if (!Validator.IsValidUsername((username ?? "").Trim()))
            {
                return "Username must be 3-20 characters: letters, digits or underscore only.";
            }
            if (role == User.RoleAdmin && !Validator.IsStrongAdminPassword(password))
            {
                return "Admin passwords: " + Validator.AdminPasswordRule;
            }
            if (role != User.RoleAdmin && !Validator.IsValidPassword(password))
            {
                return "Password must have at least 6 characters.";
            }
            if (userRepository.UsernameExists(username.Trim()))
            {
                return "This username is already taken. Please choose another one.";
            }
            return "";
        }

        /// <summary>Creates a user with a freshly salted and hashed password. Returns the new Id.</summary>
        public int CreateUser(string fullName, string username, string password, string role)
        {
            User user = new User();
            user.FullName = fullName;
            user.Username = username;
            user.Role = role;
            user.Salt = GenerateSalt();
            user.PasswordHash = HashPassword(password, user.Salt);
            return userRepository.Add(user);
        }

        /// <summary>
        /// Gives a user a new password (new salt too). Returns "" on success.
        /// Admin accounts must keep following the strong password policy.
        /// </summary>
        public string ResetPassword(int userId, string newPassword)
        {
            User target = userRepository.GetById(userId);
            if (target != null && target.IsAdmin && !Validator.IsStrongAdminPassword(newPassword))
            {
                return "Admin passwords: " + Validator.AdminPasswordRule;
            }
            if (!Validator.IsValidPassword(newPassword))
            {
                return "Password must have at least 6 characters.";
            }
            string salt = GenerateSalt();
            string hash = HashPassword(newPassword, salt);
            userRepository.UpdatePassword(userId, hash, salt);
            return "";
        }

        /// <summary>True when a stored hash uses the modern "pbkdf2$iterations$hash" format.</summary>
        public static bool IsPbkdf2Hash(string storedHash)
        {
            return storedHash != null && storedHash.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal);
        }

        /// <summary>
        /// Creates 16 random bytes with a cryptographically secure generator
        /// (not System.Random, which is predictable) and returns them as Base64 text.
        /// </summary>
        private static string GenerateSalt()
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(saltBytes);
        }

        /// <summary>
        /// Hashes a password with PBKDF2 ("Password-Based Key Derivation Function 2"), which runs
        /// HMAC-SHA256 Pbkdf2Iterations times in a row: slow on purpose.
        /// The result is saved as "pbkdf2$100000$&lt;hex&gt;" = format name, iteration count, hash.
        /// </summary>
        private static string HashPassword(string password, string salt)
        {
            return Pbkdf2Prefix + Pbkdf2Iterations + "$" + ComputePbkdf2(password, salt, Pbkdf2Iterations);
        }

        /// <summary>Runs PBKDF2 with the given salt and number of iterations. Returns hexadecimal text.</summary>
        private static string ComputePbkdf2(string password, string salt, int iterations)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, saltBytes, iterations,
                HashAlgorithmName.SHA256, HashSizeBytes);
            return Convert.ToHexString(hashBytes);
        }

        /// <summary>
        /// The OLD format of version 1.0: one SHA-256 of (salt + password). It is kept ONLY so that
        /// accounts made before the upgrade can still log in; at that login they get a PBKDF2 hash.
        /// </summary>
        private static string ComputeLegacySha256(string password, string salt)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(salt + password);
            byte[] hashBytes = SHA256.HashData(inputBytes);
            return Convert.ToHexString(hashBytes);
        }

        /// <summary>
        /// Hashes the typed password the SAME way as the stored hash and compares the two:
        /// "pbkdf2$&lt;iterations&gt;$&lt;hex&gt;" = PBKDF2 with the stored count, anything else = old SHA-256.
        /// </summary>
        private static bool VerifyPassword(string password, string salt, string storedHash)
        {
            if (storedHash == null || salt == null)
            {
                return false;
            }
            try
            {
                string typedHash;
                string expectedHash;
                if (IsPbkdf2Hash(storedHash))
                {
                    // parts[0] = "pbkdf2", parts[1] = the iteration count, parts[2] = the hash
                    string[] parts = storedHash.Split('$');
                    int iterations;
                    if (parts.Length != 3 || !int.TryParse(parts[1], out iterations) || iterations < 1)
                    {
                        return false;   // a damaged value must never let anybody in
                    }
                    typedHash = ComputePbkdf2(password, salt, iterations);
                    expectedHash = parts[2];
                }
                else
                {
                    typedHash = ComputeLegacySha256(password, salt);
                    expectedHash = storedHash;
                }
                return AreEqualInConstantTime(typedHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;   // a salt that is not valid Base64: treat it like a wrong password
            }
        }

        /// <summary>
        /// Compares two hashes in CONSTANT TIME. string.Equals stops at the first different
        /// character, so it answers a tiny bit faster when the start is already wrong; by measuring
        /// that, an attacker could learn a hash piece by piece. FixedTimeEquals always looks at every byte.
        /// </summary>
        private static bool AreEqualInConstantTime(string first, string second)
        {
            byte[] firstBytes = Encoding.ASCII.GetBytes(first.ToUpperInvariant());
            byte[] secondBytes = Encoding.ASCII.GetBytes(second.ToUpperInvariant());
            return CryptographicOperations.FixedTimeEquals(firstBytes, secondBytes);
        }
    }
}
