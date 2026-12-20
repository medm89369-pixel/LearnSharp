using System;
using System.Drawing;
using System.Drawing.Text;

namespace LearnSharp.Theming
{
    /// <summary>
    /// The DESIGN SYSTEM of the app: every color, font and size lives here, in ONE place.
    /// Forms and controls never hard-code a color - they ask Theme (for example Theme.Accent).
    /// Because the properties return different values for light and dark mode,
    /// switching the theme is just: change IsDark, then repaint everything.
    ///
    /// (The folder is called "Theme"; the namespace is "Theming" so it does not clash
    /// with the class name Theme.)
    /// </summary>
    public static class Theme
    {
        // ---------------- State ----------------

        private static bool isDark;
        private static bool adminMode;

        /// <summary>Raised after the theme changed, so open windows can repaint themselves.</summary>
        public static event EventHandler ThemeChanged;

        /// <summary>True = dark theme, false = light theme.</summary>
        public static bool IsDark
        {
            get { return isDark; }
        }

        /// <summary>
        /// True while the Admin console is open: the accent becomes teal instead of indigo,
        /// so it is always obvious that you are in the admin area.
        /// </summary>
        public static bool AdminMode
        {
            get { return adminMode; }
            set { adminMode = value; }
        }

        /// <summary>Switches between light and dark and tells everybody (the ThemeChanged event).</summary>
        public static void SetDark(bool dark)
        {
            isDark = dark;
            if (ThemeChanged != null)
            {
                ThemeChanged(null, EventArgs.Empty);
            }
        }

        /// <summary>Picks the light or the dark value (a tiny helper that keeps the properties short).</summary>
        private static Color Pick(Color light, Color dark)
        {
            return isDark ? dark : light;
        }

        // ---------------- Brand colors ----------------

        /// <summary>The main brand color: indigo/violet for students, teal in the admin console.</summary>
        public static Color Accent
        {
            get
            {
                if (adminMode)
                {
                    return Pick(Color.FromArgb(13, 148, 136), Color.FromArgb(45, 212, 191));
                }
                return Pick(Color.FromArgb(108, 92, 231), Color.FromArgb(139, 125, 255));
            }
        }

        /// <summary>Accent when the mouse is over a button.</summary>
        public static Color AccentHover
        {
            get { return Blend(Accent, isDark ? Color.White : Color.Black, 0.12f); }
        }

        /// <summary>Accent while a button is pressed.</summary>
        public static Color AccentPressed
        {
            get { return Blend(Accent, isDark ? Color.White : Color.Black, 0.24f); }
        }

        /// <summary>A very light version of the accent, used for selected rows and soft badges.</summary>
        public static Color AccentSoft
        {
            get { return Blend(Surface, Accent, isDark ? 0.28f : 0.14f); }
        }

        /// <summary>Text drawn ON the accent color (always white).</summary>
        public static Color OnAccent
        {
            get { return isDark && adminMode ? Color.FromArgb(10, 30, 30) : Color.White; }
        }

        /// <summary>Second brand color, used in gradients together with Accent.</summary>
        public static Color Accent2
        {
            get
            {
                if (adminMode)
                {
                    return Color.FromArgb(14, 116, 144);
                }
                return Color.FromArgb(162, 89, 255);
            }
        }

        /// <summary>Green: success, correct answers, completed lessons.</summary>
        public static Color Success
        {
            get { return Pick(Color.FromArgb(16, 185, 129), Color.FromArgb(52, 211, 153)); }
        }

        /// <summary>Amber: warnings, intermediate lessons, streaks.</summary>
        public static Color Warning
        {
            get { return Pick(Color.FromArgb(245, 158, 11), Color.FromArgb(251, 191, 36)); }
        }

        /// <summary>Red: errors, delete buttons, wrong answers.</summary>
        public static Color Danger
        {
            get { return Pick(Color.FromArgb(239, 68, 68), Color.FromArgb(248, 113, 113)); }
        }

        /// <summary>Blue: information messages.</summary>
        public static Color Info
        {
            get { return Pick(Color.FromArgb(59, 130, 246), Color.FromArgb(96, 165, 250)); }
        }

        // ---------------- Neutral colors ----------------

