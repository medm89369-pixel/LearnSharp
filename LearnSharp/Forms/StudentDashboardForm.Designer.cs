namespace LearnSharp.Forms
{
    partial class StudentDashboardForm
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
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlContinue = new LearnSharp.Controls.GradientPanel();
            this.btnContinue = new LearnSharp.Controls.RoundedButton();
            this.lblNextInfo = new System.Windows.Forms.Label();
            this.lblNextLesson = new System.Windows.Forms.Label();
            this.lblContinueCaption = new System.Windows.Forms.Label();
            this.cardRecent = new LearnSharp.Controls.CardPanel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.colLesson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.tlpMiddle = new System.Windows.Forms.TableLayoutPanel();
            this.cardCompletion = new LearnSharp.Controls.CardPanel();
            this.ringCompletion = new LearnSharp.Controls.CircularProgress();
            this.lblCompletionInfo = new System.Windows.Forms.Label();
            this.lblCompletionTitle = new System.Windows.Forms.Label();
            this.cardScores = new LearnSharp.Controls.CardPanel();
            this.chartScores = new LearnSharp.Controls.LineChartControl();
            this.cardCategories = new LearnSharp.Controls.CardPanel();
            this.chartCategories = new LearnSharp.Controls.BarChartControl();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.statLessons = new LearnSharp.Controls.StatCard();
            this.statAverage = new LearnSharp.Controls.StatCard();
            this.statQuizzes = new LearnSharp.Controls.StatCard();
            this.statBestCategory = new LearnSharp.Controls.StatCard();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblGreetingSub = new System.Windows.Forms.Label();
            this.lblGreeting = new System.Windows.Forms.Label();
            this.pnlScroll.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.pnlContinue.SuspendLayout();
            this.cardRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.tlpMiddle.SuspendLayout();
            this.cardCompletion.SuspendLayout();
            this.cardScores.SuspendLayout();
            this.cardCategories.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScroll
            // 
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Controls.Add(this.tlpBottom);
            this.pnlScroll.Controls.Add(this.tlpMiddle);
            this.pnlScroll.Controls.Add(this.tlpStats);
            this.pnlScroll.Controls.Add(this.pnlHeader);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlScroll.Size = new System.Drawing.Size(1040, 690);
            this.pnlScroll.TabIndex = 0;
            // 
            // tlpBottom
            // 
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpBottom.Controls.Add(this.pnlContinue, 0, 0);
            this.tlpBottom.Controls.Add(this.cardRecent, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpBottom.Location = new System.Drawing.Point(20, 518);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(1000, 250);
            this.tlpBottom.TabIndex = 3;
            // 
            // pnlContinue
            // 
            this.pnlContinue.Controls.Add(this.btnContinue);
            this.pnlContinue.Controls.Add(this.lblNextInfo);
            this.pnlContinue.Controls.Add(this.lblNextLesson);
            this.pnlContinue.Controls.Add(this.lblContinueCaption);
            this.pnlContinue.CornerRadius = 14;
            this.pnlContinue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContinue.Location = new System.Drawing.Point(6, 8);
            this.pnlContinue.Margin = new System.Windows.Forms.Padding(6, 8, 8, 8);
            this.pnlContinue.Name = "pnlContinue";
            this.pnlContinue.Size = new System.Drawing.Size(386, 234);
            this.pnlContinue.TabIndex = 0;
            // 
            // btnContinue
            // 
            this.btnContinue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnContinue.IconGlyph = "\uE768";
            this.btnContinue.Location = new System.Drawing.Point(26, 168);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(190, 44);
            this.btnContinue.TabIndex = 0;
            this.btnContinue.Text = "Continue lesson";
            this.btnContinue.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // lblNextInfo
            // 
            this.lblNextInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNextInfo.Location = new System.Drawing.Point(26, 104);
            this.lblNextInfo.Name = "lblNextInfo";
            this.lblNextInfo.Size = new System.Drawing.Size(340, 50);
            this.lblNextInfo.TabIndex = 3;
            this.lblNextInfo.Tag = "on-accent-muted";
            this.lblNextInfo.Text = "Category · Difficulty";
            // 
            // lblNextLesson
            // 
            this.lblNextLesson.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNextLesson.AutoEllipsis = true;
            this.lblNextLesson.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblNextLesson.Location = new System.Drawing.Point(22, 56);
            this.lblNextLesson.Name = "lblNextLesson";
            this.lblNextLesson.UseMnemonic = false;
            this.lblNextLesson.Size = new System.Drawing.Size(344, 40);
            this.lblNextLesson.TabIndex = 2;
            this.lblNextLesson.Tag = "on-accent";
            this.lblNextLesson.Text = "Next lesson";
            // 
            // lblContinueCaption
            // 
            this.lblContinueCaption.AutoSize = true;
            this.lblContinueCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblContinueCaption.Location = new System.Drawing.Point(26, 26);
            this.lblContinueCaption.Name = "lblContinueCaption";
            this.lblContinueCaption.Size = new System.Drawing.Size(129, 15);
            this.lblContinueCaption.TabIndex = 1;
            this.lblContinueCaption.Tag = "on-accent-muted";
            this.lblContinueCaption.Text = "CONTINUE LEARNING";
            // 
            // cardRecent
            // 
            this.cardRecent.Controls.Add(this.dgvRecent);
            this.cardRecent.Controls.Add(this.lblRecentTitle);
            this.cardRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRecent.Location = new System.Drawing.Point(403, 3);
            this.cardRecent.Name = "cardRecent";
            this.cardRecent.Size = new System.Drawing.Size(594, 244);
            this.cardRecent.TabIndex = 1;
            // 
            // dgvRecent
            // 
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLesson,
            this.colCategory,
            this.colScore,
            this.colDate});
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.Location = new System.Drawing.Point(22, 47);
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.Size = new System.Drawing.Size(550, 175);
            this.dgvRecent.TabIndex = 1;
            this.dgvRecent.TabStop = false;
            this.dgvRecent.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvRecent_CellPainting);
            this.dgvRecent.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvRecent_DataBindingComplete);
            // 
            // colLesson
            // 
            this.colLesson.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLesson.DataPropertyName = "LessonTitle";
            this.colLesson.HeaderText = "Lesson";
            this.colLesson.Name = "colLesson";
            // 
            // colCategory
            // 
            this.colCategory.DataPropertyName = "CategoryName";
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.Width = 170;
            // 
            // colScore
            // 
            this.colScore.DataPropertyName = "Percentage";
            this.colScore.HeaderText = "Score";
            this.colScore.Name = "colScore";
            this.colScore.Width = 90;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "AttemptDate";
            this.colDate.DefaultCellStyle.Format = "dd MMM, HH:mm";
            this.colDate.HeaderText = "When";
            this.colDate.Name = "colDate";
            this.colDate.Width = 140;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Location = new System.Drawing.Point(22, 19);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(550, 28);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Tag = "h3";
            this.lblRecentTitle.Text = "Recent activity";
            // 
            // tlpMiddle
            // 
            this.tlpMiddle.ColumnCount = 3;
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpMiddle.Controls.Add(this.cardCompletion, 0, 0);
            this.tlpMiddle.Controls.Add(this.cardScores, 1, 0);
            this.tlpMiddle.Controls.Add(this.cardCategories, 2, 0);
            this.tlpMiddle.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpMiddle.Location = new System.Drawing.Point(20, 218);
            this.tlpMiddle.Name = "tlpMiddle";
            this.tlpMiddle.RowCount = 1;
            this.tlpMiddle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMiddle.Size = new System.Drawing.Size(1000, 300);
            this.tlpMiddle.TabIndex = 2;
            // 
            // cardCompletion
            // 
            this.cardCompletion.Controls.Add(this.ringCompletion);
            this.cardCompletion.Controls.Add(this.lblCompletionInfo);
            this.cardCompletion.Controls.Add(this.lblCompletionTitle);
            this.cardCompletion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCompletion.Location = new System.Drawing.Point(3, 3);
            this.cardCompletion.Name = "cardCompletion";
            this.cardCompletion.Size = new System.Drawing.Size(244, 294);
            this.cardCompletion.TabIndex = 0;
            // 
            // ringCompletion
            // 
            this.ringCompletion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ringCompletion.Location = new System.Drawing.Point(22, 47);
            this.ringCompletion.Name = "ringCompletion";
            this.ringCompletion.Size = new System.Drawing.Size(200, 191);
            this.ringCompletion.SubText = "completed";
            this.ringCompletion.TabIndex = 1;
            this.ringCompletion.Thickness = 12;
            // 
            // lblCompletionInfo
            // 
            this.lblCompletionInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCompletionInfo.Location = new System.Drawing.Point(22, 238);
            this.lblCompletionInfo.Name = "lblCompletionInfo";
            this.lblCompletionInfo.Size = new System.Drawing.Size(200, 34);
            this.lblCompletionInfo.TabIndex = 2;
            this.lblCompletionInfo.Tag = "muted";
            this.lblCompletionInfo.Text = "0 of 0 lessons";
            this.lblCompletionInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCompletionTitle
            // 
            this.lblCompletionTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCompletionTitle.Location = new System.Drawing.Point(22, 19);
            this.lblCompletionTitle.Name = "lblCompletionTitle";
            this.lblCompletionTitle.Size = new System.Drawing.Size(200, 28);
            this.lblCompletionTitle.TabIndex = 0;
            this.lblCompletionTitle.Tag = "h3";
            this.lblCompletionTitle.Text = "Course completion";
            // 
            // cardScores
            // 
            this.cardScores.Controls.Add(this.chartScores);
            this.cardScores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardScores.Location = new System.Drawing.Point(253, 3);
            this.cardScores.Name = "cardScores";
            this.cardScores.Size = new System.Drawing.Size(414, 294);
            this.cardScores.TabIndex = 1;
            // 
            // chartScores
            // 
            this.chartScores.ChartTitle = "My scores over time";
            this.chartScores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartScores.EmptyText = "Take your first quiz to see your progress";
            this.chartScores.Location = new System.Drawing.Point(22, 19);
            this.chartScores.Name = "chartScores";
            this.chartScores.Size = new System.Drawing.Size(370, 253);
            this.chartScores.TabIndex = 0;
            // 
            // cardCategories
            // 
            this.cardCategories.Controls.Add(this.chartCategories);
            this.cardCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCategories.Location = new System.Drawing.Point(673, 3);
            this.cardCategories.Name = "cardCategories";
            this.cardCategories.Size = new System.Drawing.Size(324, 294);
            this.cardCategories.TabIndex = 2;
            // 
            // chartCategories
            // 
            this.chartCategories.ChartTitle = "My average per category";
            this.chartCategories.EmptyText = "Your averages appear after your first quiz";
            this.chartCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartCategories.Location = new System.Drawing.Point(22, 19);
            this.chartCategories.Name = "chartCategories";
            this.chartCategories.Size = new System.Drawing.Size(280, 253);
            this.chartCategories.TabIndex = 0;
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.statLessons, 0, 0);
            this.tlpStats.Controls.Add(this.statAverage, 1, 0);
            this.tlpStats.Controls.Add(this.statQuizzes, 2, 0);
            this.tlpStats.Controls.Add(this.statBestCategory, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(20, 88);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1000, 130);
            this.tlpStats.TabIndex = 1;
            // 
            // statLessons
            // 
            this.statLessons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statLessons.IconGlyph = "\uE82D";
            this.statLessons.Location = new System.Drawing.Point(3, 3);
            this.statLessons.Name = "statLessons";
            this.statLessons.Size = new System.Drawing.Size(244, 124);
            this.statLessons.TabIndex = 0;
            this.statLessons.Title = "Lessons completed";
            // 
            // statAverage
            // 
            this.statAverage.Decimals = 1;
            this.statAverage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statAverage.IconGlyph = "\uE9D2";
            this.statAverage.Location = new System.Drawing.Point(253, 3);
            this.statAverage.Name = "statAverage";
            this.statAverage.Size = new System.Drawing.Size(244, 124);
            this.statAverage.Suffix = " %";
            this.statAverage.TabIndex = 1;
            this.statAverage.Title = "Average score";
            // 
            // statQuizzes
            // 
            this.statQuizzes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statQuizzes.IconGlyph = "\uE73E";
            this.statQuizzes.Location = new System.Drawing.Point(503, 3);
            this.statQuizzes.Name = "statQuizzes";
            this.statQuizzes.Size = new System.Drawing.Size(244, 124);
            this.statQuizzes.TabIndex = 2;
            this.statQuizzes.Title = "Quizzes taken";
            // 
            // statBestCategory
            // 
            this.statBestCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statBestCategory.IconGlyph = "\uE7C1";
            this.statBestCategory.Location = new System.Drawing.Point(753, 3);
            this.statBestCategory.Name = "statBestCategory";
            this.statBestCategory.Size = new System.Drawing.Size(244, 124);
            this.statBestCategory.TabIndex = 3;
            this.statBestCategory.Title = "Best category";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblGreetingSub);
            this.pnlHeader.Controls.Add(this.lblGreeting);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(20, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 76);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblGreetingSub
            // 
            this.lblGreetingSub.AutoSize = true;
            this.lblGreetingSub.Location = new System.Drawing.Point(8, 46);
            this.lblGreetingSub.Name = "lblGreetingSub";
            this.lblGreetingSub.Size = new System.Drawing.Size(200, 19);
            this.lblGreetingSub.TabIndex = 1;
            this.lblGreetingSub.Tag = "muted";
            this.lblGreetingSub.Text = "Ready for today\'s lesson?";
            // 
            // lblGreeting
            // 
            this.lblGreeting.AutoSize = true;
            this.lblGreeting.Location = new System.Drawing.Point(4, 4);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(160, 37);
            this.lblGreeting.TabIndex = 0;
            this.lblGreeting.Tag = "h1";
            this.lblGreeting.Text = "Good day 👋";
            // 
            // StudentDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlScroll);
            this.Name = "StudentDashboardForm";
            this.PageKey = "home";
            this.Text = "Home";
            this.Load += new System.EventHandler(this.StudentDashboardForm_Load);
            this.pnlScroll.ResumeLayout(false);
            this.tlpBottom.ResumeLayout(false);
            this.pnlContinue.ResumeLayout(false);
            this.pnlContinue.PerformLayout();
            this.cardRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.tlpMiddle.ResumeLayout(false);
            this.cardCompletion.ResumeLayout(false);
            this.cardScores.ResumeLayout(false);
            this.cardCategories.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Label lblGreetingSub;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private LearnSharp.Controls.StatCard statLessons;
        private LearnSharp.Controls.StatCard statAverage;
        private LearnSharp.Controls.StatCard statQuizzes;
        private LearnSharp.Controls.StatCard statBestCategory;
        private System.Windows.Forms.TableLayoutPanel tlpMiddle;
        private LearnSharp.Controls.CardPanel cardCompletion;
        private System.Windows.Forms.Label lblCompletionTitle;
        private LearnSharp.Controls.CircularProgress ringCompletion;
        private System.Windows.Forms.Label lblCompletionInfo;
        private LearnSharp.Controls.CardPanel cardScores;
        private LearnSharp.Controls.LineChartControl chartScores;
        private LearnSharp.Controls.CardPanel cardCategories;
        private LearnSharp.Controls.BarChartControl chartCategories;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private LearnSharp.Controls.GradientPanel pnlContinue;
        private System.Windows.Forms.Label lblContinueCaption;
        private System.Windows.Forms.Label lblNextLesson;
        private System.Windows.Forms.Label lblNextInfo;
        private LearnSharp.Controls.RoundedButton btnContinue;
        private LearnSharp.Controls.CardPanel cardRecent;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLesson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
    }
}
