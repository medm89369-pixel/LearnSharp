using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using LearnSharp.Data;
using LearnSharp.Forms;
using LearnSharp.Models;
using LearnSharp.Services;

namespace LearnSharp.SecurityTests
{
    /// <summary>
    /// The 9 groups of security tests from SECURITY_FIXES.md. Every test ATTACKS the real
    /// LearnSharp classes (AuthService, repositories, forms) and records PASS or FAIL in the report.
    /// They run on the temporary database that Program.Main prepared.
    /// </summary>
    public class SecurityTests
    {
        private readonly TestReport report;
        private readonly AuthService authService = new AuthService();
        private readonly UserRepository userRepository = new UserRepository();
        private readonly CategoryRepository categoryRepository = new CategoryRepository();
        private readonly LessonRepository lessonRepository = new LessonRepository();
        private readonly ActivityLogRepository logRepository = new ActivityLogRepository();

        // The administrator that every test run starts with
        private const string AdminUsername = "admin";
        private const string AdminPassword = "Str0ng#Admin2026";

        // All 8 tables of LearnSharp. These names are OUR constants (never user input),
        // so building "SELECT COUNT(*) FROM " + name is safe here.
        private static readonly string[] TableNames =
        {
            "Users", "Categories", "Lessons", "Questions", "QuizAttempts", "LessonSlides", "ActivityLog", "UserBadges"
        };

        // Classic SQL injection payloads that try to log in without a password
        private static readonly string[] LoginPayloads =
        {
            "' OR '1'='1", "admin'--", "' OR 1=1 --", "x' UNION SELECT * FROM Users--",
            "admin' /*", "') OR ('1'='1", "\" OR \"\"=\""
        };

        private int adminId;

        /// <summary>Creates the tests; results go into the given report.</summary>
        public SecurityTests(TestReport report)
        {
            this.report = report;
        }

        /// <summary>Creates the first admin, then runs every test group in order.</summary>
        public void RunAll()
        {
            adminId = authService.CreateUser("Test Administrator", AdminUsername, AdminPassword, User.RoleAdmin);

            TestLoginInjection();
            TestStoredInjection();
            TestSearchInjection();
            TestLockout();
            TestNoUsernameEnumeration();
            TestPasswordStorage();
            TestRoleChecks();
            TestAdminProtectionRules();
            TestAdminPasswordPolicy();
        }

        // ---------------- 1. Login with SQL injection ----------------

        /// <summary>Every payload must fail as username AND as password, even with the real admin password.</summary>
        private void TestLoginInjection()
        {
            report.StartGroup("1 Login injection");
            foreach (string payload in LoginPayloads)
            {
                string message;
                bool asUsername = authService.Login(payload, "anything", out message) == null;
                bool asUsernameRealPassword = authService.Login(payload, AdminPassword, out message) == null;
                bool asPassword = authService.Login(AdminUsername, payload, out message) == null;
                report.Check("Payload " + payload + " is refused",
                    asUsername && asUsernameRealPassword && asPassword,
                    "as username: " + Word(asUsername && asUsernameRealPassword) + ", as password: " + Word(asPassword));
            }
            // 7 wrong passwords for "admin" locked the account: unlock it for the next tests
            userRepository.UpdateLoginState(adminId, 0, null);

            string error;
            User admin = authService.Login(AdminUsername, AdminPassword, out error);
            report.Check("The real admin password still works (control test)", admin != null, error);
        }

        // ---------------- 2. Stored injection (register, lesson, category, search) ----------------

