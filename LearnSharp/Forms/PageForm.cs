using System;
using System.ComponentModel;
using System.Windows.Forms;
using LearnSharp.Services;

namespace LearnSharp.Forms
{
    /// <summary>
    /// The parent class of every PAGE that is shown inside a shell window (INHERITANCE).
    /// A page is a normal Form (so it opens in the Visual Studio Designer), but the shell shows it
    /// with TopLevel = false, which turns it into a child control inside the content area.
    ///
    /// Child pages can OVERRIDE (POLYMORPHISM):
    ///   - RequiresAdmin   : true for admin pages (see AdminPageForm)
    ///   - Breadcrumb      : the small path under the title, for example "Learn › Loops"
    ///   - OnThemeChanged  : re-color things the ThemeManager cannot know about
    ///   - HandleShortcut  : keyboard shortcuts such as Ctrl+S
    /// </summary>
    public class PageForm : Form
    {
        private string pageKey = "";

        /// <summary>Creates the page.</summary>
        public PageForm()
        {
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
        }

        /// <summary>The shell that shows this page (set by ShellForm.ShowPage).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ShellForm Shell { get; set; }

        /// <summary>Which sidebar button belongs to this page, for example "learn".</summary>
        [Category("Page")]
        [DefaultValue("")]
        public string PageKey
        {
            get { return pageKey; }
            set { pageKey = value ?? ""; }
        }

        /// <summary>Only administrators may open this page. False for normal pages.</summary>
        [Browsable(false)]
        public virtual bool RequiresAdmin
        {
            get { return false; }
        }

        /// <summary>The path shown under the page title. By default "LearnSharp › Title".</summary>
        [Browsable(false)]
        public virtual string Breadcrumb
        {
            get { return "LearnSharp  ›  " + Text; }
        }

        /// <summary>Called by the shell after the theme changed. Override to re-color custom things.</summary>
        public virtual void OnThemeChanged()
        {
        }

        /// <summary>Lets the page react to a shortcut key (for example Ctrl+S). Return true when handled.</summary>
        public virtual bool HandleShortcut(Keys keyData)
        {
            return false;
        }

        /// <summary>
        /// True while Visual Studio shows this page in the Designer. In that case we must not
        /// touch the database or the Session (they do not exist at design time).
        /// </summary>
        protected bool IsInDesigner
        {
            get { return DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime; }
        }

        /// <summary>Shows a friendly database error (used by every page).</summary>
        protected void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// The parent of every ADMIN page. SECURITY (defense in depth):
    /// the student shell has no admin buttons at all, but even if somebody found another way to
    /// open an admin page, this class checks Session.IsAdmin when the page loads and closes the
    /// page immediately for non-admins (and writes "AccessDenied" into the activity log).
    /// </summary>
    public class AdminPageForm : PageForm
    {
        /// <summary>Admin pages always require the Admin role (POLYMORPHISM: overrides PageForm).</summary>
        public override bool RequiresAdmin
        {
            get { return true; }
        }

        /// <summary>Admin pages show "Admin console › Title".</summary>
        public override string Breadcrumb
        {
            get { return "Admin console  ›  " + Text; }
        }

        /// <summary>The security check runs before the page's own Load code.</summary>
        protected override void OnLoad(EventArgs e)
        {
            // AccessGuard logs "AccessDenied" and shows the message when the user is not an admin
            if (!IsInDesigner && !AccessGuard.RequireAdmin(Text))
            {
                // Close a moment later: closing a form in the middle of its own Load is not allowed.
                BeginInvoke(new MethodInvoker(this.Close));
                return;   // the page's own Load event is NOT raised, so no data is loaded
            }
            base.OnLoad(e);
        }
    }
}
