namespace LearnSharp.Forms
{
    partial class FirstRunSetupForm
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
            this.lblStep3 = new System.Windows.Forms.Label();
            this.lblStep2 = new System.Windows.Forms.Label();
            this.lblStep1 = new System.Windows.Forms.Label();
            this.lblStepsTitle = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.logoMark = new LearnSharp.Controls.LogoMark();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblSecurityNote = new System.Windows.Forms.Label();
            this.btnCreateAdmin = new LearnSharp.Controls.RoundedButton();
            this.lblMatch = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new LearnSharp.Controls.ModernTextBox();
            this.lblStrength = new System.Windows.Forms.Label();
            this.pbStrength = new LearnSharp.Controls.LinearProgress();
            this.txtPassword = new LearnSharp.Controls.ModernTextBox();
            this.txtUsername = new LearnSharp.Controls.ModernTextBox();
            this.txtFullName = new LearnSharp.Controls.ModernTextBox();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlWindowBar = new System.Windows.Forms.Panel();
            this.btnMinimize = new LearnSharp.Controls.RoundedButton();
            this.btnClose = new LearnSharp.Controls.RoundedButton();
            this.pnlBrand.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.pnlWindowBar.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBrand
            //
            this.pnlBrand.Controls.Add(this.lblBrandFooter);
            this.pnlBrand.Controls.Add(this.lblStep3);
            this.pnlBrand.Controls.Add(this.lblStep2);
            this.pnlBrand.Controls.Add(this.lblStep1);
            this.pnlBrand.Controls.Add(this.lblStepsTitle);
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
            this.lblBrandFooter.Size = new System.Drawing.Size(200, 15);
            this.lblBrandFooter.TabIndex = 7;
            this.lblBrandFooter.Tag = "on-accent-muted";
            this.lblBrandFooter.Text = "Version 1.0.0  ·  © 2026 LearnSharp";
            //
            // lblStep3
            //
            this.lblStep3.AutoSize = true;
            this.lblStep3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStep3.Location = new System.Drawing.Point(48, 392);
            this.lblStep3.Name = "lblStep3";
            this.lblStep3.Size = new System.Drawing.Size(290, 20);
            this.lblStep3.TabIndex = 6;
            this.lblStep3.Tag = "on-accent";
            this.lblStep3.Text = "3   Students create their own accounts";
            //
            // lblStep2
            //
            this.lblStep2.AutoSize = true;
            this.lblStep2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStep2.Location = new System.Drawing.Point(48, 356);
            this.lblStep2.Name = "lblStep2";
            this.lblStep2.Size = new System.Drawing.Size(290, 20);
            this.lblStep2.TabIndex = 5;
            this.lblStep2.Tag = "on-accent";
            this.lblStep2.Text = "2   Sign in to the Admin Console";
            //
            // lblStep1
            //
            this.lblStep1.AutoSize = true;
            this.lblStep1.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblStep1.Location = new System.Drawing.Point(48, 320);
            this.lblStep1.Name = "lblStep1";
            this.lblStep1.Size = new System.Drawing.Size(290, 20);
            this.lblStep1.TabIndex = 4;
            this.lblStep1.Tag = "on-accent";
            this.lblStep1.Text = "1   Create the administrator account";
            //
            // lblStepsTitle
            //
            this.lblStepsTitle.AutoSize = true;
            this.lblStepsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblStepsTitle.Location = new System.Drawing.Point(48, 286);
            this.lblStepsTitle.Name = "lblStepsTitle";
            this.lblStepsTitle.Size = new System.Drawing.Size(120, 15);
            this.lblStepsTitle.TabIndex = 3;
            this.lblStepsTitle.Tag = "on-accent-muted";
            this.lblStepsTitle.Text = "GETTING STARTED";
            //
            // lblTagline
            //
            this.lblTagline.AutoSize = true;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTagline.Location = new System.Drawing.Point(46, 196);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(260, 25);
            this.lblTagline.TabIndex = 2;
            this.lblTagline.Tag = "on-accent-muted";
            this.lblTagline.Text = "Let\'s set up your workspace";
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
            this.pnlRight.Controls.Add(this.pnlForm);
            this.pnlRight.Controls.Add(this.pnlWindowBar);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(420, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(540, 600);
            this.pnlRight.TabIndex = 1;
            this.pnlRight.Tag = "surface";
            //
            // pnlForm
            //
            this.pnlForm.Controls.Add(this.lblSecurityNote);
            this.pnlForm.Controls.Add(this.btnCreateAdmin);
            this.pnlForm.Controls.Add(this.lblMatch);
            this.pnlForm.Controls.Add(this.txtConfirmPassword);
            this.pnlForm.Controls.Add(this.lblStrength);
            this.pnlForm.Controls.Add(this.pbStrength);
            this.pnlForm.Controls.Add(this.txtPassword);
            this.pnlForm.Controls.Add(this.txtUsername);
            this.pnlForm.Controls.Add(this.txtFullName);
            this.pnlForm.Controls.Add(this.lblSubtitle);
            this.pnlForm.Controls.Add(this.lblTitle);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlForm.Location = new System.Drawing.Point(0, 40);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(540, 560);
            this.pnlForm.TabIndex = 0;
            //
            // lblSecurityNote
            //
            this.lblSecurityNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSecurityNote.Location = new System.Drawing.Point(70, 484);
            this.lblSecurityNote.Name = "lblSecurityNote";
            this.lblSecurityNote.Size = new System.Drawing.Size(400, 40);
            this.lblSecurityNote.TabIndex = 10;
            this.lblSecurityNote.Tag = "caption";
            this.lblSecurityNote.Text = "🛡  LearnSharp has no default password. Only you know this one, so keep it safe.";
            this.lblSecurityNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnCreateAdmin
            //
            this.btnCreateAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnCreateAdmin.IconGlyph = "\uE8FA";
            this.btnCreateAdmin.Location = new System.Drawing.Point(70, 426);
            this.btnCreateAdmin.Name = "btnCreateAdmin";
            this.btnCreateAdmin.Size = new System.Drawing.Size(400, 48);
            this.btnCreateAdmin.TabIndex = 4;
            this.btnCreateAdmin.Text = "Create administrator";
            this.btnCreateAdmin.Click += new System.EventHandler(this.btnCreateAdmin_Click);
            //
            // lblMatch
            //
            this.lblMatch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMatch.Location = new System.Drawing.Point(72, 394);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Size = new System.Drawing.Size(396, 20);
            this.lblMatch.TabIndex = 9;
            this.lblMatch.Tag = "caption";
            //
            // txtConfirmPassword
            //
            this.txtConfirmPassword.IconGlyph = "\uE72E";
            this.txtConfirmPassword.IsPassword = true;
            this.txtConfirmPassword.Location = new System.Drawing.Point(70, 332);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PlaceholderText = "Confirm password";
            this.txtConfirmPassword.ShowErrorArea = true;
            this.txtConfirmPassword.Size = new System.Drawing.Size(400, 60);
            this.txtConfirmPassword.TabIndex = 3;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.txtPasswords_TextChanged);
            //
            // lblStrength
            //
            this.lblStrength.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblStrength.Location = new System.Drawing.Point(372, 304);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(98, 20);
            this.lblStrength.TabIndex = 8;
            this.lblStrength.Tag = "caption";
            this.lblStrength.Text = "Strength";
            this.lblStrength.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pbStrength
            //
            this.pbStrength.Location = new System.Drawing.Point(72, 311);
            this.pbStrength.Maximum = 3;
            this.pbStrength.Name = "pbStrength";
            this.pbStrength.Size = new System.Drawing.Size(290, 6);
            this.pbStrength.TabIndex = 7;
            //
            // txtPassword
            //
            this.txtPassword.IconGlyph = "\uE72E";
            this.txtPassword.IsPassword = true;
            this.txtPassword.Location = new System.Drawing.Point(70, 244);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Password (8+ characters, a letter and a digit)";
            this.txtPassword.ShowErrorArea = true;
            this.txtPassword.Size = new System.Drawing.Size(400, 60);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPasswords_TextChanged);
            //
            // txtUsername
            //
            this.txtUsername.IconGlyph = "\uE77B";
            this.txtUsername.Location = new System.Drawing.Point(70, 180);
            this.txtUsername.MaxLength = 20;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Username (3-20 letters, digits or _)";
            this.txtUsername.ShowErrorArea = true;
            this.txtUsername.Size = new System.Drawing.Size(400, 60);
            this.txtUsername.TabIndex = 1;
            //
            // txtFullName
            //
            this.txtFullName.IconGlyph = "\uE779";
            this.txtFullName.Location = new System.Drawing.Point(70, 116);
            this.txtFullName.MaxLength = 60;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Full name";
            this.txtFullName.ShowErrorArea = true;
            this.txtFullName.Size = new System.Drawing.Size(400, 60);
            this.txtFullName.TabIndex = 0;
            //
            // lblSubtitle
            //
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.Location = new System.Drawing.Point(70, 68);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(400, 40);
            this.lblSubtitle.TabIndex = 6;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Create the administrator account. You will use it to manage lessons, questions and users.";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTitle.Location = new System.Drawing.Point(66, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(330, 41);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Welcome to LearnSharp";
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
            // FirstRunSetupForm
            //
            this.AcceptButton = this.btnCreateAdmin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBrand);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "FirstRunSetupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LearnSharp — Setup";
            this.Load += new System.EventHandler(this.FirstRunSetupForm_Load);
            this.Shown += new System.EventHandler(this.FirstRunSetupForm_Shown);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlWindowBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private LearnSharp.Controls.GradientPanel pnlBrand;
        private LearnSharp.Controls.LogoMark logoMark;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblStepsTitle;
        private System.Windows.Forms.Label lblStep1;
        private System.Windows.Forms.Label lblStep2;
        private System.Windows.Forms.Label lblStep3;
        private System.Windows.Forms.Label lblBrandFooter;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlWindowBar;
        private LearnSharp.Controls.RoundedButton btnClose;
        private LearnSharp.Controls.RoundedButton btnMinimize;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private LearnSharp.Controls.ModernTextBox txtFullName;
        private LearnSharp.Controls.ModernTextBox txtUsername;
        private LearnSharp.Controls.ModernTextBox txtPassword;
        private LearnSharp.Controls.LinearProgress pbStrength;
        private System.Windows.Forms.Label lblStrength;
        private LearnSharp.Controls.ModernTextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblMatch;
        private LearnSharp.Controls.RoundedButton btnCreateAdmin;
        private System.Windows.Forms.Label lblSecurityNote;
    }
}
