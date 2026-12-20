using System;
using System.Collections.Generic;
using System.IO;

namespace LearnSharp.Services
{
    /// <summary>
    /// The user's small personal settings, saved in a text file "settings.ini" in %LocalAppData%\LearnSharp (see AppPaths):
    ///   DarkMode=true
    ///   RememberedUsername=student
    ///   SidebarCollapsed=false
    /// We NEVER save a password here - only the username ("Remember me").
    /// </summary>
    public static class AppSettings
    {
        /// <summary>Name of the settings file.</summary>
        public const string FileName = "settings.ini";

        private static bool loaded;

        /// <summary>True = the dark theme was chosen.</summary>
        public static bool DarkMode { get; set; }

        /// <summary>The username to fill in on the login screen ("" = none).</summary>
        public static string RememberedUsername { get; set; }

        /// <summary>True = the sidebar shows only icons.</summary>
        public static bool SidebarCollapsed { get; set; }

        /// <summary>Full path of the settings file.</summary>
        public static string FilePath
        {
            get { return AppPaths.GetFilePath(FileName); }
        }

        /// <summary>Reads the file once. A missing or broken file simply means "default settings".</summary>
        public static void Load()
        {
            if (loaded)
            {
                return;
            }
            loaded = true;
            RememberedUsername = "";
            if (!File.Exists(FilePath))
            {
                return;
            }
            try
            {
                Dictionary<string, string> values = new Dictionary<string, string>();
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    int equals = line.IndexOf('=');
                    if (equals > 0)
                    {
                        values[line.Substring(0, equals).Trim()] = line.Substring(equals + 1).Trim();
                    }
                }
                DarkMode = GetValue(values, "DarkMode") == "true";
                SidebarCollapsed = GetValue(values, "SidebarCollapsed") == "true";
                RememberedUsername = GetValue(values, "RememberedUsername");
            }
            catch (IOException)
            {
                // Cannot read the file: keep the defaults
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>Writes all settings to the file. Errors are ignored (settings are not critical).</summary>
        public static void Save()
        {
            try
            {
                string[] lines =
                {
                    "DarkMode=" + (DarkMode ? "true" : "false"),
                    "SidebarCollapsed=" + (SidebarCollapsed ? "true" : "false"),
                    "RememberedUsername=" + (RememberedUsername ?? "")
                };
                File.WriteAllLines(FilePath, lines);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private static string GetValue(Dictionary<string, string> values, string key)
        {
            return values.ContainsKey(key) ? values[key] : "";
        }
    }
}
