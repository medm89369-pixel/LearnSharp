using System;
using System.Collections.Generic;
using System.Globalization;
using LearnSharp.Models;
using LearnSharp.Services;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// The single place that knows where the SQLite file is and how to open it.
    /// It creates the 8 tables, upgrades an older database file, and fills an empty
    /// database with the built-in course content (categories, lessons, slides, questions) on the first run.
    /// It NEVER creates user accounts: the first administrator is created by the person who installs
    /// the app, in FirstRunSetupForm (a real product has no default password).
    /// </summary>
    public static class Database
    {
        /// <summary>Name of the database file, created in %LocalAppData%\LearnSharp (see AppPaths).</summary>
        public const string FileName = "learnsharp.db";

        /// <summary>
        /// SQLite has no real DATE type, so we store dates as text in this format.
        /// "yyyy-MM-dd HH:mm:ss" sorts correctly as text, so ORDER BY and &gt;= / &lt; still work.
        /// </summary>
        public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// Version of the database layout. Version 1 = the first release (5 tables).
        /// Version 2 = UI upgrade: ActivityLog, LessonSlides, UserBadges and new Users columns.
        /// SQLite keeps this number inside the file (PRAGMA user_version).
        /// </summary>
        public const int SchemaVersion = 2;

        /// <summary>SQLite error code 19 = "a constraint failed" (UNIQUE, FOREIGN KEY, CHECK, NOT NULL).</summary>
        private const int SqliteConstraintError = 19;

        /// <summary>Full path of the database file.</summary>
        public static string FilePath
        {
            get { return AppPaths.GetFilePath(FileName); }
        }

        /// <summary>Connection string, built with a builder so the path is always escaped correctly.</summary>
        public static string ConnectionString
        {
            get
            {
                SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder();
                builder.DataSource = FilePath;
                return builder.ToString();
            }
        }

        /// <summary>
        /// Opens a new connection and turns foreign keys ON.
        /// SQLite ignores FOREIGN KEY rules unless this PRAGMA runs on EVERY connection.
        /// The caller must close it - we always do that with a "using" block.
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            SqliteConnection connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA foreign_keys = ON;";
                command.ExecuteNonQuery();
            }
            return connection;
        }

        /// <summary>
        /// Called once from Program.Main:
        /// 1) create the tables that are missing,
        /// 2) upgrade an old database (add the new columns, slides for the old lessons),
        /// 3) add the built-in course content when the database has no categories yet.
        /// No user is created here - see FirstRunSetupForm and Program.Main.
        /// If the .db file is deleted, it is simply created again on the next start.
        /// </summary>
        public static void Initialize()
        {
            CreateTables();
            UpgradeOldDatabase();
            if (ExecuteCount("SELECT COUNT(*) FROM Categories") == 0)
            {
                SeedBuiltInCourse();
            }
            ExecuteNonQuery("PRAGMA user_version = " + SchemaVersion + ";");
        }

        /// <summary>Creates the 8 tables. "IF NOT EXISTS" makes it safe to run every time.</summary>
        private static void CreateTables()
        {
            string sql = @"
CREATE TABLE IF NOT EXISTS Users (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    Username       TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash   TEXT    NOT NULL,
    Salt           TEXT    NOT NULL,
    FullName       TEXT    NOT NULL,
    Role           TEXT    NOT NULL CHECK (Role IN ('Admin', 'Student')),
    IsActive       INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    CreatedAt      TEXT    NOT NULL,
    Xp             INTEGER NOT NULL DEFAULT 0,
    StreakDays     INTEGER NOT NULL DEFAULT 0,
    LastActiveDate TEXT    NULL,
    FailedAttempts INTEGER NOT NULL DEFAULT 0,
    LockedUntil    TEXT    NULL
);

CREATE TABLE IF NOT EXISTS Categories (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    Description TEXT    NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Lessons (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryId  INTEGER NOT NULL,
    Title       TEXT    NOT NULL,
    Content     TEXT    NOT NULL,
    CodeExample TEXT    NOT NULL DEFAULT '',
    Difficulty  TEXT    NOT NULL CHECK (Difficulty IN ('Beginner', 'Intermediate', 'Advanced')),
    OrderNo     INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);

CREATE TABLE IF NOT EXISTS Questions (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    LessonId      INTEGER NOT NULL,
    QuestionText  TEXT    NOT NULL,
    OptionA       TEXT    NOT NULL,
    OptionB       TEXT    NOT NULL,
    OptionC       TEXT    NOT NULL,
    OptionD       TEXT    NOT NULL,
    CorrectOption TEXT    NOT NULL CHECK (CorrectOption IN ('A', 'B', 'C', 'D')),
    FOREIGN KEY (LessonId) REFERENCES Lessons(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS QuizAttempts (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId      INTEGER NOT NULL,
    LessonId    INTEGER NOT NULL,
    Score       INTEGER NOT NULL,
    Total       INTEGER NOT NULL,
    AttemptDate TEXT    NOT NULL,
    FOREIGN KEY (UserId)   REFERENCES Users(Id)   ON DELETE CASCADE,
    FOREIGN KEY (LessonId) REFERENCES Lessons(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS LessonSlides (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    LessonId      INTEGER NOT NULL,
    OrderNo       INTEGER NOT NULL DEFAULT 1,
    SlideType     TEXT    NOT NULL CHECK (SlideType IN ('Intro', 'Concept', 'Code', 'Check', 'Summary')),
    Title         TEXT    NOT NULL,
    Body          TEXT    NOT NULL DEFAULT '',
    CodeExample   TEXT    NOT NULL DEFAULT '',
    CheckQuestion TEXT    NOT NULL DEFAULT '',
    CheckAnswer   TEXT    NOT NULL DEFAULT '',
    FOREIGN KEY (LessonId) REFERENCES Lessons(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS ActivityLog (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId    INTEGER NULL,
    Action    TEXT    NOT NULL,
    Details   TEXT    NOT NULL DEFAULT '',
    CreatedAt TEXT    NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS UserBadges (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId    INTEGER NOT NULL,
    BadgeCode TEXT    NOT NULL,
    EarnedAt  TEXT    NOT NULL,
    UNIQUE (UserId, BadgeCode),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);";
            ExecuteNonQuery(sql);
        }

        /// <summary>
        /// SAFE UPGRADE of a database made by the first version of the app.
        /// "CREATE TABLE IF NOT EXISTS" already added the new tables, but an existing Users table
        /// does not get new columns by itself, so we add each missing column with ALTER TABLE.
        /// Old lessons that have no slides yet get the slides of the built-in course (matched by title).
        /// Nothing is deleted, so the user's data is kept.
        /// </summary>
        private static void UpgradeOldDatabase()
        {
            AddColumnIfMissing("Users", "Xp", "INTEGER NOT NULL DEFAULT 0");
            AddColumnIfMissing("Users", "StreakDays", "INTEGER NOT NULL DEFAULT 0");
            AddColumnIfMissing("Users", "LastActiveDate", "TEXT NULL");
            AddColumnIfMissing("Users", "FailedAttempts", "INTEGER NOT NULL DEFAULT 0");
            AddColumnIfMissing("Users", "LockedUntil", "TEXT NULL");

            if (ExecuteCount("SELECT COUNT(*) FROM Lessons") > 0 && ExecuteCount("SELECT COUNT(*) FROM LessonSlides") == 0)
            {
                foreach (Lesson lesson in new LessonRepository().GetAll())
                {
                    SlideSeedData.AddSlides(lesson.Id, lesson.Title);
                }
            }
        }

        /// <summary>
        /// Adds a column only when it does not exist yet. PRAGMA table_info lists the columns of a table.
        /// (Table and column names cannot be SQL parameters, but here they are fixed texts from our own
        /// code, never user input, so this is safe.)
        /// </summary>
        private static void AddColumnIfMissing(string table, string column, string definition)
        {
            int found = ExecuteCount("SELECT COUNT(*) FROM pragma_table_info('" + table + "') WHERE name = @name", "@name", column);
            if (found == 0)
            {
                ExecuteNonQuery("ALTER TABLE " + table + " ADD COLUMN " + column + " " + definition + ";");
            }
        }

        /// <summary>
        /// Fills an empty database with the BUILT-IN COURSE: 5 categories, 10 lessons with 68 slides
        /// and 40 questions. This is the real curriculum of the product, not test data.
        /// There are no users, quiz attempts, badges or log rows here: all of that is created
        /// by real people using the app. It reuses the repositories, so no SQL is repeated here.
        /// </summary>
        private static void SeedBuiltInCourse()
        {
            int[] categoryIds = SeedCategories();
            SeedData.AddLessonsAndQuestions(categoryIds);
        }

        /// <summary>Adds the 5 categories and returns their new Ids in order.</summary>
        private static int[] SeedCategories()
        {
            CategoryRepository categoryRepository = new CategoryRepository();
            string[,] categories =
            {
                { "C# Basics", "Variables, data types, input/output and operators." },
                { "Control Flow", "Making decisions and repeating code: if, switch and loops." },
                { "Object-Oriented Programming", "Classes, objects, inheritance and polymorphism." },
                { "Collections", "Storing many values: arrays, List<T> and Dictionary." },
                { "Exception Handling", "Handling errors with try/catch/finally and custom exceptions." }
            };

            int[] ids = new int[categories.GetLength(0)];
            for (int i = 0; i < ids.Length; i++)
            {
                Category category = new Category();
                category.Name = categories[i, 0];
                category.Description = categories[i, 1];
                ids[i] = categoryRepository.Add(category);
            }
            return ids;
        }

        /// <summary>Runs a command that returns no rows (CREATE, ALTER, PRAGMA...).</summary>
        public static void ExecuteNonQuery(string sql)
        {
            try
            {
                using (SqliteConnection connection = GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.ExecuteNonQuery();
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not prepare the database.", ex);
            }
        }

        // ---------------- Small helpers used by all repositories ----------------

        /// <summary>Runs a COUNT query without parameters.</summary>
        public static int ExecuteCount(string sql)
        {
            return ExecuteCount(sql, null, null);
        }

        /// <summary>Runs a COUNT query with one optional parameter (METHOD OVERLOADING).</summary>
        public static int ExecuteCount(string sql, string parameterName, object value)
        {
            try
            {
                using (SqliteConnection connection = GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parameterName != null)
                    {
                        command.Parameters.AddWithValue(parameterName, value);
                    }
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not read the totals from the database.", ex);
            }
        }

        /// <summary>Turns a DateTime into the text format stored in the database.</summary>
        public static string ToDbDate(DateTime date)
        {
            return date.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>Turns the stored text back into a DateTime.</summary>
        public static DateTime FromDbDate(string text)
        {
            DateTime date;
            if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date;
            }
            return DateTime.Parse(text, CultureInfo.InvariantCulture);
        }

        /// <summary>True when the error was caused by a FOREIGN KEY rule.</summary>
        public static bool IsForeignKeyError(SqliteException ex)
        {
            return ex.SqliteErrorCode == SqliteConstraintError && ex.Message.Contains("FOREIGN KEY");
        }

        /// <summary>
        /// Translates common constraint errors into plain English.
        /// If the error is something else, the default message is returned.
        /// </summary>
        public static string GetFriendlyMessage(SqliteException ex, string defaultMessage)
        {
            if (ex.SqliteErrorCode != SqliteConstraintError)
            {
                return defaultMessage;
            }
            if (ex.Message.Contains("UNIQUE"))
            {
                return "This name already exists. Please choose a different one.";
            }
            if (ex.Message.Contains("FOREIGN KEY"))
            {
                return "This record is linked to other records (for example a category that does not exist).";
            }
            if (ex.Message.Contains("CHECK"))
            {
                return "One of the values is not allowed.";
            }
            return defaultMessage;
        }
    }
}
