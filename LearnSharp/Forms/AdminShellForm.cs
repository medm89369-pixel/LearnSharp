using System;
using System.Windows.Forms;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// The ADMIN console: a separate window with a dark sidebar, an "ADMIN CONSOLE" badge
    /// and a teal accent (Theme.AdminMode), so it is always clear you are in the admin area.
    /// INHERITS ShellForm and adds the admin pages.
    /// SECURITY: the constructor refuses to open for a non-admin (defense in depth -
    /// Program.cs already routes students to the student shell).
    /// </summary>
    public partial class AdminShellForm : ShellForm
    {
        /// <summary>Creates the admin console. Throws when the user is not an admin.</summary>
        public AdminShellForm()
        {
            // Teal accent must be active BEFORE the controls are created and painted
            Theme.AdminMode = true;
            InitializeComponent();
            if (LicenseManagerIsRuntime() && !Session.IsAdmin)
            {
                throw new UnauthorizedAccessException("The admin console is only for administrators.");
            }
        }

        /// <summary>True when the program really runs (not inside the Visual Studio Designer).</summary>
        private static bool LicenseManagerIsRuntime()
        {
            return System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Runtime;
        }

        private void AdminShellForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || !Session.IsLoggedIn)
            {
                return;
            }
            ShowHomePage();
        }

        /// <summary>POLYMORPHISM: the admin version of "which page belongs to this key".</summary>
        protected override PageForm CreatePage(string pageKey)
        {
            switch (pageKey)
            {
                case "overview": return new AdminDashboardForm();
                case "lessons": return new ManageLessonsForm();
                case "questions": return new ManageQuestionsForm();
                case "categories": return new ManageCategoriesForm();
                case "users": return new ManageUsersForm();
                case "reports": return new ReportsForm();
                case "activity": return new ActivityLogForm();
                default: return base.CreatePage(pageKey);
            }
        }

        /// <summary>The first page is the overview dashboard.</summary>
        public override void ShowHomePage()
        {
            OpenPage("overview");
        }

        /// <summary>The search box opens Lessons &amp; Slides filtered by the text.</summary>
        protected override void Search(string text)
        {
            ManageLessonsForm page = new ManageLessonsForm();
            page.SearchText = text;
            ShowPage(page);
        }

        /// <summary>Leaving the admin console switches the accent back to indigo.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Theme.AdminMode = false;
        }
    }
}