        /// <summary>Window background (behind the cards).</summary>
        public static Color Background
        {
            get { return Pick(Color.FromArgb(245, 246, 250), Color.FromArgb(17, 18, 23)); }
        }

        /// <summary>Card / panel surface.</summary>
        public static Color Surface
        {
            get { return Pick(Color.White, Color.FromArgb(28, 30, 38)); }
        }

        /// <summary>A slightly different surface: hover rows, alternating rows, input fields.</summary>
        public static Color SurfaceAlt
        {
            get { return Pick(Color.FromArgb(248, 249, 252), Color.FromArgb(36, 38, 48)); }
        }

        /// <summary>Background of text boxes and other inputs.</summary>
        public static Color InputBackground
        {
            get { return Pick(Color.White, Color.FromArgb(34, 36, 46)); }
        }

        /// <summary>Thin borders and separator lines.</summary>
        public static Color Border
        {
            get { return Pick(Color.FromArgb(226, 229, 238), Color.FromArgb(52, 55, 68)); }
        }

        /// <summary>Main text color.</summary>
        public static Color TextPrimary
        {
            get { return Pick(Color.FromArgb(24, 26, 38), Color.FromArgb(236, 237, 243)); }
        }

        /// <summary>Secondary text: subtitles and descriptions.</summary>
        public static Color TextSecondary
        {
            get { return Pick(Color.FromArgb(96, 102, 122), Color.FromArgb(165, 169, 186)); }
        }

        /// <summary>Very soft text: placeholders, disabled items, captions.</summary>
        public static Color TextMuted
        {
            get { return Pick(Color.FromArgb(150, 155, 172), Color.FromArgb(110, 114, 132)); }
        }

        /// <summary>Color of the soft card shadow (drawn with transparency).</summary>
        public static Color Shadow
        {
            get { return Pick(Color.FromArgb(30, 40, 60), Color.Black); }
        }

        // ---------------- Shell (sidebar + top bar) ----------------

        /// <summary>
        /// Sidebar background. The admin console ALWAYS has a dark sidebar,
        /// the student shell has a light one in light mode.
        /// </summary>
        public static Color Sidebar
        {
            get
            {
                if (adminMode)
                {
                    return Pick(Color.FromArgb(15, 23, 32), Color.FromArgb(11, 14, 19));
                }
                return Pick(Color.White, Color.FromArgb(22, 23, 30));
            }
        }

        /// <summary>True when the sidebar is dark (text on it must be light).</summary>
        public static bool SidebarIsDark
        {
            get { return adminMode || isDark; }
        }

        /// <summary>Text color on the sidebar.</summary>
        public static Color SidebarText
        {
            get { return SidebarIsDark ? Color.FromArgb(190, 196, 210) : Color.FromArgb(80, 86, 106); }
        }

        /// <summary>Sidebar item background when the mouse is over it.</summary>
        public static Color SidebarHover
        {
            get { return SidebarIsDark ? Color.FromArgb(34, 40, 52) : Color.FromArgb(243, 241, 255); }
        }

        /// <summary>Background of the selected sidebar item.</summary>
        public static Color SidebarActive
        {
            get { return Blend(Sidebar, Accent, SidebarIsDark ? 0.22f : 0.12f); }
        }

        /// <summary>Top bar background.</summary>
        public static Color TopBar
        {
            get { return Surface; }
        }

        // ---------------- Code card (always dark, like a code editor) ----------------

        /// <summary>Background of code examples.</summary>
        public static Color CodeBackground
        {
            get { return Pick(Color.FromArgb(30, 30, 46), Color.FromArgb(13, 14, 20)); }
        }

        /// <summary>Normal code text.</summary>
        public static readonly Color CodeText = Color.FromArgb(220, 223, 235);

        /// <summary>C# keywords (class, int, if...).</summary>
        public static readonly Color CodeKeyword = Color.FromArgb(137, 180, 250);

        /// <summary>"strings" and 'c'haracters.</summary>
        public static readonly Color CodeString = Color.FromArgb(166, 227, 161);

        /// <summary>// comments.</summary>
        public static readonly Color CodeComment = Color.FromArgb(127, 132, 156);

        /// <summary>Numbers like 42 or 3.14.</summary>
        public static readonly Color CodeNumber = Color.FromArgb(250, 179, 135);

