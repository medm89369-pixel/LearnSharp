namespace LearnSharp.Forms
{
    partial class ReportsForm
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
            this.tlpTables = new System.Windows.Forms.TableLayoutPanel();
            this.cardTopStudents = new LearnSharp.Controls.CardPanel();
            this.dgvTopStudents = new System.Windows.Forms.DataGridView();
            this.colRank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStudent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttempts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAverage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTopStudentsTitle = new System.Windows.Forms.Label();
            this.cardHardest = new LearnSharp.Controls.CardPanel();
            this.dgvHardest = new System.Windows.Forms.DataGridView();
            this.colLesson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLessonAttempts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLessonAverage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHardestTitle = new System.Windows.Forms.Label();
            this.tlpDonuts = new System.Windows.Forms.TableLayoutPanel();
            this.cardPassFail = new LearnSharp.Controls.CardPanel();
            this.chartPassFail = new LearnSharp.Controls.DonutChartControl();
            this.cardRoles = new LearnSharp.Controls.CardPanel();
            this.chartRoles = new LearnSharp.Controls.DonutChartControl();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.cardCategories = new LearnSharp.Controls.CardPanel();
            this.chartCategories = new LearnSharp.Controls.BarChartControl();
            this.cardAttempts = new LearnSharp.Controls.CardPanel();
            this.chartAttempts = new LearnSharp.Controls.LineChartControl();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.statUsers = new LearnSharp.Controls.StatCard();
            this.statLessons = new LearnSharp.Controls.StatCard();
            this.statAttempts = new LearnSharp.Controls.StatCard();
            this.statAverage = new LearnSharp.Controls.StatCard();
            this.cardFilters = new LearnSharp.Controls.CardPanel();
            this.lblRange = new System.Windows.Forms.Label();
            this.btnRefresh = new LearnSharp.Controls.RoundedButton();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnPrint = new LearnSharp.Controls.RoundedButton();
            this.btnExportExcel = new LearnSharp.Controls.RoundedButton();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.pnlScroll.SuspendLayout();
            this.tlpTables.SuspendLayout();
            this.cardTopStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopStudents)).BeginInit();
            this.cardHardest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHardest)).BeginInit();
            this.tlpDonuts.SuspendLayout();
            this.cardPassFail.SuspendLayout();
            this.cardRoles.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            this.cardCategories.SuspendLayout();
            this.cardAttempts.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.cardFilters.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScroll
            // 
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Controls.Add(this.tlpTables);
            this.pnlScroll.Controls.Add(this.tlpDonuts);
            this.pnlScroll.Controls.Add(this.tlpCharts);
            this.pnlScroll.Controls.Add(this.tlpStats);
            this.pnlScroll.Controls.Add(this.cardFilters);
            this.pnlScroll.Controls.Add(this.pnlHeader);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlScroll.Size = new System.Drawing.Size(1040, 690);
            this.pnlScroll.TabIndex = 0;
            // 
            // tlpTables
            // 
            this.tlpTables.ColumnCount = 2;
            this.tlpTables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpTables.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpTables.Controls.Add(this.cardTopStudents, 0, 0);
            this.tlpTables.Controls.Add(this.cardHardest, 1, 0);
            this.tlpTables.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTables.Location = new System.Drawing.Point(20, 878);
            this.tlpTables.Name = "tlpTables";
            this.tlpTables.RowCount = 1;
            this.tlpTables.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTables.Size = new System.Drawing.Size(1000, 400);
            this.tlpTables.TabIndex = 5;
            // 
            // cardTopStudents
            // 
            this.cardTopStudents.Controls.Add(this.dgvTopStudents);
            this.cardTopStudents.Controls.Add(this.lblTopStudentsTitle);
            this.cardTopStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTopStudents.Location = new System.Drawing.Point(3, 3);
            this.cardTopStudents.Name = "cardTopStudents";
            this.cardTopStudents.Size = new System.Drawing.Size(544, 394);
            this.cardTopStudents.TabIndex = 0;
            // 
            // dgvTopStudents
            // 
            this.dgvTopStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRank,
            this.colStudent,
            this.colUsername,
            this.colAttempts,
            this.colAverage});
            this.dgvTopStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopStudents.Location = new System.Drawing.Point(22, 47);
            this.dgvTopStudents.Name = "dgvTopStudents";
            this.dgvTopStudents.Size = new System.Drawing.Size(500, 325);
            this.dgvTopStudents.TabIndex = 1;
            this.dgvTopStudents.TabStop = false;
            this.dgvTopStudents.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvTopStudents_CellPainting);
            this.dgvTopStudents.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // colRank
            // 
            this.colRank.DataPropertyName = "Rank";
            this.colRank.HeaderText = "Rank";
            this.colRank.Name = "colRank";
            this.colRank.Width = 70;
            // 
            // colStudent
            // 
            this.colStudent.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colStudent.DataPropertyName = "Student";
            this.colStudent.HeaderText = "Student";
            this.colStudent.Name = "colStudent";
            // 
            // colUsername
            // 
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.HeaderText = "Username";
            this.colUsername.Name = "colUsername";
            this.colUsername.Width = 100;
            // 
            // colAttempts
            // 
            this.colAttempts.DataPropertyName = "Attempts";
            this.colAttempts.HeaderText = "Attempts";
            this.colAttempts.Name = "colAttempts";
            this.colAttempts.Width = 90;
            // 
            // colAverage
            // 
            this.colAverage.DataPropertyName = "Average %";
            this.colAverage.HeaderText = "Average";
            this.colAverage.Name = "colAverage";
            this.colAverage.Width = 90;
            // 
            // lblTopStudentsTitle
            // 
            this.lblTopStudentsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTopStudentsTitle.Location = new System.Drawing.Point(22, 19);
            this.lblTopStudentsTitle.Name = "lblTopStudentsTitle";
            this.lblTopStudentsTitle.Size = new System.Drawing.Size(500, 28);
            this.lblTopStudentsTitle.TabIndex = 0;
            this.lblTopStudentsTitle.Tag = "h3";
            this.lblTopStudentsTitle.Text = "🏆 Top students";
            // 
            // cardHardest
            // 
            this.cardHardest.Controls.Add(this.dgvHardest);
            this.cardHardest.Controls.Add(this.lblHardestTitle);
            this.cardHardest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardHardest.Location = new System.Drawing.Point(553, 3);
            this.cardHardest.Name = "cardHardest";
            this.cardHardest.Size = new System.Drawing.Size(444, 394);
            this.cardHardest.TabIndex = 1;
            // 
            // dgvHardest
            // 
            this.dgvHardest.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLesson,
            this.colCategory,
            this.colLessonAttempts,
            this.colLessonAverage});
            this.dgvHardest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHardest.Location = new System.Drawing.Point(22, 47);
            this.dgvHardest.Name = "dgvHardest";
            this.dgvHardest.Size = new System.Drawing.Size(400, 325);
            this.dgvHardest.TabIndex = 1;
            this.dgvHardest.TabStop = false;
            this.dgvHardest.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvHardest_CellPainting);
            this.dgvHardest.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // colLesson
            // 
            this.colLesson.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLesson.DataPropertyName = "Lesson";
            this.colLesson.HeaderText = "Lesson";
            this.colLesson.Name = "colLesson";
            // 
            // colCategory
            // 
            this.colCategory.DataPropertyName = "Category";
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.Width = 120;
            // 
            // colLessonAttempts
            // 
            this.colLessonAttempts.DataPropertyName = "Attempts";
            this.colLessonAttempts.HeaderText = "Tries";
            this.colLessonAttempts.Name = "colLessonAttempts";
            this.colLessonAttempts.Width = 60;
            // 
            // colLessonAverage
            // 
            this.colLessonAverage.DataPropertyName = "Average %";
            this.colLessonAverage.HeaderText = "Average";
            this.colLessonAverage.Name = "colLessonAverage";
            this.colLessonAverage.Width = 90;
            // 
            // lblHardestTitle
            // 
            this.lblHardestTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHardestTitle.Location = new System.Drawing.Point(22, 19);
            this.lblHardestTitle.Name = "lblHardestTitle";
            this.lblHardestTitle.Size = new System.Drawing.Size(400, 28);
            this.lblHardestTitle.TabIndex = 0;
            this.lblHardestTitle.Tag = "h3";
            this.lblHardestTitle.Text = "Hardest lessons (lowest average)";
            // 
            // tlpDonuts
            // 
            this.tlpDonuts.ColumnCount = 2;
            this.tlpDonuts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDonuts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDonuts.Controls.Add(this.cardPassFail, 0, 0);
            this.tlpDonuts.Controls.Add(this.cardRoles, 1, 0);
            this.tlpDonuts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpDonuts.Location = new System.Drawing.Point(20, 598);
            this.tlpDonuts.Name = "tlpDonuts";
            this.tlpDonuts.RowCount = 1;
            this.tlpDonuts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDonuts.Size = new System.Drawing.Size(1000, 280);
            this.tlpDonuts.TabIndex = 4;
            // 
            // cardPassFail
            // 
            this.cardPassFail.Controls.Add(this.chartPassFail);
            this.cardPassFail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPassFail.Location = new System.Drawing.Point(3, 3);
            this.cardPassFail.Name = "cardPassFail";
            this.cardPassFail.Size = new System.Drawing.Size(494, 274);
            this.cardPassFail.TabIndex = 0;
            // 
            // chartPassFail
            // 
            this.chartPassFail.CenterSubText = "pass rate";
            this.chartPassFail.ChartTitle = "Passed vs failed (50 % or more = passed)";
            this.chartPassFail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartPassFail.EmptyText = "No quiz attempts in this period";
            this.chartPassFail.Location = new System.Drawing.Point(22, 19);
            this.chartPassFail.Name = "chartPassFail";
            this.chartPassFail.Size = new System.Drawing.Size(450, 233);
            this.chartPassFail.TabIndex = 0;
            this.chartPassFail.ValueSuffix = "";
            // 
            // cardRoles
            // 
            this.cardRoles.Controls.Add(this.chartRoles);
            this.cardRoles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRoles.Location = new System.Drawing.Point(503, 3);
            this.cardRoles.Name = "cardRoles";
            this.cardRoles.Size = new System.Drawing.Size(494, 274);
            this.cardRoles.TabIndex = 1;
            // 
            // chartRoles
            // 
            this.chartRoles.CenterSubText = "users";
            this.chartRoles.ChartTitle = "Users by role";
            this.chartRoles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartRoles.Location = new System.Drawing.Point(22, 19);
            this.chartRoles.Name = "chartRoles";
            this.chartRoles.Size = new System.Drawing.Size(450, 233);
            this.chartRoles.TabIndex = 0;
            this.chartRoles.ValueSuffix = "";
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpCharts.Controls.Add(this.cardCategories, 0, 0);
            this.tlpCharts.Controls.Add(this.cardAttempts, 1, 0);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCharts.Location = new System.Drawing.Point(20, 298);
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCharts.Size = new System.Drawing.Size(1000, 300);
            this.tlpCharts.TabIndex = 3;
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
            this.chartCategories.EmptyText = "No quiz attempts in this period";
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
            this.chartAttempts.ChartTitle = "Quiz attempts per day";
            this.chartAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartAttempts.EmptyText = "No quiz attempts in this period";
            this.chartAttempts.Location = new System.Drawing.Point(22, 19);
            this.chartAttempts.MaxValue = 0D;
            this.chartAttempts.Name = "chartAttempts";
            this.chartAttempts.Size = new System.Drawing.Size(500, 253);
            this.chartAttempts.TabIndex = 0;
            this.chartAttempts.ValueSuffix = "";
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.statUsers, 0, 0);
            this.tlpStats.Controls.Add(this.statLessons, 1, 0);
            this.tlpStats.Controls.Add(this.statAttempts, 2, 0);
            this.tlpStats.Controls.Add(this.statAverage, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Location = new System.Drawing.Point(20, 168);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1000, 130);
            this.tlpStats.TabIndex = 2;
            // 
            // statUsers
            // 
            this.statUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statUsers.IconGlyph = "\uE716";
            this.statUsers.Location = new System.Drawing.Point(3, 3);
            this.statUsers.Name = "statUsers";
            this.statUsers.Size = new System.Drawing.Size(244, 124);
            this.statUsers.TabIndex = 0;
            this.statUsers.Title = "Users";
            // 
            // statLessons
            // 
            this.statLessons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statLessons.IconGlyph = "\uE82D";
            this.statLessons.Location = new System.Drawing.Point(253, 3);
            this.statLessons.Name = "statLessons";
            this.statLessons.Size = new System.Drawing.Size(244, 124);
            this.statLessons.TabIndex = 1;
            this.statLessons.Title = "Lessons";
            // 
            // statAttempts
            // 
            this.statAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statAttempts.IconGlyph = "\uE73E";
            this.statAttempts.Location = new System.Drawing.Point(503, 3);
            this.statAttempts.Name = "statAttempts";
            this.statAttempts.Size = new System.Drawing.Size(244, 124);
            this.statAttempts.TabIndex = 2;
            this.statAttempts.Title = "Attempts in period";
            // 
            // statAverage
            // 
            this.statAverage.Decimals = 1;
            this.statAverage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statAverage.IconGlyph = "\uE9D2";
            this.statAverage.Location = new System.Drawing.Point(753, 3);
            this.statAverage.Name = "statAverage";
            this.statAverage.Size = new System.Drawing.Size(244, 124);
            this.statAverage.Suffix = " %";
            this.statAverage.TabIndex = 3;
            this.statAverage.Title = "Average in period";
            // 
            // cardFilters
            // 
            this.cardFilters.Controls.Add(this.lblRange);
            this.cardFilters.Controls.Add(this.btnRefresh);
            this.cardFilters.Controls.Add(this.dtpTo);
            this.cardFilters.Controls.Add(this.lblTo);
            this.cardFilters.Controls.Add(this.dtpFrom);
            this.cardFilters.Controls.Add(this.lblFrom);
            this.cardFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardFilters.Location = new System.Drawing.Point(20, 88);
            this.cardFilters.Name = "cardFilters";
            this.cardFilters.Size = new System.Drawing.Size(1000, 80);
            this.cardFilters.TabIndex = 1;
            // 
            // lblRange
            // 
            this.lblRange.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRange.Location = new System.Drawing.Point(504, 31);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(470, 22);
            this.lblRange.TabIndex = 5;
            this.lblRange.Tag = "muted";
            this.lblRange.Text = "Showing the last 30 days";
            this.lblRange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnRefresh
            // 
            this.btnRefresh.IconGlyph = "\uE72C";
            this.btnRefresh.Location = new System.Drawing.Point(360, 24);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(124, 36);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd MMM yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(222, 30);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(124, 25);
            this.dtpTo.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(194, 33);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(22, 19);
            this.lblTo.TabIndex = 4;
            this.lblTo.Tag = "muted";
            this.lblTo.Text = "To";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "dd MMM yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(64, 30);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(124, 25);
            this.dtpFrom.TabIndex = 0;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(22, 33);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(40, 19);
            this.lblFrom.TabIndex = 3;
            this.lblFrom.Tag = "muted";
            this.lblFrom.Text = "From";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnPrint);
            this.pnlHeader.Controls.Add(this.btnExportExcel);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(20, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 76);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.IconGlyph = "\uE749";
            this.btnPrint.Location = new System.Drawing.Point(800, 16);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(190, 40);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "Print / Save as PDF";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportExcel.IconGlyph = "\uE9F9";
            this.btnExportExcel.Location = new System.Drawing.Point(624, 16);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(164, 40);
            this.btnExportExcel.TabIndex = 0;
            this.btnExportExcel.Text = "Export to Excel";
            this.btnExportExcel.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(8, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(330, 19);
            this.lblSubtitle.TabIndex = 3;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Choose a period; every chart and table follows it.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(4, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 37);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Tag = "h1";
            this.lblTitle.Text = "Reports";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xlsx";
            this.saveFileDialog.Filter = "Excel workbook (*.xlsx)|*.xlsx";
            this.saveFileDialog.Title = "Export the report to Excel";
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlScroll);
            this.Name = "ReportsForm";
            this.PageKey = "reports";
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlScroll.ResumeLayout(false);
            this.tlpTables.ResumeLayout(false);
            this.cardTopStudents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopStudents)).EndInit();
            this.cardHardest.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHardest)).EndInit();
            this.tlpDonuts.ResumeLayout(false);
            this.cardPassFail.ResumeLayout(false);
            this.cardRoles.ResumeLayout(false);
            this.tlpCharts.ResumeLayout(false);
            this.cardCategories.ResumeLayout(false);
            this.cardAttempts.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.cardFilters.ResumeLayout(false);
            this.cardFilters.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private LearnSharp.Controls.RoundedButton btnExportExcel;
        private LearnSharp.Controls.RoundedButton btnPrint;
        private LearnSharp.Controls.CardPanel cardFilters;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private LearnSharp.Controls.RoundedButton btnRefresh;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private LearnSharp.Controls.StatCard statUsers;
        private LearnSharp.Controls.StatCard statLessons;
        private LearnSharp.Controls.StatCard statAttempts;
        private LearnSharp.Controls.StatCard statAverage;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private LearnSharp.Controls.CardPanel cardCategories;
        private LearnSharp.Controls.BarChartControl chartCategories;
        private LearnSharp.Controls.CardPanel cardAttempts;
        private LearnSharp.Controls.LineChartControl chartAttempts;
        private System.Windows.Forms.TableLayoutPanel tlpDonuts;
        private LearnSharp.Controls.CardPanel cardPassFail;
        private LearnSharp.Controls.DonutChartControl chartPassFail;
        private LearnSharp.Controls.CardPanel cardRoles;
        private LearnSharp.Controls.DonutChartControl chartRoles;
        private System.Windows.Forms.TableLayoutPanel tlpTables;
        private LearnSharp.Controls.CardPanel cardTopStudents;
        private System.Windows.Forms.Label lblTopStudentsTitle;
        private System.Windows.Forms.DataGridView dgvTopStudents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttempts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAverage;
        private LearnSharp.Controls.CardPanel cardHardest;
        private System.Windows.Forms.Label lblHardestTitle;
        private System.Windows.Forms.DataGridView dgvHardest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLesson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLessonAttempts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLessonAverage;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