        /// <summary>Payloads are saved as plain text; no table is dropped, row counts change only by the rows we added.</summary>
        private void TestStoredInjection()
        {
            report.StartGroup("2 Stored injection");
            Dictionary<string, int> before = CountAllTables();

            string userPayload = "Robert'); DROP TABLE Users;--";
            string error = authService.Register(userPayload, "robert_tables", "Student#2026", "Student#2026");
            User robert = userRepository.GetByUsername("robert_tables");
            report.Check("Register: full name with DROP TABLE is stored literally",
                error == "" && robert != null && robert.FullName == userPayload, error);

            string badUsernameError = authService.Register("Bobby Tables", "x'; DROP TABLE Users;--", "Student#2026", "Student#2026");
            report.Check("Register: username with SQL is rejected by validation", badUsernameError != "", badUsernameError);

            Category category = new Category();
            category.Name = "Robert'); DROP TABLE Categories;--";
            category.Description = "'; DELETE FROM Lessons; --";
            int categoryId = categoryRepository.Add(category);
            Category savedCategory = categoryRepository.GetById(categoryId);
            report.Check("Add category: name and description stored literally",
                savedCategory != null && savedCategory.Name == category.Name && savedCategory.Description == category.Description);

            Lesson lesson = new Lesson();
            lesson.CategoryId = categoryId;
            lesson.Title = "x'); DELETE FROM Lessons;--";
            lesson.Content = "Robert'); DROP TABLE Questions;--";
            lesson.CodeExample = "\"; DROP TABLE QuizAttempts; --";
            int lessonId = lessonRepository.Add(lesson);
            Lesson savedLesson = lessonRepository.GetById(lessonId);
            report.Check("Add lesson: title, content and code stored literally",
                savedLesson != null && savedLesson.Title == lesson.Title &&
                savedLesson.Content == lesson.Content && savedLesson.CodeExample == lesson.CodeExample);

            List<Lesson> found = lessonRepository.Search(lesson.Title);
            report.Check("Search for the payload finds only that one lesson",
                found.Count == 1 && found[0].Id == lessonId, found.Count + " row(s)");

            List<ActivityLogEntry> logRows = logRepository.Search(0, "x' OR '1'='1", DateTime.Today.AddYears(-1), DateTime.Today);
            report.Check("Activity log filter with a payload returns 0 rows", logRows.Count == 0, logRows.Count + " row(s)");

            bool allTablesExist = true;
            foreach (string table in TableNames)
            {
                if (!TableExists(table))
                {
                    allTablesExist = false;
                }
            }
            report.Check("All 8 tables still exist", allTablesExist);

            Dictionary<string, int> after = CountAllTables();
            bool countsOk = after["Users"] == before["Users"] + 1 &&
                            after["Categories"] == before["Categories"] + 1 &&
                            after["Lessons"] == before["Lessons"] + 1 &&
                            after["Questions"] == before["Questions"] &&
                            after["QuizAttempts"] == before["QuizAttempts"] &&
                            after["LessonSlides"] == before["LessonSlides"] &&
                            after["UserBadges"] == before["UserBadges"];
            report.Check("Row counts changed only by the rows we added", countsOk,
                "Users " + before["Users"] + "→" + after["Users"] + ", Lessons " + before["Lessons"] + "→" + after["Lessons"] +
                ", Questions " + before["Questions"] + "→" + after["Questions"]);

            // Remove the test rows again so the next tests start clean
            lessonRepository.Delete(lessonId);
            categoryRepository.Delete(categoryId);
        }

        // ---------------- 3. Search injection ----------------

        /// <summary>A LIKE search with SQL or wildcards in it must not return extra rows.</summary>
        private void TestSearchInjection()
        {
            report.StartGroup("3 Search injection");
            int total = lessonRepository.GetAll().Count;

            List<Lesson> injected = lessonRepository.Search("%' OR 1=1 --");
            report.Check("Search \"%' OR 1=1 --\" returns no rows", injected.Count == 0,
                injected.Count + " of " + total + " lessons");

            List<Lesson> percent = lessonRepository.Search("%");
            report.Check("Search \"%\" is a normal character, not \"all rows\"", percent.Count == 0,
                percent.Count + " of " + total + " lessons");

            List<Lesson> underscore = lessonRepository.Search("_");
            report.Check("Search \"_\" is a normal character, not \"any letter\"", underscore.Count == 0,
                underscore.Count + " of " + total + " lessons");

            List<Lesson> normal = lessonRepository.Search("Loops");
            report.Check("A normal search (\"Loops\") still works (control test)", normal.Count >= 1, normal.Count + " row(s)");
        }

        // ---------------- 4. Lockout ----------------

        /// <summary>5 wrong passwords lock the account; the right password is refused during the lock.</summary>
        private void TestLockout()
        {
            report.StartGroup("4 Lockout");
            string password = "Lock#Pass2026";
            int userId = authService.CreateUser("Lock Tester", "lock_user", password, User.RoleStudent);

            string message = "";
            bool sameMessageEveryTime = true;
            for (int attempt = 1; attempt <= AuthService.MaxFailedAttempts; attempt++)
            {
                authService.Login("lock_user", "wrong-password-" + attempt, out message);
                if (message != AuthService.WrongCredentialsMessage)
                {
                    sameMessageEveryTime = false;
                }
            }
            report.Check("Wrong passwords 1-5 all say \"" + AuthService.WrongCredentialsMessage + "\"",
                sameMessageEveryTime, "no \"attempts left\" counter");

            User locked = userRepository.GetById(userId);
            report.Check("After 5 wrong passwords the account is locked", locked.IsLocked,
                "locked until " + (locked.LockedUntil.HasValue ? locked.LockedUntil.Value.ToString("HH:mm:ss") : "-"));

            User duringLock = authService.Login("lock_user", password, out message);
            report.Check("Correct password during the lock is refused",
                duringLock == null && message.Contains("locked"), message);

            // Instead of waiting 5 real minutes, we move the end of the lock into the past
            userRepository.UpdateLoginState(userId, 0, DateTime.Now.AddMinutes(-1));
            User afterLock = authService.Login("lock_user", password, out message);
            report.Check("After the lock time the correct password works", afterLock != null, message);
        }