        /// <summary>Type names that start with a capital letter (Console, List...).</summary>
        public static readonly Color CodeType = Color.FromArgb(249, 226, 175);

        // ---------------- Chart colors ----------------

        /// <summary>Colors for chart series, bars and donut segments, used in this order.</summary>
        public static Color[] ChartPalette
        {
            get
            {
                return new Color[]
                {
                    Accent,
                    Color.FromArgb(56, 189, 248),
                    Color.FromArgb(52, 211, 153),
                    Color.FromArgb(251, 191, 36),
                    Color.FromArgb(244, 114, 182),
                    Color.FromArgb(248, 113, 113),
                    Color.FromArgb(129, 140, 248)
                };
            }
        }

        /// <summary>Returns a chart color by index; it starts again at the beginning when we run out.</summary>
        public static Color GetChartColor(int index)
        {
            Color[] palette = ChartPalette;
            return palette[Math.Abs(index) % palette.Length];
        }

        /// <summary>Color for a difficulty badge: Beginner green, Intermediate amber, Advanced red.</summary>
        public static Color DifficultyColor(string difficulty)
        {
            if (difficulty == "Advanced")
            {
                return Danger;
            }
            if (difficulty == "Intermediate")
            {
                return Warning;
            }
            return Success;
        }

        /// <summary>Color for a score: green from 75%, amber from 50%, otherwise red.</summary>
        public static Color ScoreColor(double percentage)
        {
            if (percentage >= 75)
            {
                return Success;
            }
            if (percentage >= 50)
            {
                return Warning;
            }
            return Danger;
        }

        // ---------------- Fonts ----------------
        // Fonts are created ONCE and shared (creating a Font in every paint would waste memory).

        /// <summary>Normal UI font family.</summary>
        public const string FontFamilyName = "Segoe UI";

        /// <summary>Semi-bold UI font family, used for titles.</summary>
        public const string FontFamilySemibold = "Segoe UI Semibold";

        /// <summary>Page titles (H1).</summary>
        public static readonly Font H1 = new Font(FontFamilySemibold, 20F);

        /// <summary>Section titles (H2).</summary>
        public static readonly Font H2 = new Font(FontFamilySemibold, 14F);

        /// <summary>Card titles (H3).</summary>
        public static readonly Font H3 = new Font(FontFamilySemibold, 11F);

        /// <summary>Normal text.</summary>
        public static readonly Font Body = new Font(FontFamilyName, 10F);

        /// <summary>Bold normal text.</summary>
        public static readonly Font BodyBold = new Font(FontFamilySemibold, 10F);

        /// <summary>Small text: captions, hints, badges.</summary>
        public static readonly Font Caption = new Font(FontFamilyName, 8.5F);

        /// <summary>Monospace font for code.</summary>
        public static readonly Font Code = new Font("Consolas", 10.5F);

        /// <summary>
        /// The icon font. Windows 11 has "Segoe Fluent Icons", Windows 10 has "Segoe MDL2 Assets".
        /// Both use the same codes for the common icons, so we take whichever is installed.
        /// </summary>
        public static readonly string IconFontName = FindIconFont();

        /// <summary>Icon font in normal size.</summary>
        public static readonly Font Icon = new Font(IconFontName, 12F);

        /// <summary>Icon font in small size (inside buttons and text boxes).</summary>
        public static readonly Font IconSmall = new Font(IconFontName, 10F);

        /// <summary>Big icon font for empty states ("No data yet" pictures in charts).</summary>
        public static readonly Font IconLarge = new Font(IconFontName, 24F);

        /// <summary>Returns the first icon font that is installed on this PC.</summary>
        private static string FindIconFont()
        {
            using (InstalledFontCollection fonts = new InstalledFontCollection())
            {
                foreach (FontFamily family in fonts.Families)
                {
                    if (family.Name == "Segoe Fluent Icons")
                    {
                        return family.Name;
                    }
                }
            }
            return "Segoe MDL2 Assets";
        }

        // ---------------- Spacing (8 px grid) and corners ----------------

        /// <summary>Half step of the grid (4 px).</summary>
        public const int SpaceXS = 4;

        /// <summary>One step of the 8 px grid.</summary>
        public const int SpaceS = 8;

        /// <summary>Two steps (16 px): normal padding.</summary>
        public const int SpaceM = 16;

