namespace LearnSharp.Forms
{
    partial class AddUserDialog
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
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.txtFullName = new LearnSharp.Controls.ModernTextBox();
            this.txtUsername = new LearnSharp.Controls.ModernTextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.txtPassword = new LearnSharp.Controls.ModernTextBox();
            this.lblPolicy = new System.Windows.Forms.Label();
            this.btnCancel = new LearnSharp.Controls.RoundedButton();
            this.btnCreate = new LearnSharp.Controls.RoundedButton();
            this.SuspendLayout();
            //
            // lblIcon
            //
            this.lblIcon.Location = new System.Drawing.Point(24, 24);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(40, 40);
            this.lblIcon.TabIndex = 7;
            this.lblIcon.Tag = "accent";
            this.lblIcon.Text = "\uE8FA";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(76, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(360, 28);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Tag = "h3";
            this.lblTitle.Text = "Add a user";
            //
            // lblSubtitle
            //
            this.lblSubtitle.Location = new System.Drawing.Point(76, 54);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(360, 40);
            this.lblSubtitle.TabIndex = 9;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Give the person their username and the temporary password. They can change it in Settings.";
            //
            // txtFullName
            //
            this.txtFullName.IconGlyph = "\uE779";
            this.txtFullName.Location = new System.Drawing.Point(24, 108);
            this.txtFullName.MaxLength = 60;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Full name";
            this.txtFullName.ShowErrorArea = true;
            this.txtFullName.Size = new System.Drawing.Size(412, 60);
            this.txtFullName.TabIndex = 0;
            //
            // txtUsername
            //
            this.txtUsername.IconGlyph = "\uE77B";
            this.txtUsername.Location = new System.Drawing.Point(24, 172);
            this.txtUsername.MaxLength = 20;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Username (3-20 letters, digits or _)";
            this.txtUsername.ShowErrorArea = true;
            this.txtUsername.Size = new System.Drawing.Size(412, 60);
            this.txtUsername.TabIndex = 1;
            //
            // lblRole
            //
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(24, 244);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(36, 19);
            this.lblRole.TabIndex = 10;
            this.lblRole.Text = "Role";
            //
            // cmbRole
            //
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(100, 241);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(180, 25);
            this.cmbRole.TabIndex = 2;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            //
            // txtPassword
            //
            this.txtPassword.IconGlyph = "\uE72E";
            this.txtPassword.IsPassword = true;
            this.txtPassword.Location = new System.Drawing.Point(24, 282);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Temporary password";
            this.txtPassword.ShowErrorArea = true;
            this.txtPassword.Size = new System.Drawing.Size(412, 60);
            this.txtPassword.TabIndex = 3;
            //
            // lblPolicy
            //
            this.lblPolicy.Location = new System.Drawing.Point(24, 344);
            this.lblPolicy.Name = "lblPolicy";
            this.lblPolicy.Size = new System.Drawing.Size(412, 22);
            this.lblPolicy.TabIndex = 11;
            this.lblPolicy.Tag = "caption";
            this.lblPolicy.Text = "Students: at least 6 characters.";
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(210, 380);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            //
            // btnCreate
            //
            this.btnCreate.IconGlyph = "\uE8FA";
            this.btnCreate.Location = new System.Drawing.Point(318, 380);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(118, 40);
            this.btnCreate.TabIndex = 4;
            this.btnCreate.Text = "Create";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            //
            // AddUserDialog
            //
            this.AcceptButton = this.btnCreate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(460, 444);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblPolicy);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblIcon);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddUserDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add user";
            this.Load += new System.EventHandler(this.AddUserDialog_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private LearnSharp.Controls.ModernTextBox txtFullName;
        private LearnSharp.Controls.ModernTextBox txtUsername;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private LearnSharp.Controls.ModernTextBox txtPassword;
        private System.Windows.Forms.Label lblPolicy;
        private LearnSharp.Controls.RoundedButton btnCancel;
        private LearnSharp.Controls.RoundedButton btnCreate;
    }
}
