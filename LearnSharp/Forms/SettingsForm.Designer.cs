namespace LearnSharp.Forms
{
    partial class SettingsForm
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
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardAppearance = new LearnSharp.Controls.CardPanel();
            this.lblCollapseHint = new System.Windows.Forms.Label();
            this.tglCollapse = new LearnSharp.Controls.ToggleSwitch();
            this.lblDarkHint = new System.Windows.Forms.Label();
            this.tglDarkMode = new LearnSharp.Controls.ToggleSwitch();
            this.lblAppearanceTitle = new System.Windows.Forms.Label();
            this.cardAccount = new LearnSharp.Controls.CardPanel();
            this.lblMemberSince = new System.Windows.Forms.Label();
            this.pillRole = new LearnSharp.Controls.PillLabel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.avatar = new LearnSharp.Controls.AvatarCircle();
            this.lblAccountTitle = new System.Windows.Forms.Label();
            this.cardPassword = new LearnSharp.Controls.CardPanel();
            this.btnChangePassword = new LearnSharp.Controls.RoundedButton();
            this.txtConfirmPassword = new LearnSharp.Controls.ModernTextBox();
            this.txtNewPassword = new LearnSharp.Controls.ModernTextBox();
            this.txtOldPassword = new LearnSharp.Controls.ModernTextBox();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.cardAbout = new LearnSharp.Controls.CardPanel();
            this.lblShortcuts = new System.Windows.Forms.Label();
            this.lblAboutTitle = new System.Windows.Forms.Label();
            this.cardData = new LearnSharp.Controls.CardPanel();
            this.btnOpenFolder = new LearnSharp.Controls.RoundedButton();
            this.lblDataPath = new System.Windows.Forms.Label();
            this.lblDataHint = new System.Windows.Forms.Label();
            this.lblDataTitle = new System.Windows.Forms.Label();
            this.cardProduct = new LearnSharp.Controls.CardPanel();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.lblStack = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.logoAbout = new LearnSharp.Controls.LogoMark();
            this.lblProductTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlScroll.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.cardAppearance.SuspendLayout();
            this.cardAccount.SuspendLayout();
            this.cardPassword.SuspendLayout();
            this.cardAbout.SuspendLayout();
            this.cardData.SuspendLayout();
            this.cardProduct.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScroll
            // 
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Controls.Add(this.tlpCards);
            this.pnlScroll.Controls.Add(this.pnlHeader);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlScroll.Size = new System.Drawing.Size(1040, 690);
            this.pnlScroll.TabIndex = 0;
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 2;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCards.Controls.Add(this.cardAppearance, 0, 0);
            this.tlpCards.Controls.Add(this.cardAccount, 1, 0);
            this.tlpCards.Controls.Add(this.cardPassword, 0, 1);
            this.tlpCards.Controls.Add(this.cardAbout, 1, 1);
            this.tlpCards.Controls.Add(this.cardData, 0, 2);
            this.tlpCards.Controls.Add(this.cardProduct, 1, 2);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(20, 88);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 3;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 360F));
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tlpCards.Size = new System.Drawing.Size(1000, 820);
            this.tlpCards.TabIndex = 1;
            // 
            // cardAppearance
            // 
            this.cardAppearance.Controls.Add(this.lblCollapseHint);
            this.cardAppearance.Controls.Add(this.tglCollapse);
            this.cardAppearance.Controls.Add(this.lblDarkHint);
            this.cardAppearance.Controls.Add(this.tglDarkMode);
            this.cardAppearance.Controls.Add(this.lblAppearanceTitle);
            this.cardAppearance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAppearance.Location = new System.Drawing.Point(3, 3);
            this.cardAppearance.Name = "cardAppearance";
            this.cardAppearance.Size = new System.Drawing.Size(494, 224);
            this.cardAppearance.TabIndex = 0;
            // 
            // lblCollapseHint
            // 
            this.lblCollapseHint.AutoSize = true;
            this.lblCollapseHint.Location = new System.Drawing.Point(66, 168);
            this.lblCollapseHint.Name = "lblCollapseHint";
            this.lblCollapseHint.Size = new System.Drawing.Size(260, 19);
            this.lblCollapseHint.TabIndex = 4;
            this.lblCollapseHint.Tag = "muted";
            this.lblCollapseHint.Text = "Show only the icons (shortcut Ctrl+B).";
            // 
            // tglCollapse
            // 
            this.tglCollapse.Location = new System.Drawing.Point(24, 136);
            this.tglCollapse.Name = "tglCollapse";
            this.tglCollapse.Size = new System.Drawing.Size(300, 30);
            this.tglCollapse.TabIndex = 1;
            this.tglCollapse.Text = "Compact sidebar";
            this.tglCollapse.CheckedChanged += new System.EventHandler(this.tglCollapse_CheckedChanged);
            // 
            // lblDarkHint
            // 
            this.lblDarkHint.AutoSize = true;
            this.lblDarkHint.Location = new System.Drawing.Point(66, 94);
            this.lblDarkHint.Name = "lblDarkHint";
            this.lblDarkHint.Size = new System.Drawing.Size(300, 19);
            this.lblDarkHint.TabIndex = 2;
            this.lblDarkHint.Tag = "muted";
            this.lblDarkHint.Text = "Easier on the eyes at night (shortcut Ctrl+T).";
            // 
            // tglDarkMode
            // 
            this.tglDarkMode.Location = new System.Drawing.Point(24, 62);
            this.tglDarkMode.Name = "tglDarkMode";
            this.tglDarkMode.Size = new System.Drawing.Size(300, 30);
            this.tglDarkMode.TabIndex = 0;
            this.tglDarkMode.Text = "Dark mode";
            this.tglDarkMode.CheckedChanged += new System.EventHandler(this.tglDarkMode_CheckedChanged);
            // 
            // lblAppearanceTitle
            // 
            this.lblAppearanceTitle.AutoSize = true;
            this.lblAppearanceTitle.Location = new System.Drawing.Point(22, 20);
            this.lblAppearanceTitle.Name = "lblAppearanceTitle";
            this.lblAppearanceTitle.Size = new System.Drawing.Size(96, 20);
            this.lblAppearanceTitle.TabIndex = 0;
            this.lblAppearanceTitle.Tag = "h3";
            this.lblAppearanceTitle.Text = "Appearance";
            // 
            // cardAccount
            // 
            this.cardAccount.Controls.Add(this.lblMemberSince);
            this.cardAccount.Controls.Add(this.pillRole);
            this.cardAccount.Controls.Add(this.lblUsername);
            this.cardAccount.Controls.Add(this.lblFullName);
            this.cardAccount.Controls.Add(this.avatar);
            this.cardAccount.Controls.Add(this.lblAccountTitle);
            this.cardAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAccount.Location = new System.Drawing.Point(503, 3);
            this.cardAccount.Name = "cardAccount";
            this.cardAccount.Size = new System.Drawing.Size(494, 224);
            this.cardAccount.TabIndex = 1;
            // 
            // lblMemberSince
            // 
            this.lblMemberSince.AutoSize = true;
            this.lblMemberSince.Location = new System.Drawing.Point(24, 160);
            this.lblMemberSince.Name = "lblMemberSince";
            this.lblMemberSince.Size = new System.Drawing.Size(150, 19);
            this.lblMemberSince.TabIndex = 5;
            this.lblMemberSince.Tag = "muted";
            this.lblMemberSince.Text = "Member since";
            // 
            // pillRole
            // 
            this.pillRole.Location = new System.Drawing.Point(110, 122);
            this.pillRole.Name = "pillRole";
            this.pillRole.Size = new System.Drawing.Size(80, 24);
            this.pillRole.TabIndex = 4;
            this.pillRole.Text = "Student";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(108, 96);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(80, 19);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Tag = "muted";
            this.lblUsername.Text = "@username";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(106, 64);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(90, 25);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Tag = "h2";
            this.lblFullName.Text = "Full name";
            // 
            // avatar
            // 
            this.avatar.Location = new System.Drawing.Point(24, 64);
            this.avatar.Name = "avatar";
            this.avatar.Size = new System.Drawing.Size(68, 68);
            this.avatar.TabIndex = 1;
            // 
            // lblAccountTitle
            // 
            this.lblAccountTitle.AutoSize = true;
            this.lblAccountTitle.Location = new System.Drawing.Point(22, 20);
            this.lblAccountTitle.Name = "lblAccountTitle";
            this.lblAccountTitle.Size = new System.Drawing.Size(70, 20);
            this.lblAccountTitle.TabIndex = 0;
            this.lblAccountTitle.Tag = "h3";
            this.lblAccountTitle.Text = "My account";
            // 
            // cardPassword
            // 
            this.cardPassword.Controls.Add(this.btnChangePassword);
            this.cardPassword.Controls.Add(this.txtConfirmPassword);
            this.cardPassword.Controls.Add(this.txtNewPassword);
            this.cardPassword.Controls.Add(this.txtOldPassword);
            this.cardPassword.Controls.Add(this.lblPasswordTitle);
            this.cardPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPassword.Location = new System.Drawing.Point(3, 233);
            this.cardPassword.Name = "cardPassword";
            this.cardPassword.Size = new System.Drawing.Size(494, 354);
            this.cardPassword.TabIndex = 2;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.IconGlyph = "\uE8D7";
            this.btnChangePassword.Location = new System.Drawing.Point(24, 290);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(210, 42);
            this.btnChangePassword.TabIndex = 3;
            this.btnChangePassword.Text = "Change password";
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConfirmPassword.IconGlyph = "\uE72E";
            this.txtConfirmPassword.IsPassword = true;
            this.txtConfirmPassword.Location = new System.Drawing.Point(24, 210);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PlaceholderText = "Confirm the new password";
            this.txtConfirmPassword.ShowErrorArea = true;
            this.txtConfirmPassword.Size = new System.Drawing.Size(446, 60);
            this.txtConfirmPassword.TabIndex = 2;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewPassword.IconGlyph = "\uE72E";
            this.txtNewPassword.IsPassword = true;
            this.txtNewPassword.Location = new System.Drawing.Point(24, 136);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PlaceholderText = "New password (at least 6 characters)";
            this.txtNewPassword.ShowErrorArea = true;
            this.txtNewPassword.Size = new System.Drawing.Size(446, 60);
            this.txtNewPassword.TabIndex = 1;
            // 
            // txtOldPassword
            // 
            this.txtOldPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOldPassword.IconGlyph = "\uE8D7";
            this.txtOldPassword.IsPassword = true;
            this.txtOldPassword.Location = new System.Drawing.Point(24, 62);
            this.txtOldPassword.Name = "txtOldPassword";
            this.txtOldPassword.PlaceholderText = "Current password";
            this.txtOldPassword.ShowErrorArea = true;
            this.txtOldPassword.Size = new System.Drawing.Size(446, 60);
            this.txtOldPassword.TabIndex = 0;
            // 
            // lblPasswordTitle
            // 
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Location = new System.Drawing.Point(22, 20);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.Size = new System.Drawing.Size(130, 20);
            this.lblPasswordTitle.TabIndex = 0;
            this.lblPasswordTitle.Tag = "h3";
            this.lblPasswordTitle.Text = "Change password";
            // 
            // cardAbout
            // 
            this.cardAbout.Controls.Add(this.lblShortcuts);
            this.cardAbout.Controls.Add(this.lblAboutTitle);
            this.cardAbout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAbout.Location = new System.Drawing.Point(503, 233);
            this.cardAbout.Name = "cardAbout";
            this.cardAbout.Size = new System.Drawing.Size(494, 354);
            this.cardAbout.TabIndex = 3;
            // 
            // lblShortcuts
            // 
            this.lblShortcuts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblShortcuts.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblShortcuts.Location = new System.Drawing.Point(24, 62);
            this.lblShortcuts.Name = "lblShortcuts";
            this.lblShortcuts.Size = new System.Drawing.Size(446, 200);
            this.lblShortcuts.TabIndex = 1;
            this.lblShortcuts.Text = "Ctrl+F   Search lessons\r\nCtrl+S   Save (admin pages)\r\nCtrl+T   Light / dark theme\r\nCtrl+B   Collapse the sidebar\r\n← / →    Previous / next slide\r\nEsc      Close a dialog\r\nF1       Keyboard shortcuts";
            // 
            // lblAboutTitle
            // 
            this.lblAboutTitle.AutoSize = true;
            this.lblAboutTitle.Location = new System.Drawing.Point(22, 20);
            this.lblAboutTitle.Name = "lblAboutTitle";
            this.lblAboutTitle.Size = new System.Drawing.Size(140, 20);
            this.lblAboutTitle.TabIndex = 0;
            this.lblAboutTitle.Tag = "h3";
            this.lblAboutTitle.Text = "Keyboard shortcuts";
            // 
            // cardData
            // 
            this.cardData.Controls.Add(this.btnOpenFolder);
            this.cardData.Controls.Add(this.lblDataPath);
            this.cardData.Controls.Add(this.lblDataHint);
            this.cardData.Controls.Add(this.lblDataTitle);
            this.cardData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardData.Location = new System.Drawing.Point(3, 593);
            this.cardData.Name = "cardData";
            this.cardData.Size = new System.Drawing.Size(494, 224);
            this.cardData.TabIndex = 4;
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.IconGlyph = "\uE838";
            this.btnOpenFolder.Location = new System.Drawing.Point(24, 160);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(160, 40);
            this.btnOpenFolder.TabIndex = 3;
            this.btnOpenFolder.Text = "Open folder";
            this.btnOpenFolder.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // lblDataPath
            // 
            this.lblDataPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDataPath.AutoEllipsis = true;
            this.lblDataPath.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lblDataPath.Location = new System.Drawing.Point(24, 118);
            this.lblDataPath.Name = "lblDataPath";
            this.lblDataPath.Size = new System.Drawing.Size(446, 32);
            this.lblDataPath.TabIndex = 2;
            this.lblDataPath.Tag = "accent";
            this.lblDataPath.Text = "%LocalAppData%\\LearnSharp";
            this.lblDataPath.UseMnemonic = false;
            // 
            // lblDataHint
            // 
            this.lblDataHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDataHint.Location = new System.Drawing.Point(24, 58);
            this.lblDataHint.Name = "lblDataHint";
            this.lblDataHint.Size = new System.Drawing.Size(446, 56);
            this.lblDataHint.TabIndex = 1;
            this.lblDataHint.Tag = "muted";
            this.lblDataHint.Text = "The database (learnsharp.db) and your settings (settings.ini) are kept in your Windows profile, so they survive program updates.";
            // 
            // lblDataTitle
            // 
            this.lblDataTitle.AutoSize = true;
            this.lblDataTitle.Location = new System.Drawing.Point(22, 20);
            this.lblDataTitle.Name = "lblDataTitle";
            this.lblDataTitle.Size = new System.Drawing.Size(120, 20);
            this.lblDataTitle.TabIndex = 0;
            this.lblDataTitle.Tag = "h3";
            this.lblDataTitle.Text = "Data && storage";
            // 
            // cardProduct
            // 
            this.cardProduct.Controls.Add(this.lblCopyright);
            this.cardProduct.Controls.Add(this.lblStack);
            this.cardProduct.Controls.Add(this.lblVersion);
            this.cardProduct.Controls.Add(this.lblAppName);
            this.cardProduct.Controls.Add(this.logoAbout);
            this.cardProduct.Controls.Add(this.lblProductTitle);
            this.cardProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardProduct.Location = new System.Drawing.Point(503, 593);
            this.cardProduct.Name = "cardProduct";
            this.cardProduct.Size = new System.Drawing.Size(494, 224);
            this.cardProduct.TabIndex = 5;
            // 
            // lblCopyright
            // 
            this.lblCopyright.AutoSize = true;
            this.lblCopyright.Location = new System.Drawing.Point(24, 172);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(260, 19);
            this.lblCopyright.TabIndex = 5;
            this.lblCopyright.Tag = "caption";
            this.lblCopyright.Text = "© 2026 LearnSharp. Learn C# step by step.";
            // 
            // lblStack
            // 
            this.lblStack.AutoSize = true;
            this.lblStack.Location = new System.Drawing.Point(24, 142);
            this.lblStack.Name = "lblStack";
            this.lblStack.Size = new System.Drawing.Size(240, 19);
            this.lblStack.TabIndex = 4;
            this.lblStack.Text = ".NET 10  ·  Windows Forms  ·  SQLite";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(98, 96);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(90, 19);
            this.lblVersion.TabIndex = 3;
            this.lblVersion.Tag = "muted";
            this.lblVersion.Text = "Version 1.0.0";
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Location = new System.Drawing.Point(96, 64);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(110, 25);
            this.lblAppName.TabIndex = 2;
            this.lblAppName.Tag = "h2";
            this.lblAppName.Text = "LearnSharp";
            // 
            // logoAbout
            // 
            this.logoAbout.BackColor = System.Drawing.Color.Transparent;
            this.logoAbout.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.logoAbout.Location = new System.Drawing.Point(24, 62);
            this.logoAbout.Name = "logoAbout";
            this.logoAbout.Size = new System.Drawing.Size(56, 56);
            this.logoAbout.TabIndex = 1;
            // 
            // lblProductTitle
            // 
            this.lblProductTitle.AutoSize = true;
            this.lblProductTitle.Location = new System.Drawing.Point(22, 20);
            this.lblProductTitle.Name = "lblProductTitle";
            this.lblProductTitle.Size = new System.Drawing.Size(50, 20);
            this.lblProductTitle.TabIndex = 0;
            this.lblProductTitle.Tag = "h3";
            this.lblProductTitle.Text = "About";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(20, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 76);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(8, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(260, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Personalize the app and manage your account.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(4, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(120, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "h1";
            this.lblTitle.Text = "Settings";
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlScroll);
            this.Name = "SettingsForm";
            this.PageKey = "settings";
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.pnlScroll.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.cardAppearance.ResumeLayout(false);
            this.cardAppearance.PerformLayout();
            this.cardAccount.ResumeLayout(false);
            this.cardAccount.PerformLayout();
            this.cardPassword.ResumeLayout(false);
            this.cardPassword.PerformLayout();
            this.cardAbout.ResumeLayout(false);
            this.cardAbout.PerformLayout();
            this.cardData.ResumeLayout(false);
            this.cardData.PerformLayout();
            this.cardProduct.ResumeLayout(false);
            this.cardProduct.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private LearnSharp.Controls.CardPanel cardAppearance;
        private System.Windows.Forms.Label lblAppearanceTitle;
        private LearnSharp.Controls.ToggleSwitch tglDarkMode;
        private System.Windows.Forms.Label lblDarkHint;
        private LearnSharp.Controls.ToggleSwitch tglCollapse;
        private System.Windows.Forms.Label lblCollapseHint;
        private LearnSharp.Controls.CardPanel cardAccount;
        private System.Windows.Forms.Label lblAccountTitle;
        private LearnSharp.Controls.AvatarCircle avatar;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblUsername;
        private LearnSharp.Controls.PillLabel pillRole;
        private System.Windows.Forms.Label lblMemberSince;
        private LearnSharp.Controls.CardPanel cardPassword;
        private System.Windows.Forms.Label lblPasswordTitle;
        private LearnSharp.Controls.ModernTextBox txtOldPassword;
        private LearnSharp.Controls.ModernTextBox txtNewPassword;
        private LearnSharp.Controls.ModernTextBox txtConfirmPassword;
        private LearnSharp.Controls.RoundedButton btnChangePassword;
        private LearnSharp.Controls.CardPanel cardAbout;
        private System.Windows.Forms.Label lblAboutTitle;
        private System.Windows.Forms.Label lblShortcuts;
        private LearnSharp.Controls.CardPanel cardData;
        private System.Windows.Forms.Label lblDataTitle;
        private System.Windows.Forms.Label lblDataHint;
        private System.Windows.Forms.Label lblDataPath;
        private LearnSharp.Controls.RoundedButton btnOpenFolder;
        private LearnSharp.Controls.CardPanel cardProduct;
        private System.Windows.Forms.Label lblProductTitle;
        private LearnSharp.Controls.LogoMark logoAbout;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblStack;
        private System.Windows.Forms.Label lblCopyright;
    }
}
