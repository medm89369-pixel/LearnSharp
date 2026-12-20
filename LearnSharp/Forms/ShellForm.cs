using System;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Models;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// The common window of BOTH apps (VISUAL INHERITANCE): sidebar, top bar, content area,
    /// menu and status bar are designed ONCE here. StudentShellForm and AdminShellForm inherit
    /// this layout and only add their own sidebar buttons and pages.
    ///
    /// The shell is responsible for:
    ///   - showing pages inside the content area (ShowPage) with a short slide-in animation,
    ///   - collapsing / expanding the sidebar (animated width),
    ///   - the light / dark theme toggle,
    ///   - the search box (Ctrl+F) and keyboard shortcuts,
    ///   - SECURITY: automatic logout after 15 minutes without activity.
    /// </summary>
    public partial class ShellForm : Form
    {
        /// <summary>Minutes without mouse/keyboard activity before the automatic logout.</summary>
        public const int IdleTimeoutMinutes = 15;

        private const int SidebarExpandedWidth = 240;
        private const int SidebarCollapsedWidth = 72;

        private readonly IdleMonitor idleMonitor = new IdleMonitor();
        // Sidebar width animation: 0 = expanded, 1 = collapsed (250 ms)
        private readonly Animation sidebarAnimation = new Animation();
        // Page slide-in animation: 1 = page is still shifted to the right, 0 = in place (200 ms)
        private readonly Animation pageAnimation = new Animation();
        private PageForm currentPage;
        private bool collapsed;
        private bool loadingTheme;

        /// <summary>True when the window was closed with "Log out" (then the login appears again).</summary>
        public bool LoggedOut { get; private set; }

        /// <summary>Creates the shell.</summary>
        public ShellForm()
        {
            InitializeComponent();
            sidebarAnimation.Tick += new EventHandler(this.SidebarAnimation_Tick);
            pageAnimation.Tick += new EventHandler(this.PageAnimation_Tick);
            pageAnimation.Finished += new EventHandler(this.PageAnimation_Finished);
        }

        /// <summary>The page shown now (or null).</summary>
        public PageForm CurrentPage
        {
            get { return currentPage; }
        }

        private void ShellForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || !Session.IsLoggedIn)
            {
                return;
            }
            loadingTheme = true;
            tglTheme.Checked = Theme.IsDark;
            mnuDarkMode.Checked = Theme.IsDark;
            loadingTheme = false;

            ThemeManager.Apply(this);
            RefreshUserInfo();
            lblStatusDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");

            if (AppSettings.SidebarCollapsed)
            {
                collapsed = true;
                sidebarAnimation.SetValue(1f);
            }
            ResizeNavButtons();

            // Start watching keyboard + mouse for the automatic logout
            Application.AddMessageFilter(idleMonitor);
            tmrIdle.Start();
        }

        // ---------------- Pages ----------------

        /// <summary>
        /// Shows a page in the content area. The previous page is closed.
        /// SECURITY: an admin page is refused here when the user is not an admin
        /// (and the page checks again by itself in AdminPageForm.OnLoad).
        /// </summary>
        public void ShowPage(PageForm page)
        {
            if (page.RequiresAdmin && !Session.IsAdmin)
            {
                ActivityLogger.Log(ActivityLogger.AccessDenied, page.Text);
                MessageBox.Show("This page is only for administrators.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                page.Dispose();
                return;
            }

            // Forget the old page BEFORE closing it, so Page_FormClosed knows it was replaced on purpose
            PageForm oldPage = currentPage;
            currentPage = null;
            if (oldPage != null)
            {
                oldPage.Close();
                oldPage.Dispose();
            }

            currentPage = page;
            page.Shell = this;
            page.TopLevel = false;            // a Form INSIDE another form
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.None;       // during the slide-in; Dock = Fill when it is done
            page.Bounds = new System.Drawing.Rectangle(DrawingHelper.Scale(this, 30), 0, pnlContent.ClientSize.Width, pnlContent.ClientSize.Height);
            page.FormClosed += new FormClosedEventHandler(this.Page_FormClosed);
            pnlContent.Controls.Add(page);
            ThemeManager.Apply(page);
            page.Show();
            page.OnThemeChanged();

            lblPageTitle.Text = page.Text;
            lblBreadcrumb.Text = page.Breadcrumb;
            MarkActiveButton(page.PageKey);

            // Slide in: the page starts 30 px to the right and moves into place in 200 ms
            pageAnimation.SetValue(1f);
            pageAnimation.AnimateTo(0f, 200);
        }

        private void PageAnimation_Tick(object sender, EventArgs e)
        {
            if (currentPage != null && !currentPage.IsDisposed)
            {
                currentPage.Left = (int)(DrawingHelper.Scale(this, 30) * pageAnimation.Value);
            }
        }

        private void PageAnimation_Finished(object sender, EventArgs e)
        {
            if (currentPage != null && !currentPage.IsDisposed)
            {
                currentPage.Dock = DockStyle.Fill;
            }
        }

        /// <summary>A page closed itself (for example an admin page refused a student): show home.</summary>
        private void Page_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (sender == currentPage)
            {
                currentPage = null;
                if (!IsDisposed && !Disposing && Visible)
                {
                    BeginInvoke(new MethodInvoker(this.ShowHomePage));
                }
            }
        }

        /// <summary>Opens the page that belongs to a sidebar key. Children override CreatePage.</summary>
        public void OpenPage(string pageKey)
        {
            PageForm page = CreatePage(pageKey);
            if (page != null)
            {
                ShowPage(page);
            }
        }

        /// <summary>
        /// Creates the page for a key ("home", "learn"...). The base shell only knows "settings";
        /// each child shell OVERRIDES this method with its own pages (POLYMORPHISM).
        /// </summary>
        protected virtual PageForm CreatePage(string pageKey)
        {
            if (pageKey == "settings")
            {
                return new SettingsForm();
            }
            return null;
        }

        /// <summary>The first page of the shell. Children override it.</summary>
        public virtual void ShowHomePage()
        {
        }

        /// <summary>What the top-bar search does. Children override it.</summary>
        protected virtual void Search(string text)
        {
        }

        /// <summary>Highlights the sidebar button whose PageKey matches.</summary>
        private void MarkActiveButton(string pageKey)
        {
            foreach (Control control in pnlNav.Controls)
            {
                SidebarButton button = control as SidebarButton;
                if (button != null)
                {
                    button.IsActive = button.PageKey == pageKey;
                }
            }
            btnNavSettings.IsActive = pageKey == "settings";
        }

        /// <summary>Every sidebar button calls this; its PageKey says which page to open.</summary>
        protected void NavButton_Click(object sender, EventArgs e)
        {
            SidebarButton button = sender as SidebarButton;
            if (button != null)
            {
                OpenPage(button.PageKey);
            }
        }

        private void btnNavSettings_Click(object sender, EventArgs e)
        {
            OpenPage("settings");
        }

        // ---------------- User info in the top bar ----------------

        /// <summary>Shows name, role, level and streak. Pages call it after the XP changed.</summary>
        public virtual void RefreshUserInfo()
        {
            User user = Session.CurrentUser;
            if (user == null)
            {
                return;
            }
            avatar.FullName = user.FullName;
            lblUserName.Text = user.FullName;
            pillRole.Text = user.Role;
            pillRole.PillColor = user.IsAdmin ? Theme.Accent : Theme.Success;
            lblStatusUser.Text = "Signed in as " + user.FullName + " (" + user.Username + ")";
            lblStatusRole.Text = "Role: " + user.Role;
        }

        // ---------------- Theme ----------------

        /// <summary>The toggle in the top bar switches the theme for the whole app and saves the choice.</summary>
        private void tglTheme_CheckedChanged(object sender, EventArgs e)
        {
            if (loadingTheme)
            {
                return;
            }
            Theme.SetDark(tglTheme.Checked);
            mnuDarkMode.Checked = tglTheme.Checked;
            AppSettings.DarkMode = tglTheme.Checked;
            AppSettings.Save();
            ApplyThemeEverywhere();
        }

        private void mnuDarkMode_Click(object sender, EventArgs e)
        {
            tglTheme.Checked = !tglTheme.Checked;
        }

        /// <summary>Switches light / dark from code (used by the Settings page).</summary>
        public void SetDarkMode(bool dark)
        {
            tglTheme.Checked = dark;   // the CheckedChanged handler does the rest
        }

        /// <summary>Collapses or expands the sidebar from code (used by the Settings page).</summary>
        public void SetSidebarCollapsed(bool collapse)
        {
            if (collapse != collapsed)
            {
                btnHamburger_Click(this, EventArgs.Empty);
            }
        }

        /// <summary>Re-colors the shell and the current page.</summary>
        public void ApplyThemeEverywhere()
        {
            ThemeManager.Apply(this);
            RefreshUserInfo();
            if (currentPage != null)
            {
                currentPage.OnThemeChanged();
            }
        }

        // ---------------- Sidebar collapse ----------------

        /// <summary>Hamburger button: animate the sidebar between 240 px and 72 px.</summary>
        private void btnHamburger_Click(object sender, EventArgs e)
        {
            collapsed = !collapsed;
            AppSettings.SidebarCollapsed = collapsed;
            AppSettings.Save();
            mnuCollapseSidebar.Checked = collapsed;
            sidebarAnimation.AnimateTo(collapsed ? 1f : 0f, 250);
        }

        /// <summary>One step of the width animation.</summary>
        private void SidebarAnimation_Tick(object sender, EventArgs e)
        {
            float progress = sidebarAnimation.Value;
            int expanded = DrawingHelper.Scale(this, SidebarExpandedWidth);
            int small = DrawingHelper.Scale(this, SidebarCollapsedWidth);
            pnlSidebar.Width = expanded - (int)((expanded - small) * progress);
            bool showText = progress < 0.5f;
            lblAppName.Visible = showText;
            pillShell.Visible = showText;
        }

        /// <summary>The nav buttons must always be as wide as the sidebar.</summary>
        private void pnlNav_Resize(object sender, EventArgs e)
        {
            ResizeNavButtons();
        }

        private void ResizeNavButtons()
        {
            foreach (Control control in pnlNav.Controls)
            {
                control.Width = pnlNav.ClientSize.Width;
            }
        }

        // ---------------- Search and shortcuts ----------------

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // no "ding" sound
                Search(txtSearch.Text.Trim());
            }
            else if (e.KeyCode == Keys.Escape)
            {
                txtSearch.Clear();
            }
        }

        /// <summary>
        /// Keyboard shortcuts for the whole window: Ctrl+F jumps to the search box;
        /// everything else is offered to the current page first (for example Ctrl+S on admin pages).
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F))
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
                return true;
            }
            if (currentPage != null && currentPage.HandleShortcut(keyData))
            {
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void mnuShortcuts_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Ctrl+F\tSearch lessons\n" +
                "Ctrl+S\tSave (admin pages)\n" +
                "Ctrl+T\tLight / dark theme\n" +
                "Ctrl+B\tCollapse the sidebar\n" +
                "← / →\tPrevious / next slide\n" +
                "Esc\tClose a dialog\n" +
                "F1\tThis help",
                "Keyboard shortcuts", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("LearnSharp 2.0\nLearn C# step by step.\n\nVisual Programming course project.\n" +
                "C# · .NET 10 · Windows Forms · SQLite", "About LearnSharp",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------------- Logout and auto logout ----------------

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            Logout();
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            Logout();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>Closes the shell and lets Program.cs show the login again.</summary>
        public void Logout()
        {
            ActivityLogger.Log(ActivityLogger.Logout, "");
            LoggedOut = true;
            Close();
        }

        /// <summary>
        /// SECURITY: every 15 seconds we check how long nobody touched the mouse or keyboard.
        /// After 15 minutes the user is logged out, so an unattended PC cannot be misused.
        /// </summary>
        private void tmrIdle_Tick(object sender, EventArgs e)
        {
            if (idleMonitor.IdleTime.TotalMinutes < IdleTimeoutMinutes)
            {
                return;
            }
            tmrIdle.Stop();
            ActivityLogger.Log(ActivityLogger.AutoLogout, IdleTimeoutMinutes + " minutes without activity");
            LoggedOut = true;
            MessageBox.Show("You were logged out because there was no activity for " + IdleTimeoutMinutes +
                " minutes.\nPlease sign in again.", "Session expired", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        /// <summary>Stops the idle watcher and frees the animations.</summary>
        private void ShellForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            tmrIdle.Stop();
            Application.RemoveMessageFilter(idleMonitor);
            sidebarAnimation.Dispose();
            pageAnimation.Dispose();
        }
    }
}
