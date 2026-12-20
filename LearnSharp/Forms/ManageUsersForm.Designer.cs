namespace LearnSharp.Forms
{
    partial class ManageUsersForm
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
            this.pnlPage = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.cardGrid = new LearnSharp.Controls.CardPanel();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocked = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.cardEdit = new LearnSharp.Controls.CardPanel();
            this.pnlEditFields = new System.Windows.Forms.Panel();
            this.lblRules = new System.Windows.Forms.Label();
            this.btnResetPassword = new LearnSharp.Controls.RoundedButton();
            this.txtNewPassword = new LearnSharp.Controls.ModernTextBox();
            this.lblResetHint = new System.Windows.Forms.Label();
            this.lblResetTitle = new System.Windows.Forms.Label();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.btnUnlock = new LearnSharp.Controls.RoundedButton();
            this.lblLockState = new System.Windows.Forms.Label();
            this.tglActive = new LearnSharp.Controls.ToggleSwitch();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtFullName = new LearnSharp.Controls.ModernTextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblUsernameValue = new System.Windows.Forms.Label();
            this.lblModeSub = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.cardToolbar = new LearnSharp.Controls.CardPanel();
            this.btnAddUser = new LearnSharp.Controls.RoundedButton();
            this.btnSave = new LearnSharp.Controls.RoundedButton();
            this.btnDelete = new LearnSharp.Controls.RoundedButton();
            this.btnClear = new LearnSharp.Controls.RoundedButton();
            this.txtSearch = new LearnSharp.Controls.ModernTextBox();
            this.pnlPage.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.cardEdit.SuspendLayout();
            this.pnlEditFields.SuspendLayout();
            this.cardToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPage
            // 
            this.pnlPage.Controls.Add(this.tlpMain);
            this.pnlPage.Controls.Add(this.pnlSpacer);
            this.pnlPage.Controls.Add(this.cardToolbar);
            this.pnlPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPage.Location = new System.Drawing.Point(0, 0);
            this.pnlPage.Name = "pnlPage";
            this.pnlPage.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlPage.Size = new System.Drawing.Size(1040, 690);
            this.pnlPage.TabIndex = 0;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpMain.Controls.Add(this.cardGrid, 0, 0);
            this.tlpMain.Controls.Add(this.cardEdit, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(20, 104);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1000, 566);
            this.tlpMain.TabIndex = 1;
            // 
            // cardGrid
            // 
            this.cardGrid.Controls.Add(this.dgvUsers);
            this.cardGrid.Controls.Add(this.lblEmpty);
            this.cardGrid.Controls.Add(this.lblCount);
            this.cardGrid.Controls.Add(this.lblGridTitle);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(0, 0);
            this.cardGrid.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Size = new System.Drawing.Size(574, 566);
            this.cardGrid.TabIndex = 0;
            // 
            // dgvUsers
            // 
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUsername,
            this.colFullName,
            this.colRole,
            this.colActive,
            this.colXp,
            this.colLocked,
            this.colCreated});
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.Location = new System.Drawing.Point(22, 71);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.Size = new System.Drawing.Size(530, 473);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvUsers_CellPainting);
            this.dgvUsers.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvUsers_DataBindingComplete);
            this.dgvUsers.SelectionChanged += new System.EventHandler(this.dgvUsers_SelectionChanged);
            // 
            // colUsername
            // 
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.HeaderText = "Username";
            this.colUsername.Name = "colUsername";
            this.colUsername.Width = 110;
            // 
            // colFullName
            // 
            this.colFullName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.HeaderText = "Full name";
            this.colFullName.MinimumWidth = 120;
            this.colFullName.Name = "colFullName";
            // 
            // colRole
            // 
            this.colRole.DataPropertyName = "Role";
            this.colRole.HeaderText = "Role";
            this.colRole.Name = "colRole";
            this.colRole.Width = 90;
            // 
            // colActive
            // 
            this.colActive.DataPropertyName = "IsActive";
            this.colActive.HeaderText = "Status";
            this.colActive.Name = "colActive";
            this.colActive.Width = 90;
            // 
            // colXp
            // 
            this.colXp.DataPropertyName = "Xp";
            this.colXp.HeaderText = "XP";
            this.colXp.Name = "colXp";
            this.colXp.Width = 60;
            // 
            // colLocked
            // 
            this.colLocked.DataPropertyName = "IsLocked";
            this.colLocked.HeaderText = "Login";
            this.colLocked.Name = "colLocked";
            this.colLocked.Width = 90;
            // 
            // colCreated
            // 
            this.colCreated.DataPropertyName = "CreatedAt";
            this.colCreated.DefaultCellStyle.Format = "dd MMM yyyy";
            this.colCreated.HeaderText = "Created";
            this.colCreated.Name = "colCreated";
            this.colCreated.Width = 110;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Location = new System.Drawing.Point(22, 71);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(530, 473);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Tag = "muted";
            this.lblEmpty.Text = "👤\r\nNo users match the search.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCount.Location = new System.Drawing.Point(22, 49);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(530, 22);
            this.lblCount.TabIndex = 2;
            this.lblCount.Tag = "caption";
            this.lblCount.Text = "0 users";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Location = new System.Drawing.Point(22, 19);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(530, 30);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Tag = "h3";
            this.lblGridTitle.Text = "User accounts";
            // 
            // cardEdit
            // 
            this.pnlEditFields.Controls.Add(this.lblRules);
            this.pnlEditFields.Controls.Add(this.btnResetPassword);
            this.pnlEditFields.Controls.Add(this.txtNewPassword);
            this.pnlEditFields.Controls.Add(this.lblResetHint);
            this.pnlEditFields.Controls.Add(this.lblResetTitle);
            this.pnlEditFields.Controls.Add(this.pnlLine);
            this.pnlEditFields.Controls.Add(this.btnUnlock);
            this.pnlEditFields.Controls.Add(this.lblLockState);
            this.pnlEditFields.Controls.Add(this.tglActive);
            this.pnlEditFields.Controls.Add(this.cmbRole);
            this.pnlEditFields.Controls.Add(this.lblRole);
            this.pnlEditFields.Controls.Add(this.txtFullName);
            this.pnlEditFields.Controls.Add(this.lblFullName);
            this.pnlEditFields.Controls.Add(this.lblInfo);
            this.pnlEditFields.Controls.Add(this.lblUsernameValue);
            this.pnlEditFields.Controls.Add(this.lblModeSub);
            this.pnlEditFields.Controls.Add(this.lblMode);
            this.cardEdit.Controls.Add(this.pnlEditFields);
            this.cardEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardEdit.Location = new System.Drawing.Point(586, 0);
            this.cardEdit.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.cardEdit.Name = "cardEdit";
            this.cardEdit.Size = new System.Drawing.Size(414, 566);
            this.cardEdit.TabIndex = 1;
            // 
            // pnlEditFields
            // 
            this.pnlEditFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEditFields.Location = new System.Drawing.Point(22, 19);
            this.pnlEditFields.Name = "pnlEditFields";
            this.pnlEditFields.Size = new System.Drawing.Size(370, 525);
            this.pnlEditFields.TabIndex = 0;
            // 
            // lblRules
            // 
            this.lblRules.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRules.Location = new System.Drawing.Point(0, 451);
            this.lblRules.Name = "lblRules";
            this.lblRules.Size = new System.Drawing.Size(370, 60);
            this.lblRules.TabIndex = 16;
            this.lblRules.Tag = "caption";
            this.lblRules.Text = "🛡 You cannot delete, deactivate or demote your own account, and the last active admin is always kept.";
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetPassword.IconGlyph = "\uE8D7";
            this.btnResetPassword.Location = new System.Drawing.Point(250, 381);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(120, 40);
            this.btnResetPassword.TabIndex = 6;
            this.btnResetPassword.Text = "Reset";
            this.btnResetPassword.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewPassword.IconGlyph = "\uE72E";
            this.txtNewPassword.IsPassword = true;
            this.txtNewPassword.Location = new System.Drawing.Point(0, 381);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PlaceholderText = "New password";
            this.txtNewPassword.ShowErrorArea = true;
            this.txtNewPassword.Size = new System.Drawing.Size(240, 60);
            this.txtNewPassword.TabIndex = 5;
            // 
            // lblResetHint
            // 
            this.lblResetHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResetHint.Location = new System.Drawing.Point(0, 353);
            this.lblResetHint.Name = "lblResetHint";
            this.lblResetHint.Size = new System.Drawing.Size(370, 22);
            this.lblResetHint.TabIndex = 15;
            this.lblResetHint.Tag = "caption";
            this.lblResetHint.Text = "A new password also unlocks the account.";
            // 
            // lblResetTitle
            // 
            this.lblResetTitle.AutoSize = true;
            this.lblResetTitle.Location = new System.Drawing.Point(0, 325);
            this.lblResetTitle.Name = "lblResetTitle";
            this.lblResetTitle.Size = new System.Drawing.Size(105, 19);
            this.lblResetTitle.TabIndex = 14;
            this.lblResetTitle.Tag = "h3";
            this.lblResetTitle.Text = "Reset password";
            // 
            // pnlLine
            // 
            this.pnlLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLine.Location = new System.Drawing.Point(0, 311);
            this.pnlLine.Name = "pnlLine";
            this.pnlLine.Size = new System.Drawing.Size(370, 1);
            this.pnlLine.TabIndex = 13;
            this.pnlLine.Tag = "border";
            // 
            // btnUnlock
            // 
            this.btnUnlock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUnlock.IconGlyph = "\uE785";
            this.btnUnlock.Location = new System.Drawing.Point(250, 261);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(120, 36);
            this.btnUnlock.TabIndex = 4;
            this.btnUnlock.Text = "Unlock";
            this.btnUnlock.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnUnlock.Visible = false;
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // lblLockState
            // 
            this.lblLockState.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLockState.Location = new System.Drawing.Point(0, 261);
            this.lblLockState.Name = "lblLockState";
            this.lblLockState.UseMnemonic = false;
            this.lblLockState.Size = new System.Drawing.Size(240, 40);
            this.lblLockState.TabIndex = 12;
            this.lblLockState.Tag = "muted";
            this.lblLockState.Text = "No failed logins.";
            this.lblLockState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tglActive
            // 
            this.tglActive.Location = new System.Drawing.Point(192, 219);
            this.tglActive.Name = "tglActive";
            this.tglActive.Size = new System.Drawing.Size(170, 28);
            this.tglActive.TabIndex = 3;
            this.tglActive.Text = "Active account";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(0, 221);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(170, 25);
            this.cmbRole.TabIndex = 2;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(0, 197);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(36, 19);
            this.lblRole.TabIndex = 11;
            this.lblRole.Tag = "muted";
            this.lblRole.Text = "Role";
            // 
            // txtFullName
            // 
            this.txtFullName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFullName.IconGlyph = "\uE77B";
            this.txtFullName.Location = new System.Drawing.Point(0, 149);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Full name";
            this.txtFullName.Size = new System.Drawing.Size(370, 40);
            this.txtFullName.TabIndex = 1;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(0, 125);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(71, 19);
            this.lblFullName.TabIndex = 10;
            this.lblFullName.Tag = "muted";
            this.lblFullName.Text = "Full name";
            // 
            // lblInfo
            // 
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfo.Location = new System.Drawing.Point(0, 93);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.UseMnemonic = false;
            this.lblInfo.Size = new System.Drawing.Size(370, 22);
            this.lblInfo.TabIndex = 9;
            this.lblInfo.Tag = "caption";
            this.lblInfo.Text = "-";
            // 
            // lblUsernameValue
            // 
            this.lblUsernameValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUsernameValue.AutoEllipsis = true;
            this.lblUsernameValue.Location = new System.Drawing.Point(0, 61);
            this.lblUsernameValue.Name = "lblUsernameValue";
            this.lblUsernameValue.UseMnemonic = false;
            this.lblUsernameValue.Size = new System.Drawing.Size(370, 32);
            this.lblUsernameValue.TabIndex = 8;
            this.lblUsernameValue.Tag = "h2";
            this.lblUsernameValue.Text = "-";
            // 
            // lblModeSub
            // 
            this.lblModeSub.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModeSub.Location = new System.Drawing.Point(0, 30);
            this.lblModeSub.Name = "lblModeSub";
            this.lblModeSub.UseMnemonic = false;
            this.lblModeSub.Size = new System.Drawing.Size(370, 22);
            this.lblModeSub.TabIndex = 7;
            this.lblModeSub.Tag = "caption";
            this.lblModeSub.Text = "Click a user in the list.";
            // 
            // lblMode
            // 
            this.lblMode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMode.Location = new System.Drawing.Point(0, 0);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(370, 30);
            this.lblMode.TabIndex = 0;
            this.lblMode.Tag = "h3";
            this.lblMode.Text = "Select a user";
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Location = new System.Drawing.Point(20, 96);
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Size = new System.Drawing.Size(1000, 8);
            this.pnlSpacer.TabIndex = 2;
            // 
            // cardToolbar
            // 
            this.cardToolbar.Controls.Add(this.btnAddUser);
            this.cardToolbar.Controls.Add(this.btnSave);
            this.cardToolbar.Controls.Add(this.btnDelete);
            this.cardToolbar.Controls.Add(this.btnClear);
            this.cardToolbar.Controls.Add(this.txtSearch);
            this.cardToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardToolbar.Location = new System.Drawing.Point(20, 12);
            this.cardToolbar.Name = "cardToolbar";
            this.cardToolbar.Size = new System.Drawing.Size(1000, 84);
            this.cardToolbar.TabIndex = 0;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddUser.IconGlyph = "\uE8FA";
            this.btnAddUser.Location = new System.Drawing.Point(500, 20);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(128, 40);
            this.btnAddUser.TabIndex = 4;
            this.btnAddUser.Text = "Add user";
            this.btnAddUser.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.IconGlyph = "\uE74E";
            this.btnSave.Location = new System.Drawing.Point(636, 20);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 40);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.IconGlyph = "\uE74D";
            this.btnDelete.Location = new System.Drawing.Point(754, 20);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 40);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Variant = LearnSharp.Controls.ButtonVariant.Danger;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.IconGlyph = "\uE894";
            this.btnClear.Location = new System.Drawing.Point(872, 20);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 40);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.IconGlyph = "\uE721";
            this.txtSearch.Location = new System.Drawing.Point(22, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search by name or username...";
            this.txtSearch.Size = new System.Drawing.Size(340, 40);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // ManageUsersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlPage);
            this.Name = "ManageUsersForm";
            this.PageKey = "users";
            this.Text = "Users";
            this.Load += new System.EventHandler(this.ManageUsersForm_Load);
            this.pnlPage.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.cardEdit.ResumeLayout(false);
            this.pnlEditFields.ResumeLayout(false);
            this.pnlEditFields.PerformLayout();
            this.cardToolbar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPage;
        private LearnSharp.Controls.CardPanel cardToolbar;
        private LearnSharp.Controls.ModernTextBox txtSearch;
        private LearnSharp.Controls.RoundedButton btnAddUser;
        private LearnSharp.Controls.RoundedButton btnSave;
        private LearnSharp.Controls.RoundedButton btnDelete;
        private LearnSharp.Controls.RoundedButton btnClear;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private LearnSharp.Controls.CardPanel cardGrid;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colXp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocked;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreated;
        private LearnSharp.Controls.CardPanel cardEdit;
        private System.Windows.Forms.Panel pnlEditFields;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblModeSub;
        private System.Windows.Forms.Label lblUsernameValue;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblFullName;
        private LearnSharp.Controls.ModernTextBox txtFullName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private LearnSharp.Controls.ToggleSwitch tglActive;
        private System.Windows.Forms.Label lblLockState;
        private LearnSharp.Controls.RoundedButton btnUnlock;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.Label lblResetTitle;
        private System.Windows.Forms.Label lblResetHint;
        private LearnSharp.Controls.ModernTextBox txtNewPassword;
        private LearnSharp.Controls.RoundedButton btnResetPassword;
        private System.Windows.Forms.Label lblRules;
    }
}