        // ---------------- 5. No username enumeration ----------------

        /// <summary>Unknown username and wrong password must look exactly the same: same text, similar time.</summary>
        private void TestNoUsernameEnumeration()
        {
            report.StartGroup("5 Username enumeration");
            authService.CreateUser("Enum Tester", "enum_user", "Enum#Pass2026", User.RoleStudent);
            User enumUser = userRepository.GetByUsername("enum_user");

            string unknownMessage;
            string wrongPasswordMessage;
            authService.Login("no_such_user_42", "Whatever#1", out unknownMessage);
            authService.Login("enum_user", "Whatever#1", out wrongPasswordMessage);
            report.Check("Unknown username and wrong password give the identical message",
                unknownMessage == wrongPasswordMessage, "\"" + unknownMessage + "\"");

            // Timing: both answers must cost about the same (both run one PBKDF2 hash).
            // 3 rounds each; we stay below 5 wrong passwords so the account is not locked.
            long unknownTicks = 0;
            long wrongTicks = 0;
            string ignored;
            for (int round = 0; round < 3; round++)
            {
                Stopwatch watch = Stopwatch.StartNew();
                authService.Login("no_such_user_" + round, "Whatever#1", out ignored);
                unknownTicks += watch.ElapsedTicks;

                watch = Stopwatch.StartNew();
                authService.Login("enum_user", "Whatever#1", out ignored);
                wrongTicks += watch.ElapsedTicks;
            }
            userRepository.UpdateLoginState(enumUser.Id, 0, null);
            double unknownMs = unknownTicks * 1000.0 / Stopwatch.Frequency / 3;
            double wrongMs = wrongTicks * 1000.0 / Stopwatch.Frequency / 3;
            double ratio = unknownMs / wrongMs;
            report.Check("Unknown username takes about as long as a wrong password",
                ratio > 0.5 && ratio < 2.0, string.Format("unknown {0:0} ms, wrong password {1:0} ms", unknownMs, wrongMs));
        }

        // ---------------- 6. Password storage ----------------

        /// <summary>PBKDF2 format, no plain text in the file, unique salts, and the old SHA-256 upgrade.</summary>
        private void TestPasswordStorage()
        {
            report.StartGroup("6 Password storage");
            string samePassword = "Same#Secret2026";
            int firstId = authService.CreateUser("Twin One", "twin_one", samePassword, User.RoleStudent);
            int secondId = authService.CreateUser("Twin Two", "twin_two", samePassword, User.RoleStudent);
            User first = userRepository.GetById(firstId);
            User second = userRepository.GetById(secondId);

            string expectedStart = "pbkdf2$" + AuthService.Pbkdf2Iterations + "$";
            bool format = first.PasswordHash.StartsWith(expectedStart) && first.PasswordHash.Length == expectedStart.Length + 64;
            report.Check("Hash is stored as pbkdf2$100000$<64 hex characters>", format, Cut(first.PasswordHash, 30));

            report.Check("Same password, two users: different salts and hashes",
                first.Salt != second.Salt && first.PasswordHash != second.PasswordHash);

            bool notInRow = !first.PasswordHash.Contains(samePassword) && !first.Salt.Contains(samePassword);
            bool notInFile = !DatabaseFileContains(samePassword) && !DatabaseFileContains(AdminPassword);
            report.Check("The plain password is nowhere in the database file", notInRow && notInFile);

            // Simulate an account from version 1.0: replace the hash with the OLD format SHA-256(salt + password)
            string oldPassword = "Legacy#Pass2026";
            int legacyId = authService.CreateUser("Legacy User", "legacy_user", oldPassword, User.RoleStudent);
            string oldSalt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            string oldHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(oldSalt + oldPassword)));
            userRepository.UpdatePassword(legacyId, oldHash, oldSalt);

