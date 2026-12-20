using System;
using System.IO;
using LearnSharp.Data;
using LearnSharp.Services;
using Microsoft.Data.Sqlite;

namespace LearnSharp.SecurityTests
{
    /// <summary>
    /// Entry point of the security test program. It:
    ///   1. points LearnSharp at a NEW temporary folder (so the real learnsharp.db is never touched),
    ///   2. creates a fresh database there (tables + built-in course),
    ///   3. runs every attack in SecurityTests and prints the PASS/FAIL table,
    ///   4. deletes the temporary folder again.
    /// Exit code 0 = every test passed, 1 = at least one failed.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// STAThread: Windows Forms windows must run on a "single-threaded apartment" thread,
        /// and some tests open the admin forms.
        /// </summary>
        [STAThread]
        private static int Main()
        {
            TestReport report = new TestReport();
            string realDatabase = Database.FilePath;
            string tempFolder = Path.Combine(Path.GetTempPath(), "LearnSharpSecurityTests_" + Guid.NewGuid().ToString("N"));

            // No "Access denied" message boxes: nobody is there to click OK
            AccessGuard.ShowMessages = false;
            AppPaths.UseDataFolder(tempFolder);
            try
            {
                if (string.Equals(Database.FilePath, realDatabase, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Safety stop: the test database would be the real database.");
                    return 1;
                }
                Console.WriteLine("Temporary database: " + Database.FilePath);
                Database.Initialize();

                SecurityTests tests = new SecurityTests(report);
                tests.RunAll();
            }
            catch (Exception ex)
            {
                // An unexpected error is a failed test, not a crash
                report.Check("Test program finished without an unexpected error", false, ex.GetType().Name + ": " + ex.Message);
            }
            finally
            {
                Session.End();
                DeleteTemporaryFolder(tempFolder);
            }

            report.PrintTable();
            return report.FailedCount == 0 ? 0 : 1;
        }

        /// <summary>
        /// Deletes the temporary database. SQLite keeps closed connections in a "pool" for speed,
        /// and a pooled connection keeps the file open, so we clear the pool first.
        /// </summary>
        private static void DeleteTemporaryFolder(string folder)
        {
            try
            {
                SqliteConnection.ClearAllPools();
                if (Directory.Exists(folder))
                {
                    Directory.Delete(folder, true);
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("Note: could not delete the temporary folder " + folder + " (" + ex.Message + ")");
            }
        }
    }
}
