namespace LearnSharp.Forms
{
    partial class LoginForm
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
            this.pnlBrand = new LearnSharp.Controls.GradientPanel();
            this.lblBrandFooter = new System.Windows.Forms.Label();
            this.lblFeature4 = new System.Windows.Forms.Label();
            this.lblFeature3 = new System.Windows.Forms.Label();
            this.lblFeature2 = new System.Windows.Forms.Label();
            this.lblFeature1 = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.logoMark = new LearnSharp.Controls.LogoMark();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlHost = new System.Windows.Forms.Panel();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lnkCreateAccount = new System.Windows.Forms.LinkLabel();
            this.lblNoAccount = new System.Windows.Forms.Label();
            this.lblLockInfo = new System.Windows.Forms.Label();
            this.btnSignIn = new LearnSharp.Controls.RoundedButton();
            this.chkRemember = new LearnSharp.Controls.ToggleSwitch();
            this.txtPassword = new LearnSharp.Controls.ModernTextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new LearnSharp.Controls.ModernTextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblWelcomeSub = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.lnkBackToLogin = new System.Windows.Forms.LinkLabel();
            this.lblHaveAccount = new System.Windows.Forms.Label();
            this.btnCreateAccount = new LearnSharp.Controls.RoundedButton();
            this.lblMatch = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new LearnSharp.Controls.ModernTextBox();
            this.lblStrength = new System.Windows.Forms.Label();
            this.pbStrength = new LearnSharp.Controls.LinearProgress();
            this.txtNewPassword = new LearnSharp.Controls.ModernTextBox();
            this.txtNewUsername = new LearnSharp.Controls.ModernTextBox();
            this.txtFullName = new LearnSharp.Controls.ModernTextBox();
            this.lblRegisterSub = new System.Windows.Forms.Label();
            this.lblRegisterTitle = new System.Windows.Forms.Label();
            this.pnlWindowBar = new System.Windows.Forms.Panel();
            this.btnMinimize = new LearnSharp.Controls.RoundedButton();
            this.btnClose = new LearnSharp.Controls.RoundedButton();
            this.pnlBrand.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlHost.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlRegister.SuspendLayout();
            this.pnlWindowBar.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBrand
            //
            this.pnlBrand.Controls.Add(this.lblBrandFooter);
            this.pnlBrand.Controls.Add(this.lblFeature4);
            this.pnlBrand.Controls.Add(this.lblFeature3);
            this.pnlBrand.Controls.Add(this.lblFeature2);
            this.pnlBrand.Controls.Add(this.lblFeature1);
            this.pnlBrand.Controls.Add(this.lblTagline);
            this.pnlBrand.Controls.Add(this.lblBrandName);
            this.pnlBrand.Controls.Add(this.logoMark);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(420, 600);
            this.pnlBrand.TabIndex = 0;
            //
            // lblBrandFooter
            //
            this.lblBrandFooter.AutoSize = true;
            this.lblBrandFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBrandFooter.Location = new System.Drawing.Point(48, 556);
            this.lblBrandFooter.Name = "lblBrandFooter";
            this.lblBrandFooter.Size = new System.Drawing.Size(232, 15);
            this.lblBrandFooter.TabIndex = 7;
            this.lblBrandFooter.Tag = "on-accent-muted";
            this.lblBrandFooter.Text = "Version 1.0.0  ·  © 2026 LearnSharp";
            //
            // lblFeature4
            //
            this.lblFeature4.AutoSize = true;
            this.lblFeature4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFeature4.Location = new System.Drawing.Point(48, 404);
            this.lblFeature4.Name = "lblFeature4";
            this.lblFeature4.Size = new System.Drawing.Size(271, 20);
            this.lblFeature4.TabIndex = 6;
            this.lblFeature4.Tag = "on-accent";
            this.lblFeature4.Text = "✓   Light and dark theme";
            //
            // lblFeature3
            //
            this.lblFeature3.AutoSize = true;
            this.lblFeature3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFeature3.Location = new System.Drawing.Point(48, 368);
            this.lblFeature3.Name = "lblFeature3";
            this.lblFeature3.Size = new System.Drawing.Size(285, 20);
            this.lblFeature3.TabIndex = 5;
            this.lblFeature3.Tag = "on-accent";
            this.lblFeature3.Text = "✓   XP, streaks and badges keep you going";
            //
            // lblFeature2
            //
            this.lblFeature2.AutoSize = true;
            this.lblFeature2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFeature2.Location = new System.Drawing.Point(48, 332);
            this.lblFeature2.Name = "lblFeature2";
            this.lblFeature2.Size = new System.Drawing.Size(275, 20);
            this.lblFeature2.TabIndex = 4;
            this.lblFeature2.Tag = "on-accent";
            this.lblFeature2.Text = "✓   Quizzes with instant feedback";
            //
            // lblFeature1
            //
            this.lblFeature1.AutoSize = true;
            this.lblFeature1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFeature1.Location = new System.Drawing.Point(48, 296);
            this.lblFeature1.Name = "lblFeature1";
            this.lblFeature1.Size = new System.Drawing.Size(262, 20);
            this.lblFeature1.TabIndex = 3;
            this.lblFeature1.Tag = "on-accent";
            this.lblFeature1.Text = "✓   10 lessons as interactive slides";
            //
            // lblTagline
            //
            this.lblTagline.AutoSize = true;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTagline.Location = new System.Drawing.Point(46, 196);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(206, 25);
            this.lblTagline.TabIndex = 2;
            this.lblTagline.Tag = "on-accent-muted";
            this.lblTagline.Text = "Learn C# step by step";
            //
            // lblBrandName
            //
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI Semibold", 30F);
            this.lblBrandName.Location = new System.Drawing.Point(40, 136);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(219, 54);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Tag = "on-accent";
            this.lblBrandName.Text = "LearnSharp";
            //
            // logoMark
            //
            this.logoMark.BackColor = System.Drawing.Color.Transparent;
            this.logoMark.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.logoMark.Location = new System.Drawing.Point(48, 60);
            this.logoMark.Name = "logoMark";
            this.logoMark.Size = new System.Drawing.Size(68, 68);
            this.logoMark.TabIndex = 0;
            //
            // pnlRight
            //
            this.pnlRight.Controls.Add(this.pnlHost);
            this.pnlRight.Controls.Add(this.pnlWindowBar);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(420, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(540, 600);
            this.pnlRight.TabIndex = 1;
            this.pnlRight.Tag = "surface";
            //
            // pnlHost
            //
            this.pnlHost.Controls.Add(this.pnlLogin);
            this.pnlHost.Controls.Add(this.pnlRegister);
            this.pnlHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHost.Location = new System.Drawing.Point(0, 40);
            this.pnlHost.Name = "pnlHost";
            this.pnlHost.Size = new System.Drawing.Size(540, 560);
            this.pnlHost.TabIndex = 0;
            //
            // pnlLogin
            //
            this.pnlLogin.Controls.Add(this.lnkCreateAccount);
            this.pnlLogin.Controls.Add(this.lblNoAccount);
            this.pnlLogin.Controls.Add(this.lblLockInfo);
            this.pnlLogin.Controls.Add(this.btnSignIn);
            this.pnlLogin.Controls.Add(this.chkRemember);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.txtUsername);
            this.pnlLogin.Controls.Add(this.lblUsername);
            this.pnlLogin.Controls.Add(this.lblWelcomeSub);
            this.pnlLogin.Controls.Add(this.lblWelcome);
            this.pnlLogin.Location = new System.Drawing.Point(0, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(540, 560);
            this.pnlLogin.TabIndex = 0;
            //
            // lnkCreateAccount
            //
            this.lnkCreateAccount.AutoSize = true;
            this.lnkCreateAccount.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lnkCreateAccount.Location = new System.Drawing.Point(273, 512);
            this.lnkCreateAccount.Name = "lnkCreateAccount";
            this.lnkCreateAccount.Size = new System.Drawing.Size(118, 19);
            this.lnkCreateAccount.TabIndex = 5;
            this.lnkCreateAccount.TabStop = true;
            this.lnkCreateAccount.Text = "Create an account";
            this.lnkCreateAccount.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCreateAccount_LinkClicked);
            //
            // lblNoAccount
            //
            this.lblNoAccount.AutoSize = true;
            this.lblNoAccount.Location = new System.Drawing.Point(120, 512);
            this.lblNoAccount.Name = "lblNoAccount";
            this.lblNoAccount.Size = new System.Drawing.Size(150, 19);
            this.lblNoAccount.TabIndex = 9;
            this.lblNoAccount.Tag = "muted";
            this.lblNoAccount.Text = "Don\'t have an account?";
            //
            // lblLockInfo
            //
            this.lblLockInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLockInfo.Location = new System.Drawing.Point(30, 478);
            this.lblLockInfo.Name = "lblLockInfo";
            this.lblLockInfo.Size = new System.Drawing.Size(480, 20);
            this.lblLockInfo.TabIndex = 10;
            this.lblLockInfo.Tag = "caption";
            this.lblLockInfo.Text = "For your security, an account is locked for 5 minutes after 5 wrong passwords.";
            this.lblLockInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnSignIn
            //
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnSignIn.IconGlyph = "\uE72A";
            this.btnSignIn.Location = new System.Drawing.Point(70, 422);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(400, 48);
            this.btnSignIn.TabIndex = 4;
            this.btnSignIn.Text = "Sign in";
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            //
            // chkRemember
            //
            this.chkRemember.Location = new System.Drawing.Point(70, 378);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.Size = new System.Drawing.Size(220, 28);
            this.chkRemember.TabIndex = 3;
            this.chkRemember.Text = "Remember my username";
            this.chkRemember.UseVisualStyleBackColor = true;
            //
            // txtPassword
            //
            this.txtPassword.IconGlyph = "\uE72E";
            this.txtPassword.IsPassword = true;
            this.txtPassword.Location = new System.Drawing.Point(70, 302);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Enter your password";
            this.txtPassword.ShowErrorArea = true;
            this.txtPassword.Size = new System.Drawing.Size(400, 62);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyUp);
            this.txtPassword.Enter += new System.EventHandler(this.txtPassword_Enter);
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblPassword.Location = new System.Drawing.Point(70, 278);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(64, 17);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Password";
            //
            // txtUsername
            //
            this.txtUsername.IconGlyph = "\uE77B";
            this.txtUsername.Location = new System.Drawing.Point(70, 206);
            this.txtUsername.MaxLength = 20;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Enter your username";
            this.txtUsername.ShowErrorArea = true;
            this.txtUsername.Size = new System.Drawing.Size(400, 62);
            this.txtUsername.TabIndex = 1;
            //
            // lblUsername
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblUsername.Location = new System.Drawing.Point(70, 182);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(68, 17);
            this.lblUsername.TabIndex = 7;
            this.lblUsername.Text = "Username";
            //
            // lblWelcomeSub
            //
            this.lblWelcomeSub.AutoSize = true;
            this.lblWelcomeSub.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcomeSub.Location = new System.Drawing.Point(70, 134);
            this.lblWelcomeSub.Name = "lblWelcomeSub";
            this.lblWelcomeSub.Size = new System.Drawing.Size(279, 20);
            this.lblWelcomeSub.TabIndex = 6;
            this.lblWelcomeSub.Tag = "muted";
            this.lblWelcomeSub.Text = "Sign in to continue your C# journey.";
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblWelcome.Location = new System.Drawing.Point(66, 86);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(240, 41);
            this.lblWelcome.TabIndex = 5;
            this.lblWelcome.Text = "Welcome back 👋";
            //
            // pnlRegister
            //
            this.pnlRegister.Controls.Add(this.lnkBackToLogin);
            this.pnlRegister.Controls.Add(this.lblHaveAccount);
            this.pnlRegister.Controls.Add(this.btnCreateAccount);
            this.pnlRegister.Controls.Add(this.lblMatch);
            this.pnlRegister.Controls.Add(this.txtConfirmPassword);
            this.pnlRegister.Controls.Add(this.lblStrength);
            this.pnlRegister.Controls.Add(this.pbStrength);
            this.pnlRegister.Controls.Add(this.txtNewPassword);
            this.pnlRegister.Controls.Add(this.txtNewUsername);
            this.pnlRegister.Controls.Add(this.txtFullName);
            this.pnlRegister.Controls.Add(this.lblRegisterSub);
            this.pnlRegister.Controls.Add(this.lblRegisterTitle);
            this.pnlRegister.Location = new System.Drawing.Point(0, 0);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Size = new System.Drawing.Size(540, 560);
            this.pnlRegister.TabIndex = 1;
            this.pnlRegister.Visible = false;
            //
            // lnkBackToLogin
            //
            this.lnkBackToLogin.AutoSize = true;
            this.lnkBackToLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lnkBackToLogin.Location = new System.Drawing.Point(292, 486);
            this.lnkBackToLogin.Name = "lnkBackToLogin";
            this.lnkBackToLogin.Size = new System.Drawing.Size(51, 19);
            this.lnkBackToLogin.TabIndex = 5;
            this.lnkBackToLogin.TabStop = true;
            this.lnkBackToLogin.Text = "Sign in";
            this.lnkBackToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBackToLogin_LinkClicked);
            //
            // lblHaveAccount
            //
            this.lblHaveAccount.AutoSize = true;
            this.lblHaveAccount.Location = new System.Drawing.Point(124, 486);
            this.lblHaveAccount.Name = "lblHaveAccount";
            this.lblHaveAccount.Size = new System.Drawing.Size(165, 19);
            this.lblHaveAccount.TabIndex = 9;
            this.lblHaveAccount.Tag = "muted";
            this.lblHaveAccount.Text = "Already have an account?";
            //
            // btnCreateAccount
            //
            this.btnCreateAccount.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnCreateAccount.IconGlyph = "\uE8FA";
            this.btnCreateAccount.Location = new System.Drawing.Point(70, 422);
            this.btnCreateAccount.Name = "btnCreateAccount";
            this.btnCreateAccount.Size = new System.Drawing.Size(400, 48);
            this.btnCreateAccount.TabIndex = 4;
            this.btnCreateAccount.Text = "Create account";
            this.btnCreateAccount.Click += new System.EventHandler(this.btnCreateAccount_Click);
            //
            // lblMatch
            //
            this.lblMatch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMatch.Location = new System.Drawing.Point(72, 390);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Size = new System.Drawing.Size(396, 20);
            this.lblMatch.TabIndex = 10;
            this.lblMatch.Tag = "caption";
            //
            // txtConfirmPassword
            //
            this.txtConfirmPassword.IconGlyph = "\uE72E";
            this.txtConfirmPassword.IsPassword = true;
            this.txtConfirmPassword.Location = new System.Drawing.Point(70, 328);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PlaceholderText = "Confirm password";
            this.txtConfirmPassword.ShowErrorArea = true;
            this.txtConfirmPassword.Size = new System.Drawing.Size(400, 60);
            this.txtConfirmPassword.TabIndex = 3;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.txtRegisterPasswords_TextChanged);
            //
            // lblStrength
            //
            this.lblStrength.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblStrength.Location = new System.Drawing.Point(372, 300);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(98, 20);
            this.lblStrength.TabIndex = 8;
            this.lblStrength.Tag = "caption";
            this.lblStrength.Text = "Strength";
            this.lblStrength.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pbStrength
            //
            this.pbStrength.Location = new System.Drawing.Point(72, 307);
            this.pbStrength.Maximum = 3;
            this.pbStrength.Name = "pbStrength";
            this.pbStrength.Size = new System.Drawing.Size(290, 6);
            this.pbStrength.TabIndex = 7;
            //
            // txtNewPassword
            //
            this.txtNewPassword.IconGlyph = "\uE72E";
            this.txtNewPassword.IsPassword = true;
            this.txtNewPassword.Location = new System.Drawing.Point(70, 240);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PlaceholderText = "Password (at least 6 characters)";
            this.txtNewPassword.ShowErrorArea = true;
            this.txtNewPassword.Size = new System.Drawing.Size(400, 60);
            this.txtNewPassword.TabIndex = 2;
            this.txtNewPassword.TextChanged += new System.EventHandler(this.txtRegisterPasswords_TextChanged);
            //
            // txtNewUsername
            //
            this.txtNewUsername.IconGlyph = "\uE77B";
            this.txtNewUsername.Location = new System.Drawing.Point(70, 176);
            this.txtNewUsername.MaxLength = 20;
            this.txtNewUsername.Name = "txtNewUsername";
            this.txtNewUsername.PlaceholderText = "Username (3-20 letters, digits or _)";
            this.txtNewUsername.ShowErrorArea = true;
            this.txtNewUsername.Size = new System.Drawing.Size(400, 60);
            this.txtNewUsername.TabIndex = 1;
            //
            // txtFullName
            //
            this.txtFullName.IconGlyph = "\uE779";
            this.txtFullName.Location = new System.Drawing.Point(70, 112);
            this.txtFullName.MaxLength = 60;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Full name";
            this.txtFullName.ShowErrorArea = true;
            this.txtFullName.Size = new System.Drawing.Size(400, 60);
            this.txtFullName.TabIndex = 0;
            //
            // lblRegisterSub
            //
            this.lblRegisterSub.AutoSize = true;
            this.lblRegisterSub.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblRegisterSub.Location = new System.Drawing.Point(70, 72);
            this.lblRegisterSub.Name = "lblRegisterSub";
            this.lblRegisterSub.Size = new System.Drawing.Size(270, 20);
            this.lblRegisterSub.TabIndex = 6;
            this.lblRegisterSub.Tag = "muted";
            this.lblRegisterSub.Text = "New accounts start as students. It\'s free!";
            //
            // lblRegisterTitle
            //
            this.lblRegisterTitle.AutoSize = true;
            this.lblRegisterTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblRegisterTitle.Location = new System.Drawing.Point(66, 24);
            this.lblRegisterTitle.Name = "lblRegisterTitle";
            this.lblRegisterTitle.Size = new System.Drawing.Size(292, 41);
            this.lblRegisterTitle.TabIndex = 5;
            this.lblRegisterTitle.Text = "Create your account";
            //
            // pnlWindowBar
            //
            this.pnlWindowBar.Controls.Add(this.btnMinimize);
            this.pnlWindowBar.Controls.Add(this.btnClose);
            this.pnlWindowBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWindowBar.Location = new System.Drawing.Point(0, 0);
            this.pnlWindowBar.Name = "pnlWindowBar";
            this.pnlWindowBar.Size = new System.Drawing.Size(540, 40);
            this.pnlWindowBar.TabIndex = 1;
            //
            // btnMinimize
            //
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.CornerRadius = 8;
            this.btnMinimize.IconGlyph = "\uE921";
            this.btnMinimize.Location = new System.Drawing.Point(452, 6);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(38, 30);
            this.btnMinimize.TabIndex = 1;
            this.btnMinimize.TabStop = false;
            this.btnMinimize.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.CornerRadius = 8;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.IconGlyph = "\uE8BB";
            this.btnClose.Location = new System.Drawing.Point(494, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(38, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.TabStop = false;
            this.btnClose.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            //
            // LoginForm
            //
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBrand);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LearnSharp";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.Shown += new System.EventHandler(this.LoginForm_Shown);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlHost.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.pnlRegister.ResumeLayout(false);
            this.pnlRegister.PerformLayout();
            this.pnlWindowBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private LearnSharp.Controls.GradientPanel pnlBrand;
        private LearnSharp.Controls.LogoMark logoMark;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblFeature1;
        private System.Windows.Forms.Label lblFeature2;
        private System.Windows.Forms.Label lblFeature3;
        private System.Windows.Forms.Label lblFeature4;
        private System.Windows.Forms.Label lblBrandFooter;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlWindowBar;
        private LearnSharp.Controls.RoundedButton btnClose;
        private LearnSharp.Controls.RoundedButton btnMinimize;
        private System.Windows.Forms.Panel pnlHost;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblWelcomeSub;
        private System.Windows.Forms.Label lblUsername;
        private LearnSharp.Controls.ModernTextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private LearnSharp.Controls.ModernTextBox txtPassword;
        private LearnSharp.Controls.ToggleSwitch chkRemember;
        private LearnSharp.Controls.RoundedButton btnSignIn;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.Label lblLockInfo;
        private System.Windows.Forms.LinkLabel lnkCreateAccount;
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.Label lblRegisterTitle;
        private System.Windows.Forms.Label lblRegisterSub;
        private LearnSharp.Controls.ModernTextBox txtFullName;
        private LearnSharp.Controls.ModernTextBox txtNewUsername;
        private LearnSharp.Controls.ModernTextBox txtNewPassword;
        private LearnSharp.Controls.LinearProgress pbStrength;
        private System.Windows.Forms.Label lblStrength;
        private LearnSharp.Controls.ModernTextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblMatch;
        private LearnSharp.Controls.RoundedButton btnCreateAccount;
        private System.Windows.Forms.Label lblHaveAccount;
        private System.Windows.Forms.LinkLabel lnkBackToLogin;
    }
}