        /// <summary>Three steps (24 px): space between cards.</summary>
        public const int SpaceL = 24;

        /// <summary>Four steps (32 px): page margins.</summary>
        public const int SpaceXL = 32;

        /// <summary>Corner radius of buttons and text boxes.</summary>
        public const int Radius = 10;

        /// <summary>Corner radius of cards.</summary>
        public const int RadiusLarge = 12;

        // ---------------- Icon codes (Segoe Fluent Icons / MDL2) ----------------
        // Each icon is one character of the icon font; the comment says what it shows.

        public const string IconHome = "\uE80F";       // house
        public const string IconBook = "\uE82D";       // open book
        public const string IconChart = "\uE9D2";      // bar chart
        public const string IconTrophy = "\uE7C1";     // flag / trophy
        public const string IconSettings = "\uE713";   // gear
        public const string IconLogout = "\uF3B1";     // sign out
        public const string IconUser = "\uE77B";       // person
        public const string IconUsers = "\uE716";      // people
        public const string IconLock = "\uE72E";       // padlock
        public const string IconSearch = "\uE721";     // magnifier
        public const string IconEye = "\uE7B3";        // eye (show password)
        public const string IconEyeOff = "\uED1A";     // eye crossed out (hide password)
        public const string IconMenu = "\uE700";       // hamburger
        public const string IconAdd = "\uE710";        // plus
        public const string IconSave = "\uE74E";       // floppy disk
        public const string IconDelete = "\uE74D";     // trash can
        public const string IconClear = "\uE894";      // eraser / clear
        public const string IconEdit = "\uE70F";       // pencil
        public const string IconCheck = "\uE73E";      // check mark
        public const string IconClose = "\uE711";      // X
        public const string IconMinimize = "\uE921";   // minus
        public const string IconNext = "\uE72A";       // arrow right
        public const string IconBack = "\uE72B";       // arrow left
        public const string IconUp = "\uE70E";         // chevron up
        public const string IconDown = "\uE70D";       // chevron down
        public const string IconCopy = "\uE8C8";       // copy
        public const string IconExcel = "\uE9F9";      // table / report
        public const string IconPrint = "\uE749";      // printer
        public const string IconRefresh = "\uE72C";    // refresh
        public const string IconFolder = "\uE8B7";     // folder (categories)
        public const string IconQuestion = "\uE897";   // help / question
        public const string IconList = "\uE8FD";       // bulleted list (activity log)
        public const string IconShield = "\uEA18";     // shield (admin)
        public const string IconMoon = "\uE708";       // moon (dark theme)
        public const string IconSun = "\uE706";        // sun (light theme)
        public const string IconPlay = "\uE768";       // play
        public const string IconKey = "\uE8D7";        // key (password)
        public const string IconFire = "\uE945";       // lightning (streak)
        public const string IconStar = "\uE734";       // star (XP)
        public const string IconCode = "\uE943";       // code brackets
        public const string IconMail = "\uE715";       // envelope
        public const string IconTimer = "\uE916";      // stopwatch
        public const string IconInfo = "\uE946";       // info circle
        public const string IconWarning = "\uE7BA";    // warning triangle
        public const string IconSlides = "\uE8A1";     // slideshow / preview
        public const string IconBadge = "\uE8EC";      // tag / badge

        // ---------------- Color helpers ----------------

        /// <summary>
        /// Mixes two colors. amount = 0 gives "from", amount = 1 gives "to", 0.5 is half way.
        /// Used for hover colors and for color animations.
        /// </summary>
        public static Color Blend(Color from, Color to, float amount)
        {
            if (amount < 0)
            {
                amount = 0;
            }
            if (amount > 1)
            {
                amount = 1;
            }
            int a = (int)(from.A + (to.A - from.A) * amount);
            int r = (int)(from.R + (to.R - from.R) * amount);
            int g = (int)(from.G + (to.G - from.G) * amount);
            int b = (int)(from.B + (to.B - from.B) * amount);
            return Color.FromArgb(a, r, g, b);
        }

        /// <summary>Returns the same color with a new transparency (0 = invisible, 255 = solid).</summary>
        public static Color WithAlpha(Color color, int alpha)
        {
            return Color.FromArgb(Math.Max(0, Math.Min(255, alpha)), color.R, color.G, color.B);
        }
    }
}
