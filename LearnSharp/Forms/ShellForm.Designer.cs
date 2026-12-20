namespace LearnSharp.Forms
{
    partial class ShellForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDarkMode = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCollapseSidebar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShortcuts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusRole = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusSpring = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusDate = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNav = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSidebarBottom = new System.Windows.Forms.Panel();
            this.btnNavLogout = new LearnSharp.Controls.SidebarButton();
            this.btnNavSettings = new LearnSharp.Controls.SidebarButton();
            this.pnlSidebarHeader = new System.Windows.Forms.Panel();
            this.pillShell = new LearnSharp.Controls.PillLabel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.logoMark = new LearnSharp.Controls.LogoMark();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.pnlLevel = new System.Windows.Forms.Panel();
            this.pbLevel = new LearnSharp.Controls.LinearProgress();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblStreak = new System.Windows.Forms.Label();
            this.txtSearch = new LearnSharp.Controls.ModernTextBox();
            this.tglTheme = new LearnSharp.Controls.ToggleSwitch();
            this.pnlUserChip = new System.Windows.Forms.Panel();
            this.pillRole = new LearnSharp.Controls.PillLabel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.avatar = new LearnSharp.Controls.AvatarCircle();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.btnHamburger = new LearnSharp.Controls.RoundedButton();
            this.pnlTopBarLine = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tmrIdle = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarBottom.SuspendLayout();
            this.pnlSidebarHeader.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlLevel.SuspendLayout();
            this.pnlUserChip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuView,
            this.mnuHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip.Size = new System.Drawing.Size(1280, 24);
            this.menuStrip.TabIndex = 0;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogout,
            this.mnuFileSeparator,
            this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "&File";
            // 
            // mnuLogout
            // 
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Size = new System.Drawing.Size(180, 22);
            this.mnuLogout.Text = "&Log out";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
            // 
            // mnuFileSeparator
            // 
            this.mnuFileSeparator.Name = "mnuFileSeparator";
            this.mnuFileSeparator.Size = new System.Drawing.Size(177, 6);
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.mnuExit.Size = new System.Drawing.Size(180, 22);
            this.mnuExit.Text = "E&xit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuView
            // 
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDarkMode,
            this.mnuCollapseSidebar});
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new System.Drawing.Size(44, 20);
            this.mnuView.Text = "&View";
            // 
            // mnuDarkMode
            // 
            this.mnuDarkMode.Name = "mnuDarkMode";
            this.mnuDarkMode.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.mnuDarkMode.Size = new System.Drawing.Size(220, 22);
            this.mnuDarkMode.Text = "&Dark mode";
            this.mnuDarkMode.Click += new System.EventHandler(this.mnuDarkMode_Click);
            // 
            // mnuCollapseSidebar
            // 
            this.mnuCollapseSidebar.Name = "mnuCollapseSidebar";
            this.mnuCollapseSidebar.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.mnuCollapseSidebar.Size = new System.Drawing.Size(220, 22);
            this.mnuCollapseSidebar.Text = "&Collapse sidebar";
            this.mnuCollapseSidebar.Click += new System.EventHandler(this.btnHamburger_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuShortcuts,
            this.mnuAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(44, 20);
            this.mnuHelp.Text = "&Help";
            // 
            // mnuShortcuts
            // 
            this.mnuShortcuts.Name = "mnuShortcuts";
            this.mnuShortcuts.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuShortcuts.Size = new System.Drawing.Size(200, 22);
            this.mnuShortcuts.Text = "&Keyboard shortcuts";
            this.mnuShortcuts.Click += new System.EventHandler(this.mnuShortcuts_Click);
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Size = new System.Drawing.Size(200, 22);
            this.mnuAbout.Text = "&About LearnSharp";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusUser,
            this.lblStatusRole,
            this.lblStatusSpring,
            this.lblStatusDate});
            this.statusStrip.Location = new System.Drawing.Point(0, 778);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1280, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 5;
            // 
            // lblStatusUser
            // 
            this.lblStatusUser.Name = "lblStatusUser";
            this.lblStatusUser.Size = new System.Drawing.Size(80, 17);
            this.lblStatusUser.Text = "User: -";
            // 
            // lblStatusRole
            // 
            this.lblStatusRole.Name = "lblStatusRole";
            this.lblStatusRole.Size = new System.Drawing.Size(60, 17);
            this.lblStatusRole.Text = "Role: -";
            // 
            // lblStatusSpring
            // 
            this.lblStatusSpring.Name = "lblStatusSpring";
            this.lblStatusSpring.Size = new System.Drawing.Size(1000, 17);
            this.lblStatusSpring.Spring = true;
            // 
            // lblStatusDate
            // 
            this.lblStatusDate.Name = "lblStatusDate";
            this.lblStatusDate.Size = new System.Drawing.Size(60, 17);
            this.lblStatusDate.Text = "Date";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.pnlNav);
            this.pnlSidebar.Controls.Add(this.pnlSidebarBottom);
            this.pnlSidebar.Controls.Add(this.pnlSidebarHeader);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 24);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(240, 754);
            this.pnlSidebar.TabIndex = 1;
            this.pnlSidebar.Tag = "sidebar";
            // 
            // pnlNav
            // 
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNav.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlNav.Location = new System.Drawing.Point(0, 72);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlNav.Size = new System.Drawing.Size(240, 570);
            this.pnlNav.TabIndex = 1;
            this.pnlNav.WrapContents = false;
            this.pnlNav.Resize += new System.EventHandler(this.pnlNav_Resize);
            // 
            // pnlSidebarBottom
            // 
            this.pnlSidebarBottom.Controls.Add(this.btnNavLogout);
            this.pnlSidebarBottom.Controls.Add(this.btnNavSettings);
            this.pnlSidebarBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarBottom.Location = new System.Drawing.Point(0, 642);
            this.pnlSidebarBottom.Name = "pnlSidebarBottom";
            this.pnlSidebarBottom.Padding = new System.Windows.Forms.Padding(0, 8, 0, 12);
            this.pnlSidebarBottom.Size = new System.Drawing.Size(240, 112);
            this.pnlSidebarBottom.TabIndex = 2;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavLogout.IconGlyph = "\uF3B1";
            this.btnNavLogout.Location = new System.Drawing.Point(0, 52);
            this.btnNavLogout.Name = "btnNavLogout";
            this.btnNavLogout.PageKey = "logout";
            this.btnNavLogout.Size = new System.Drawing.Size(240, 44);
            this.btnNavLogout.TabIndex = 1;
            this.btnNavLogout.Text = "Log out";
            this.btnNavLogout.Click += new System.EventHandler(this.btnNavLogout_Click);
            // 
            // btnNavSettings
            // 
            this.btnNavSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavSettings.IconGlyph = "\uE713";
            this.btnNavSettings.Location = new System.Drawing.Point(0, 8);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.PageKey = "settings";
            this.btnNavSettings.Size = new System.Drawing.Size(240, 44);
            this.btnNavSettings.TabIndex = 0;
            this.btnNavSettings.Text = "Settings";
            this.btnNavSettings.Click += new System.EventHandler(this.btnNavSettings_Click);
            // 
            // pnlSidebarHeader
            // 
            this.pnlSidebarHeader.Controls.Add(this.pillShell);
            this.pnlSidebarHeader.Controls.Add(this.lblAppName);
            this.pnlSidebarHeader.Controls.Add(this.logoMark);
            this.pnlSidebarHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebarHeader.Name = "pnlSidebarHeader";
            this.pnlSidebarHeader.Size = new System.Drawing.Size(240, 72);
            this.pnlSidebarHeader.TabIndex = 0;
            // 
            // pillShell
            // 
            this.pillShell.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F);
            this.pillShell.Location = new System.Drawing.Point(70, 41);
            this.pillShell.Name = "pillShell";
            this.pillShell.Size = new System.Drawing.Size(76, 20);
            this.pillShell.TabIndex = 2;
            this.pillShell.Text = "STUDENT";
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblAppName.Location = new System.Drawing.Point(66, 12);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(104, 25);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Tag = "sidebar-title";
            this.lblAppName.Text = "LearnSharp";
            // 
            // logoMark
            // 
            this.logoMark.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.logoMark.Location = new System.Drawing.Point(18, 16);
            this.logoMark.Name = "logoMark";
            this.logoMark.Size = new System.Drawing.Size(40, 40);
            this.logoMark.TabIndex = 0;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.pnlLevel);
            this.pnlTopBar.Controls.Add(this.txtSearch);
            this.pnlTopBar.Controls.Add(this.tglTheme);
            this.pnlTopBar.Controls.Add(this.pnlUserChip);
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Controls.Add(this.btnHamburger);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(240, 24);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1040, 68);
            this.pnlTopBar.TabIndex = 2;
            this.pnlTopBar.Tag = "topbar";
            // 
            // pnlLevel
            // 
            this.pnlLevel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLevel.Controls.Add(this.pbLevel);
            this.pnlLevel.Controls.Add(this.lblLevel);
            this.pnlLevel.Controls.Add(this.lblStreak);
            this.pnlLevel.Location = new System.Drawing.Point(328, 12);
            this.pnlLevel.Name = "pnlLevel";
            this.pnlLevel.Size = new System.Drawing.Size(150, 44);
            this.pnlLevel.TabIndex = 6;
            this.pnlLevel.Visible = false;
            // 
            // pbLevel
            // 
            this.pbLevel.Location = new System.Drawing.Point(2, 30);
            this.pbLevel.Maximum = 200;
            this.pbLevel.Name = "pbLevel";
            this.pbLevel.Size = new System.Drawing.Size(144, 6);
            this.pbLevel.TabIndex = 2;
            // 
            // lblLevel
            // 
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLevel.Location = new System.Drawing.Point(0, 6);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(96, 20);
            this.lblLevel.TabIndex = 0;
            this.lblLevel.Text = "Level 1";
            // 
            // lblStreak
            // 
            this.lblStreak.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblStreak.Location = new System.Drawing.Point(96, 6);
            this.lblStreak.Name = "lblStreak";
            this.lblStreak.Size = new System.Drawing.Size(52, 20);
            this.lblStreak.TabIndex = 1;
            this.lblStreak.Tag = "warning";
            this.lblStreak.Text = "🔥 0";
            this.lblStreak.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.IconGlyph = "\uE721";
            this.txtSearch.Location = new System.Drawing.Point(494, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search lessons  (Ctrl+F)";
            this.txtSearch.Size = new System.Drawing.Size(240, 40);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // tglTheme
            // 
            this.tglTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tglTheme.Location = new System.Drawing.Point(748, 20);
            this.tglTheme.Name = "tglTheme";
            this.tglTheme.Size = new System.Drawing.Size(100, 28);
            this.tglTheme.TabIndex = 2;
            this.tglTheme.Text = "Dark";
            this.toolTip.SetToolTip(this.tglTheme, "Switch between light and dark theme (Ctrl+T)");
            this.tglTheme.UseVisualStyleBackColor = true;
            this.tglTheme.CheckedChanged += new System.EventHandler(this.tglTheme_CheckedChanged);
            // 
            // pnlUserChip
            // 
            this.pnlUserChip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlUserChip.Controls.Add(this.pillRole);
            this.pnlUserChip.Controls.Add(this.lblUserName);
            this.pnlUserChip.Controls.Add(this.avatar);
            this.pnlUserChip.Location = new System.Drawing.Point(850, 10);
            this.pnlUserChip.Name = "pnlUserChip";
            this.pnlUserChip.Size = new System.Drawing.Size(182, 48);
            this.pnlUserChip.TabIndex = 5;
            // 
            // pillRole
            // 
            this.pillRole.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F);
            this.pillRole.Location = new System.Drawing.Point(50, 26);
            this.pillRole.Name = "pillRole";
            this.pillRole.Size = new System.Drawing.Size(64, 18);
            this.pillRole.TabIndex = 2;
            this.pillRole.Text = "Student";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoEllipsis = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblUserName.Location = new System.Drawing.Point(48, 4);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(132, 20);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "User name";
            // 
            // avatar
            // 
            this.avatar.Location = new System.Drawing.Point(4, 4);
            this.avatar.Name = "avatar";
            this.avatar.Size = new System.Drawing.Size(40, 40);
            this.avatar.TabIndex = 0;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBreadcrumb.Location = new System.Drawing.Point(66, 40);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.UseMnemonic = false;
            this.lblBreadcrumb.Size = new System.Drawing.Size(80, 15);
            this.lblBreadcrumb.TabIndex = 4;
            this.lblBreadcrumb.Tag = "caption";
            this.lblBreadcrumb.Text = "LearnSharp";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblPageTitle.Location = new System.Drawing.Point(62, 10);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.UseMnemonic = false;
            this.lblPageTitle.Size = new System.Drawing.Size(70, 28);
            this.lblPageTitle.TabIndex = 3;
            this.lblPageTitle.Text = "Home";
            // 
            // btnHamburger
            // 
            this.btnHamburger.CornerRadius = 8;
            this.btnHamburger.IconGlyph = "\uE700";
            this.btnHamburger.Location = new System.Drawing.Point(14, 14);
            this.btnHamburger.Name = "btnHamburger";
            this.btnHamburger.Size = new System.Drawing.Size(40, 40);
            this.btnHamburger.TabIndex = 0;
            this.toolTip.SetToolTip(this.btnHamburger, "Collapse / expand the sidebar (Ctrl+B)");
            this.btnHamburger.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnHamburger.Click += new System.EventHandler(this.btnHamburger_Click);
            // 
            // pnlTopBarLine
            // 
            this.pnlTopBarLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBarLine.Location = new System.Drawing.Point(240, 92);
            this.pnlTopBarLine.Name = "pnlTopBarLine";
            this.pnlTopBarLine.Size = new System.Drawing.Size(1040, 1);
            this.pnlTopBarLine.TabIndex = 3;
            this.pnlTopBarLine.Tag = "border";
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(240, 93);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1040, 685);
            this.pnlContent.TabIndex = 4;
            this.pnlContent.Tag = "background";
            // 
            // tmrIdle
            // 
            this.tmrIdle.Interval = 15000;
            this.tmrIdle.Tick += new System.EventHandler(this.tmrIdle_Tick);
            // 
            // ShellForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBarLine);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "ShellForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LearnSharp";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ShellForm_FormClosed);
            this.Load += new System.EventHandler(this.ShellForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarBottom.ResumeLayout(false);
            this.pnlSidebarHeader.ResumeLayout(false);
            this.pnlSidebarHeader.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlLevel.ResumeLayout(false);
            this.pnlUserChip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // "protected" (Modifiers = Protected in the Designer) so the two child shells
        // (StudentShellForm, AdminShellForm) can use and extend these controls: VISUAL INHERITANCE.
        protected System.Windows.Forms.MenuStrip menuStrip;
        protected System.Windows.Forms.ToolStripMenuItem mnuFile;
        protected System.Windows.Forms.ToolStripMenuItem mnuLogout;
        protected System.Windows.Forms.ToolStripSeparator mnuFileSeparator;
        protected System.Windows.Forms.ToolStripMenuItem mnuExit;
        protected System.Windows.Forms.ToolStripMenuItem mnuView;
        protected System.Windows.Forms.ToolStripMenuItem mnuDarkMode;
        protected System.Windows.Forms.ToolStripMenuItem mnuCollapseSidebar;
        protected System.Windows.Forms.ToolStripMenuItem mnuHelp;
        protected System.Windows.Forms.ToolStripMenuItem mnuShortcuts;
        protected System.Windows.Forms.ToolStripMenuItem mnuAbout;
        protected System.Windows.Forms.StatusStrip statusStrip;
        protected System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
        protected System.Windows.Forms.ToolStripStatusLabel lblStatusRole;
        protected System.Windows.Forms.ToolStripStatusLabel lblStatusSpring;
        protected System.Windows.Forms.ToolStripStatusLabel lblStatusDate;
        protected System.Windows.Forms.Panel pnlSidebar;
        protected System.Windows.Forms.Panel pnlSidebarHeader;
        protected LearnSharp.Controls.LogoMark logoMark;
        protected System.Windows.Forms.Label lblAppName;
        protected LearnSharp.Controls.PillLabel pillShell;
        protected System.Windows.Forms.FlowLayoutPanel pnlNav;
        protected System.Windows.Forms.Panel pnlSidebarBottom;
        protected LearnSharp.Controls.SidebarButton btnNavSettings;
        protected LearnSharp.Controls.SidebarButton btnNavLogout;
        protected System.Windows.Forms.Panel pnlTopBar;
        protected LearnSharp.Controls.RoundedButton btnHamburger;
        protected System.Windows.Forms.Label lblPageTitle;
        protected System.Windows.Forms.Label lblBreadcrumb;
        protected System.Windows.Forms.Panel pnlLevel;
        protected System.Windows.Forms.Label lblLevel;
        protected System.Windows.Forms.Label lblStreak;
        protected LearnSharp.Controls.LinearProgress pbLevel;
        protected LearnSharp.Controls.ModernTextBox txtSearch;
        protected LearnSharp.Controls.ToggleSwitch tglTheme;
        protected System.Windows.Forms.Panel pnlUserChip;
        protected LearnSharp.Controls.AvatarCircle avatar;
        protected System.Windows.Forms.Label lblUserName;
        protected LearnSharp.Controls.PillLabel pillRole;
        protected System.Windows.Forms.Panel pnlTopBarLine;
        protected System.Windows.Forms.Panel pnlContent;
        protected System.Windows.Forms.Timer tmrIdle;
        protected System.Windows.Forms.ToolTip toolTip;
    }
}