            string message;
            User loggedIn = authService.Login("legacy_user", oldPassword, out message);
            User upgraded = userRepository.GetById(legacyId);
            report.Check("Old SHA-256 account can still log in", loggedIn != null, message);
            report.Check("...and its hash is upgraded to PBKDF2 with a new salt",
                AuthService.IsPbkdf2Hash(upgraded.PasswordHash) && upgraded.Salt != oldSalt, Cut(upgraded.PasswordHash, 30));

            User again = authService.Login("legacy_user", oldPassword, out message);
            User wrong = authService.Login("legacy_user", "Legacy#Wrong", out message);
            report.Check("After the upgrade: right password works, wrong one fails", again != null && wrong == null);
        }

        // ---------------- 7. Role checks ----------------

        /// <summary>Self-registered = Student; a student can not open any admin page or the Add user dialog.</summary>
        private void TestRoleChecks()
        {
            report.StartGroup("7 Role-based access");
            authService.Register("Eve Student", "eve", "Student#2026", "Student#2026");
            User eve = userRepository.GetByUsername("eve");
            User robert = userRepository.GetByUsername("robert_tables");
            report.Check("Self-registered accounts are always Students",
                eve != null && eve.Role == User.RoleStudent && robert.Role == User.RoleStudent);

            string message;
            Session.Start(authService.Login("eve", "Student#2026", out message));
            report.Check("AccessGuard.RequireAdmin refuses a student session", !AccessGuard.RequireAdmin("test"));

            // Every class that inherits AdminPageForm (found with reflection, so a new page is tested too)
            List<Type> adminPages = new List<Type>();
            foreach (Type type in typeof(AdminPageForm).Assembly.GetTypes())
            {
                if (type.IsSubclassOf(typeof(AdminPageForm)) && !type.IsAbstract)
                {
                    adminPages.Add(type);
                }
            }
            foreach (Type pageType in adminPages)
            {
                int deniedBefore = logRepository.CountForUser(eve.Id, ActivityLogger.AccessDenied);
                bool stayedOpen = OpensAndStaysOpen((Form)Activator.CreateInstance(pageType));
                int deniedAfter = logRepository.CountForUser(eve.Id, ActivityLogger.AccessDenied);
                report.Check("Student cannot open " + pageType.Name, !stayedOpen && deniedAfter == deniedBefore + 1,
                    "closed itself, AccessDenied logged");
            }

            int usersBefore = userRepository.Count();
            int deniedBeforeDialog = logRepository.CountForUser(eve.Id, ActivityLogger.AccessDenied);
            bool dialogStayedOpen = OpensAndStaysOpen(new AddUserDialog());
            int deniedAfterDialog = logRepository.CountForUser(eve.Id, ActivityLogger.AccessDenied);
            report.Check("Student cannot open AddUserDialog",
                !dialogStayedOpen && deniedAfterDialog == deniedBeforeDialog + 1 && userRepository.Count() == usersBefore,
                "closed itself, AccessDenied logged");

            // Control test: for an admin the same windows DO open (so the test above really proves something)
            Session.Start(authService.Login(AdminUsername, AdminPassword, out message));
            bool adminPageOpens = OpensAndStaysOpen(new ManageUsersForm());
            bool adminDialogOpens = OpensAndStaysOpen(new AddUserDialog());
            report.Check("Admin CAN open ManageUsersForm and AddUserDialog (control test)", adminPageOpens && adminDialogOpens);
            Session.End();
        }

        // ---------------- 8. Last admin and self protection ----------------

        /// <summary>Checks the rules in UserRules with real users from the database.</summary>
        private void TestAdminProtectionRules()
        {
            report.StartGroup("8 Admin protection rules");
            User admin = userRepository.GetById(adminId);
            int secondAdminId = authService.CreateUser("Second Admin", "admin2", "An0ther#Admin", User.RoleAdmin);
            User secondAdmin = userRepository.GetById(secondAdminId);
            int activeAdmins = userRepository.CountActiveAdmins();

            report.Check("Admin cannot demote themselves",
                UserRules.CheckRoleOrStatusChange(admin, admin, User.RoleStudent, true, activeAdmins) != "");
            report.Check("Admin cannot deactivate themselves",
                UserRules.CheckRoleOrStatusChange(admin, admin, User.RoleAdmin, false, activeAdmins) != "");
            report.Check("Admin cannot delete themselves", UserRules.CheckDelete(admin, admin, activeAdmins) != "");
            report.Check("Admin may change their own name (role stays Admin, active)",
                UserRules.CheckRoleOrStatusChange(admin, admin, User.RoleAdmin, true, activeAdmins) == "");

            report.Check("With 2 active admins, the other admin may be demoted (control test)",
                activeAdmins == 2 && UserRules.CheckRoleOrStatusChange(admin, secondAdmin, User.RoleStudent, true, activeAdmins) == "",
                activeAdmins + " active admins");

            // Deactivate the second admin: now "admin" is the LAST active admin
            secondAdmin.IsActive = false;
            userRepository.Update(secondAdmin);
            int remaining = userRepository.CountActiveAdmins();
            User otherAdmin = userRepository.GetById(secondAdminId);
            report.Check("Last active admin is detected", UserRules.IsLastActiveAdmin(admin, remaining), remaining + " active admin");
            report.Check("Last active admin cannot be demoted",
                UserRules.CheckRoleOrStatusChange(otherAdmin, admin, User.RoleStudent, true, remaining) != "");
            report.Check("Last active admin cannot be deactivated",
                UserRules.CheckRoleOrStatusChange(otherAdmin, admin, User.RoleAdmin, false, remaining) != "");
            report.Check("Last active admin cannot be deleted", UserRules.CheckDelete(otherAdmin, admin, remaining) != "");

            User student = userRepository.GetByUsername("eve");
            report.Check("Promoting a student to admin is allowed (control test)",
                UserRules.CheckRoleOrStatusChange(admin, student, User.RoleAdmin, true, remaining) == "");
        }

        // ---------------- 9. Admin password policy ----------------

        /// <summary>Weak admin passwords are rejected everywhere: validator, new account and reset.</summary>
        private void TestAdminPasswordPolicy()
        {
            report.StartGroup("9 Admin password policy");
            string[] weakPasswords = { "admin123", "password", "12345678", "Password1", "short1" };
            string hashBefore = userRepository.GetById(adminId).PasswordHash;
            foreach (string weak in weakPasswords)
            {
                bool validatorRejects = !Validator.IsStrongAdminPassword(weak);
                bool newAccountRejects = authService.ValidateNewAccount("New Admin", "new_admin", weak, User.RoleAdmin) != "";
                bool resetRejects = authService.ResetPassword(adminId, weak) != "";
                report.Check("Admin password \"" + weak + "\" is rejected",
                    validatorRejects && newAccountRejects && resetRejects, "validator, new account, reset");
            }
            report.Check("Admin hash unchanged after the rejected resets", userRepository.GetById(adminId).PasswordHash == hashBefore);
            report.Check("A strong admin password is accepted (control test)", Validator.IsStrongAdminPassword("Kx9!mQ2026"));
        }

        // ---------------- Helpers ----------------

        /// <summary>
        /// Shows the form far outside the screen, lets Windows process its messages for a short
        /// time and returns true when it is still open. The role check closes a denied window at once.
        /// </summary>
        private static bool OpensAndStaysOpen(Form form)
        {
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-10000, -10000);
            form.Show();
            DateTime end = DateTime.Now.AddMilliseconds(700);
            while (!form.IsDisposed && DateTime.Now < end)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            bool stillOpen = !form.IsDisposed;
            if (stillOpen)
            {
                form.Close();
                form.Dispose();
            }
            return stillOpen;
        }

        /// <summary>Row count of every table.</summary>
        private static Dictionary<string, int> CountAllTables()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (string table in TableNames)
            {
                counts.Add(table, Database.ExecuteCount("SELECT COUNT(*) FROM " + table));
            }
            return counts;
        }

        /// <summary>True when SQLite still has a table with this name.</summary>
        private static bool TableExists(string table)
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @name",
                "@name", table) == 1;
        }

        /// <summary>Reads the raw bytes of the database file and looks for the text (UTF-8).</summary>
        private static bool DatabaseFileContains(string text)
        {
            byte[] fileBytes;
            using (FileStream stream = new FileStream(Database.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (MemoryStream memory = new MemoryStream())
            {
                stream.CopyTo(memory);
                fileBytes = memory.ToArray();
            }
            byte[] needle = Encoding.UTF8.GetBytes(text);
            for (int i = 0; i <= fileBytes.Length - needle.Length; i++)
            {
                int j = 0;
                while (j < needle.Length && fileBytes[i + j] == needle[j])
                {
                    j++;
                }
                if (j == needle.Length)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>"refused" or "LOGGED IN" for the details column.</summary>
        private static string Word(bool refused)
        {
            return refused ? "refused" : "LOGGED IN";
        }

        /// <summary>Shortens long values (hashes) for the table.</summary>
        private static string Cut(string text, int length)
        {
            if (text == null || text.Length <= length)
            {
                return text ?? "";
            }
            return text.Substring(0, length) + "...";
        }
    }
}
