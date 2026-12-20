using System;
using System.IO;

namespace LearnSharp.Services
{
    /// <summary>
    /// The one place that decides WHERE LearnSharp keeps its files (learnsharp.db and settings.ini).
    ///
    /// WHY %LocalAppData%\LearnSharp AND NOT THE .EXE FOLDER:
    ///   1. Programs are normally installed in "C:\Program Files", and Windows does not let
    ///      normal users write there. A database next to the .exe would fail to save.
    ///   2. When a new version of the program is installed, its folder is replaced.
    ///      The user's data must survive updates, so it lives in a separate, per-user folder.
    ///   3. Every Windows user gets their own LocalAppData folder, so data is not mixed up.
    /// Real Windows apps (browsers, Teams, VS Code...) all do the same.
    /// </summary>
    public static class AppPaths
    {
        /// <summary>Name of our sub folder inside LocalAppData.</summary>
        public const string FolderName = "LearnSharp";

        // null = the normal folder in LocalAppData. Only the security tests change it (see UseDataFolder).
        private static string customFolder;

        /// <summary>
        /// Full path of the data folder, for example C:\Users\Ana\AppData\Local\LearnSharp.
        /// The folder is created the first time it is needed (CreateDirectory does nothing if it exists).
        /// </summary>
        public static string DataFolder
        {
            get
            {
                string folder = customFolder;
                if (folder == null)
                {
                    string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    folder = Path.Combine(localAppData, FolderName);
                }
                Directory.CreateDirectory(folder);
                return folder;
            }
        }

        /// <summary>
        /// Makes the app use another data folder. ONLY the security test program calls this, so it
        /// works on a temporary database and NEVER touches the real learnsharp.db of the user.
        /// </summary>
        public static void UseDataFolder(string folder)
        {
            customFolder = folder;
        }

        /// <summary>Full path of a file inside the data folder.</summary>
        public static string GetFilePath(string fileName)
        {
            return Path.Combine(DataFolder, fileName);
        }
    }
}
