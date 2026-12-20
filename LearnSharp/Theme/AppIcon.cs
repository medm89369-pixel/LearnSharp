using System.Drawing;
using System.IO;
using System.Reflection;

namespace LearnSharp.Theming
{
    /// <summary>
    /// The LearnSharp window icon. LearnSharp.ico is used twice:
    ///   - as ApplicationIcon in the .csproj: the icon of LearnSharp.exe in Explorer and the taskbar,
    ///   - as an EMBEDDED RESOURCE inside the .exe: loaded here once and given to every window
    ///     by ThemeManager.Apply, so no form shows the default WinForms icon.
    /// </summary>
    public static class AppIcon
    {
        private static Icon icon;
        private static bool triedToLoad;

        /// <summary>The icon (loaded on first use), or null if it could not be read.</summary>
        public static Icon Icon
        {
            get
            {
                if (!triedToLoad)
                {
                    triedToLoad = true;
                    icon = LoadFromResource();
                }
                return icon;
            }
        }

        /// <summary>Reads "LearnSharp.ico" from the resources inside our own .exe.</summary>
        private static Icon LoadFromResource()
        {
            Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LearnSharp.ico");
            if (stream == null)
            {
                return null;   // for example inside the Visual Studio Designer
            }
            using (stream)
            {
                return new Icon(stream);
            }
        }
    }
}
