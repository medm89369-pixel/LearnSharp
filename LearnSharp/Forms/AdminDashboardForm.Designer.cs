namespace LearnSharp.Forms
{
    partial class AdminDashboardForm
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
            this.cardRecent = new LearnSharp.Controls.CardPanel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.colWhen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRecentHeader = new System.Windows.Forms.Panel();
            this.lnkActivityLog = new System.Windows.Forms.LinkLabel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.cardCategories = new LearnSharp.Controls.CardPanel();
            this.chartCategories = new LearnSharp.Controls.BarChartControl();
            this.cardAttempts = new LearnSharp.Controls.CardPanel();
            this.chartAttempts = new LearnSharp.Controls.LineChartControl();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.statUsers = new LearnSharp.Controls.StatCard();
            this.statLessons = new LearnSharp.Controls.StatCard();
            this.statQuestions = new LearnSharp.Controls.StatCard();
            this.statAttempts = new LearnSharp.Controls.StatCard();
            this.statAverage = new LearnSharp.Controls.StatCard();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnReports = new LearnSharp.Controls.RoundedButton();
            this.btnLessons = new LearnSharp.Controls.RoundedButton();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlScroll.SuspendLayout();
            this.cardRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.pnlRecentHeader.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            this.cardCategories.SuspendLayout();
            this.cardAttempts.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScroll
            // 
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Controls.Add(this.cardRecent);
            this.pnlScroll.Controls.Add(this.tlpCharts);
            this.pnlScroll.Controls.Add(this.tlpStats);
            this.pnlScroll.Controls.Add(this.pnlHeader);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlScroll.Size = new System.Drawing.Size(1040, 690);
            this.pnlScroll.TabIndex = 0;
            // 
            // cardRecent
            // 
            this.cardRecent.Controls.Add(this.dgvRecent);
            this.cardRecent.Controls.Add(this.pnlRecentHeader);
            this.cardRecent.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardRecent.Location = new System.Drawing.Point(20, 518);
            this.cardRecent.Name = "cardRecent";
            this.cardRecent.Size = new System.Drawing.Size(1000, 360);
            this.cardRecent.TabIndex = 3;
            // 
            // dgvRecent
            // 
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWhen,
            this.colUser,
            this.colAction,
            this.colDetails});
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.Location = new System.Drawing.Point(22, 55);
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.Size = new System.Drawing.Size(956, 283);
            this.dgvRecent.TabIndex = 1;
            this.dgvRecent.TabStop = false;
            this.dgvRecent.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRecent_CellFormatting);
            this.dgvRecent.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvRecent_CellPainting);
            this.dgvRecent.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvRecent_DataBindingComplete);
            // 
            // colWhen
            // 
            this.colWhen.DataPropertyName = "CreatedAt";
            this.colWhen.DefaultCellStyle.Format = "dd MMM, HH:mm";
            this.colWhen.HeaderText = "When";
            this.colWhen.Name = "colWhen";
            this.colWhen.Width = 140;
            // 
            // colUser
            // 
            this.colUser.DataPropertyName = "Username";
            this.colUser.HeaderText = "User";
            this.colUser.Name = "colUser";
            this.colUser.Width = 130;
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
            // pnlRecentHeader
            // 
            this.pnlRecentHeader.Controls.Add(this.lnkActivityLog);
            this.pnlRecentHeader.Controls.Add(this.lblRecentTitle);
            this.pnlRecentHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRecentHeader.Location = new System.Drawing.Point(22, 19);
            this.pnlRecentHeader.Name = "pnlRecentHeader";
            this.pnlRecentHeader.Size = new System.Drawing.Size(956, 36);
            this.pnlRecentHeader.TabIndex = 0;
            // 
            // lnkActivityLog
            // 
            this.lnkActivityLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkActivityLog.Location = new System.Drawing.Point(756, 4);
            this.lnkActivityLog.Name = "lnkActivityLog";
            this.lnkActivityLog.Size = new System.Drawing.Size(200, 22);
            this.lnkActivityLog.TabIndex = 1;
            this.lnkActivityLog.TabStop = true;
            this.lnkActivityLog.Text = "Open activity log  →";
            this.lnkActivityLog.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lnkActivityLog.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkActivityLog_LinkClicked);
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.Location = new System.Drawing.Point(0, 2);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(110, 20);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Tag = "h3";
            this.lblRecentTitle.Text = "Recent activity";
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpCharts.Controls.Add(this.cardCategories, 0, 0);
            this.tlpCharts.Controls.Add(this.cardAttempts, 1, 0);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCharts.Location = new System.Drawing.Point(20, 218);
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCharts.Size = new System.Drawing.Size(1000, 300);
            this.tlpCharts.TabIndex = 2;
            // 
            // cardCategories
            // 
            this.cardCategories.Controls.Add(this.chartCategories);
            this.cardCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCategories.Location = new System.Drawing.Point(3, 3);
            this.cardCategories.Name = "cardCategories";
            this.cardCategories.Size = new System.Drawing.Size(444, 294);
            this.cardCategories.TabIndex = 0;
            // 
            // chartCategories
            // 
            this.chartCategories.ChartTitle = "Average score per category";
            this.chartCategories.EmptyText = "No quiz attempts yet";
            this.chartCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartCategories.Location = new System.Drawing.Point(22, 19);
            this.chartCategories.Name = "chartCategories";
            this.chartCategories.Size = new System.Drawing.Size(400, 253);
            this.chartCategories.TabIndex = 0;
            // 
            // cardAttempts
            // 
            this.cardAttempts.Controls.Add(this.chartAttempts);
            this.cardAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAttempts.Location = new System.Drawing.Point(453, 3);
            this.cardAttempts.Name = "cardAttempts";
            this.cardAttempts.Size = new System.Drawing.Size(544, 294);
            this.cardAttempts.TabIndex = 1;
            // 
            // chartAttempts
            // 
            this.chartAttempts.ChartTitle = "Quiz attempts per day (last 30 days)";
            this.chartAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartAttempts.EmptyText = "No quiz attempts in the last 30 days";
            this.chartAttempts.Location = new System.Drawing.Point(22, 19);
            this.chartAttempts.MaxValue = 0D;
            this.chartAttempts.Name = "chartAttempts";
            this.chartAttempts.Size = new System.Drawing.Size(500, 253);
            this.chartAttempts.TabIndex = 0;
            this.chartAttempts.ValueSuffix = "";
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 5;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.Controls.Add(this.statUsers, 0, 0);
            this.tlpStats.Controls.Add(this.statLessons, 1, 0);
            this.tlpStats.Controls.Add(this.statQuestions, 2, 0);
            this.tlpStats.Controls.Add(this.statAttempts, 3, 0);
            this.tlpStats.Controls.Add(this.statAverage, 4, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(20, 88);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1000, 130);
            this.tlpStats.TabIndex = 1;
            // 
            // statUsers
            // 
            this.statUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statUsers.IconGlyph = "\uE716";
            this.statUsers.Location = new System.Drawing.Point(3, 3);
            this.statUsers.Name = "statUsers";
            this.statUsers.Size = new System.Drawing.Size(194, 124);
            this.statUsers.TabIndex = 0;
            this.statUsers.Title = "Users";
            // 
            // statLessons
            // 
            this.statLessons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statLessons.IconGlyph = "\uE82D";
            this.statLessons.Location = new System.Drawing.Point(203, 3);
            this.statLessons.Name = "statLessons";
            this.statLessons.Size = new System.Drawing.Size(194, 124);
            this.statLessons.TabIndex = 1;
            this.statLessons.Title = "Lessons";
            // 
            // statQuestions
            // 
            this.statQuestions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statQuestions.IconGlyph = "\uE897";
            this.statQuestions.Location = new System.Drawing.Point(403, 3);
            this.statQuestions.Name = "statQuestions";
            this.statQuestions.Size = new System.Drawing.Size(194, 124);
            this.statQuestions.TabIndex = 2;
            this.statQuestions.Title = "Questions";
            // 
            // statAttempts
            // 
            this.statAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statAttempts.IconGlyph = "\uE73E";
            this.statAttempts.Location = new System.Drawing.Point(603, 3);
            this.statAttempts.Name = "statAttempts";
            this.statAttempts.Size = new System.Drawing.Size(194, 124);
            this.statAttempts.TabIndex = 3;
            this.statAttempts.Title = "Quiz attempts";
            // 
            // statAverage
            // 
            this.statAverage.Decimals = 1;
            this.statAverage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statAverage.IconGlyph = "\uE9D2";
            this.statAverage.Location = new System.Drawing.Point(803, 3);
            this.statAverage.Name = "statAverage";
            this.statAverage.Size = new System.Drawing.Size(194, 124);
            this.statAverage.Suffix = " %";
            this.statAverage.TabIndex = 4;
            this.statAverage.Title = "Overall average";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnReports);
            this.pnlHeader.Controls.Add(this.btnLessons);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(20, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 76);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnReports
            // 
            this.btnReports.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReports.IconGlyph = "\uE9D2";
            this.btnReports.Location = new System.Drawing.Point(850, 16);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(140, 40);
            this.btnReports.TabIndex = 1;
            this.btnReports.Text = "Reports";
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnLessons
            // 
            this.btnLessons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLessons.IconGlyph = "\uE82D";
            this.btnLessons.Location = new System.Drawing.Point(674, 16);
            this.btnLessons.Name = "btnLessons";
            this.btnLessons.Size = new System.Drawing.Size(164, 40);
            this.btnLessons.TabIndex = 0;
            this.btnLessons.Text = "Manage lessons";
            this.btnLessons.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnLessons.Click += new System.EventHandler(this.btnLessons_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(8, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(300, 19);
            this.lblSubtitle.TabIndex = 3;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Everything that happens in LearnSharp, at a glance.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(4, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 37);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Tag = "h1";
            this.lblTitle.Text = "Admin console";
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlScroll);
            this.Name = "AdminDashboardForm";
            this.PageKey = "overview";
            this.Text = "Overview";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.pnlScroll.ResumeLayout(false);
            this.cardRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.pnlRecentHeader.ResumeLayout(false);
            this.pnlRecentHeader.PerformLayout();
            this.tlpCharts.ResumeLayout(false);
            this.cardCategories.ResumeLayout(false);
            this.cardAttempts.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private LearnSharp.Controls.RoundedButton btnLessons;
        private LearnSharp.Controls.RoundedButton btnReports;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private LearnSharp.Controls.StatCard statUsers;
        private LearnSharp.Controls.StatCard statLessons;
        private LearnSharp.Controls.StatCard statQuestions;
        private LearnSharp.Controls.StatCard statAttempts;
        private LearnSharp.Controls.StatCard statAverage;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private LearnSharp.Controls.CardPanel cardCategories;
        private LearnSharp.Controls.BarChartControl chartCategories;
        private LearnSharp.Controls.CardPanel cardAttempts;
        private LearnSharp.Controls.LineChartControl chartAttempts;
        private LearnSharp.Controls.CardPanel cardRecent;
        private System.Windows.Forms.Panel pnlRecentHeader;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.LinkLabel lnkActivityLog;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetails;
    }
}
