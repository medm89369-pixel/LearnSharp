namespace LearnSharp.Forms
{
    partial class ActivityLogForm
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
            this.cardGrid = new LearnSharp.Controls.CardPanel();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.colWhen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.cardFilter = new LearnSharp.Controls.CardPanel();
            this.btnReset = new LearnSharp.Controls.RoundedButton();
            this.btnApply = new LearnSharp.Controls.RoundedButton();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.cmbAction = new System.Windows.Forms.ComboBox();
            this.cmbUser = new System.Windows.Forms.ComboBox();
            this.lblToCaption = new System.Windows.Forms.Label();
            this.lblFromCaption = new System.Windows.Forms.Label();
            this.lblActionCaption = new System.Windows.Forms.Label();
            this.lblUserCaption = new System.Windows.Forms.Label();
            this.pnlPage.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.cardFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPage
            // 
            this.pnlPage.Controls.Add(this.cardGrid);
            this.pnlPage.Controls.Add(this.pnlSpacer);
            this.pnlPage.Controls.Add(this.cardFilter);
            this.pnlPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPage.Location = new System.Drawing.Point(0, 0);
            this.pnlPage.Name = "pnlPage";
            this.pnlPage.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlPage.Size = new System.Drawing.Size(1040, 690);
            this.pnlPage.TabIndex = 0;
            // 
            // cardGrid
            // 
            this.cardGrid.Controls.Add(this.dgvLog);
            this.cardGrid.Controls.Add(this.lblEmpty);
            this.cardGrid.Controls.Add(this.lblCount);
            this.cardGrid.Controls.Add(this.lblGridTitle);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(20, 120);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Size = new System.Drawing.Size(1000, 550);
            this.cardGrid.TabIndex = 1;
            // 
            // dgvLog
            // 
            this.dgvLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWhen,
            this.colUser,
            this.colAction,
            this.colDetails});
            this.dgvLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLog.Location = new System.Drawing.Point(22, 71);
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.Size = new System.Drawing.Size(956, 457);
            this.dgvLog.TabIndex = 0;
            this.dgvLog.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLog_CellFormatting);
            this.dgvLog.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvLog_CellPainting);
            // 
            // colWhen
            // 
            this.colWhen.DataPropertyName = "CreatedAt";
            this.colWhen.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm:ss";
            this.colWhen.HeaderText = "When";
            this.colWhen.Name = "colWhen";
            this.colWhen.Width = 215;
            // 
            // colUser
            // 
            this.colUser.DataPropertyName = "Username";
            this.colUser.HeaderText = "User";
            this.colUser.Name = "colUser";
            this.colUser.Width = 140;
            // 
            // colAction
            // 
            this.colAction.DataPropertyName = "Action";
            this.colAction.HeaderText = "Action";
            this.colAction.Name = "colAction";
            this.colAction.Width = 170;
            // 
            // colDetails
            // 
            this.colDetails.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDetails.DataPropertyName = "Details";
            this.colDetails.HeaderText = "Details";
            this.colDetails.Name = "colDetails";
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Location = new System.Drawing.Point(22, 71);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(956, 457);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Tag = "muted";
            this.lblEmpty.Text = "📋\r\nNo activity matches these filters.\r\nTry another user, action or date range.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCount.Location = new System.Drawing.Point(22, 49);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(956, 22);
            this.lblCount.TabIndex = 2;
            this.lblCount.Tag = "caption";
            this.lblCount.Text = "0 entries";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Location = new System.Drawing.Point(22, 19);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(956, 30);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Tag = "h3";
            this.lblGridTitle.Text = "Who did what, and when";
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Location = new System.Drawing.Point(20, 112);
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Size = new System.Drawing.Size(1000, 8);
            this.pnlSpacer.TabIndex = 2;
            // 
            // cardFilter
            // 
            this.cardFilter.Controls.Add(this.btnReset);
            this.cardFilter.Controls.Add(this.btnApply);
            this.cardFilter.Controls.Add(this.dtpTo);
            this.cardFilter.Controls.Add(this.dtpFrom);
            this.cardFilter.Controls.Add(this.cmbAction);
            this.cardFilter.Controls.Add(this.cmbUser);
            this.cardFilter.Controls.Add(this.lblToCaption);
            this.cardFilter.Controls.Add(this.lblFromCaption);
            this.cardFilter.Controls.Add(this.lblActionCaption);
            this.cardFilter.Controls.Add(this.lblUserCaption);
            this.cardFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardFilter.Location = new System.Drawing.Point(20, 12);
            this.cardFilter.Name = "cardFilter";
            this.cardFilter.Size = new System.Drawing.Size(1000, 100);
            this.cardFilter.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.IconGlyph = "\uE72C";
            this.btnReset.Location = new System.Drawing.Point(818, 34);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(140, 40);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Last 30 days";
            this.btnReset.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnApply
            // 
            this.btnApply.IconGlyph = "\uE721";
            this.btnApply.Location = new System.Drawing.Point(700, 34);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(110, 40);
            this.btnApply.TabIndex = 4;
            this.btnApply.Text = "Apply";
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(552, 42);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(130, 25);
            this.dtpTo.TabIndex = 3;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(408, 42);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpFrom.TabIndex = 2;
            // 
            // cmbAction
            // 
            this.cmbAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAction.FormattingEnabled = true;
            this.cmbAction.Location = new System.Drawing.Point(214, 42);
            this.cmbAction.Name = "cmbAction";
            this.cmbAction.Size = new System.Drawing.Size(180, 25);
            this.cmbAction.TabIndex = 1;
            // 
            // cmbUser
            // 
            this.cmbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUser.FormattingEnabled = true;
            this.cmbUser.Location = new System.Drawing.Point(22, 42);
            this.cmbUser.Name = "cmbUser";
            this.cmbUser.Size = new System.Drawing.Size(180, 25);
            this.cmbUser.TabIndex = 0;
            // 
            // lblToCaption
            // 
            this.lblToCaption.AutoSize = true;
            this.lblToCaption.Location = new System.Drawing.Point(552, 18);
            this.lblToCaption.Name = "lblToCaption";
            this.lblToCaption.Size = new System.Drawing.Size(23, 19);
            this.lblToCaption.TabIndex = 9;
            this.lblToCaption.Tag = "muted";
            this.lblToCaption.Text = "To";
            // 
            // lblFromCaption
            // 
            this.lblFromCaption.AutoSize = true;
            this.lblFromCaption.Location = new System.Drawing.Point(408, 18);
            this.lblFromCaption.Name = "lblFromCaption";
            this.lblFromCaption.Size = new System.Drawing.Size(41, 19);
            this.lblFromCaption.TabIndex = 8;
            this.lblFromCaption.Tag = "muted";
            this.lblFromCaption.Text = "From";
            // 
            // lblActionCaption
            // 
            this.lblActionCaption.AutoSize = true;
            this.lblActionCaption.Location = new System.Drawing.Point(214, 18);
            this.lblActionCaption.Name = "lblActionCaption";
            this.lblActionCaption.Size = new System.Drawing.Size(48, 19);
            this.lblActionCaption.TabIndex = 7;
            this.lblActionCaption.Tag = "muted";
            this.lblActionCaption.Text = "Action";
            // 
            // lblUserCaption
            // 
            this.lblUserCaption.AutoSize = true;
            this.lblUserCaption.Location = new System.Drawing.Point(22, 18);
            this.lblUserCaption.Name = "lblUserCaption";
            this.lblUserCaption.Size = new System.Drawing.Size(37, 19);
            this.lblUserCaption.TabIndex = 6;
            this.lblUserCaption.Tag = "muted";
            this.lblUserCaption.Text = "User";
            // 
            // ActivityLogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlPage);
            this.Name = "ActivityLogForm";
            this.PageKey = "activity";
            this.Text = "Activity Log";
            this.Load += new System.EventHandler(this.ActivityLogForm_Load);
            this.pnlPage.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.cardFilter.ResumeLayout(false);
            this.cardFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPage;
        private LearnSharp.Controls.CardPanel cardFilter;
        private System.Windows.Forms.Label lblUserCaption;
        private System.Windows.Forms.Label lblActionCaption;
        private System.Windows.Forms.Label lblFromCaption;
        private System.Windows.Forms.Label lblToCaption;
        private System.Windows.Forms.ComboBox cmbUser;
        private System.Windows.Forms.ComboBox cmbAction;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private LearnSharp.Controls.RoundedButton btnApply;
        private LearnSharp.Controls.RoundedButton btnReset;
        private System.Windows.Forms.Panel pnlSpacer;
        private LearnSharp.Controls.CardPanel cardGrid;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetails;
    }
}
