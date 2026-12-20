namespace LearnSharp.Forms
{
    partial class ResultsForm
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
            this.pnlBody = new System.Windows.Forms.Panel();
            this.cardGrid = new LearnSharp.Controls.CardPanel();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.colLesson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummary = new System.Windows.Forms.Label();
            this.cardChart = new LearnSharp.Controls.CardPanel();
            this.chartResults = new LearnSharp.Controls.LineChartControl();
            this.cardFilters = new LearnSharp.Controls.CardPanel();
            this.btnExport = new LearnSharp.Controls.RoundedButton();
            this.btnApply = new LearnSharp.Controls.RoundedButton();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.pnlBody.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.cardChart.SuspendLayout();
            this.cardFilters.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.cardGrid);
            this.pnlBody.Controls.Add(this.cardChart);
            this.pnlBody.Controls.Add(this.cardFilters);
            this.pnlBody.Controls.Add(this.pnlHeader);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 0);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlBody.Size = new System.Drawing.Size(1040, 690);
            this.pnlBody.TabIndex = 0;
            // 
            // cardGrid
            // 
            this.cardGrid.Controls.Add(this.lblEmpty);
            this.cardGrid.Controls.Add(this.dgvResults);
            this.cardGrid.Controls.Add(this.lblSummary);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(20, 428);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Size = new System.Drawing.Size(1000, 242);
            this.cardGrid.TabIndex = 3;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmpty.Location = new System.Drawing.Point(40, 100);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(920, 100);
            this.lblEmpty.TabIndex = 2;
            this.lblEmpty.Tag = "muted";
            this.lblEmpty.Text = "📭  No quiz results in this period.\r\nChange the filters or take a quiz in Learn.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            // 
            // dgvResults
            // 
            this.dgvResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLesson,
            this.colCategory,
            this.colScore,
            this.colTotal,
            this.colPercentage,
            this.colDate});
            this.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResults.Location = new System.Drawing.Point(22, 51);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.Size = new System.Drawing.Size(956, 169);
            this.dgvResults.TabIndex = 1;
            this.dgvResults.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvResults_CellPainting);
            this.dgvResults.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvResults_DataBindingComplete);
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
            this.colCategory.Width = 200;
            // 
            // colScore
            // 
            this.colScore.DataPropertyName = "Score";
            this.colScore.HeaderText = "Score";
            this.colScore.Name = "colScore";
            this.colScore.Width = 80;
            // 
            // colTotal
            // 
            this.colTotal.DataPropertyName = "Total";
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.Width = 80;
            // 
            // colPercentage
            // 
            this.colPercentage.DataPropertyName = "Percentage";
            this.colPercentage.HeaderText = "%";
            this.colPercentage.Name = "colPercentage";
            this.colPercentage.Width = 100;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "AttemptDate";
            this.colDate.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm";
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.Width = 170;
            // 
            // lblSummary
            // 
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Location = new System.Drawing.Point(22, 19);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(956, 32);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Tag = "h3";
            this.lblSummary.Text = "0 attempts";
            // 
            // cardChart
            // 
            this.cardChart.Controls.Add(this.chartResults);
            this.cardChart.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardChart.Location = new System.Drawing.Point(20, 188);
            this.cardChart.Name = "cardChart";
            this.cardChart.Size = new System.Drawing.Size(1000, 210);
            this.cardChart.TabIndex = 2;
            // 
            // chartResults
            // 
            this.chartResults.ChartTitle = "Score of each attempt (oldest → newest)";
            this.chartResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartResults.EmptyText = "No quiz results in this period";
            this.chartResults.Location = new System.Drawing.Point(22, 19);
            this.chartResults.Name = "chartResults";
            this.chartResults.Size = new System.Drawing.Size(956, 169);
            this.chartResults.TabIndex = 0;
            // 
            // cardFilters
            // 
            this.cardFilters.Controls.Add(this.btnExport);
            this.cardFilters.Controls.Add(this.btnApply);
            this.cardFilters.Controls.Add(this.cmbCategory);
            this.cardFilters.Controls.Add(this.lblCategory);
            this.cardFilters.Controls.Add(this.dtpTo);
            this.cardFilters.Controls.Add(this.lblTo);
            this.cardFilters.Controls.Add(this.dtpFrom);
            this.cardFilters.Controls.Add(this.lblFrom);
            this.cardFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardFilters.Location = new System.Drawing.Point(20, 88);
            this.cardFilters.Name = "cardFilters";
            this.cardFilters.Size = new System.Drawing.Size(1000, 100);
            this.cardFilters.TabIndex = 1;
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.IconGlyph = "\uE9F9";
            this.btnExport.Location = new System.Drawing.Point(806, 38);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(170, 38);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "Export to Excel";
            this.btnExport.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnApply
            // 
            this.btnApply.IconGlyph = "\uE721";
            this.btnApply.Location = new System.Drawing.Point(600, 38);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(120, 38);
            this.btnApply.TabIndex = 3;
            this.btnApply.Text = "Apply";
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(364, 44);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(220, 25);
            this.cmbCategory.TabIndex = 2;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(362, 20);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(61, 19);
            this.lblCategory.TabIndex = 7;
            this.lblCategory.Tag = "muted";
            this.lblCategory.Text = "Category";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd MMM yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(194, 44);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(150, 25);
            this.dtpTo.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(192, 20);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(22, 19);
            this.lblTo.TabIndex = 6;
            this.lblTo.Tag = "muted";
            this.lblTo.Text = "To";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "dd MMM yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(26, 44);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(150, 25);
            this.dtpFrom.TabIndex = 0;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(24, 20);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(40, 19);
            this.lblFrom.TabIndex = 5;
            this.lblFrom.Tag = "muted";
            this.lblFrom.Text = "From";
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
            this.lblSubtitle.Size = new System.Drawing.Size(330, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "All your quiz results. Filter them and export to Excel.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(4, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "h1";
            this.lblTitle.Text = "My Progress";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xlsx";
            this.saveFileDialog.Filter = "Excel workbook (*.xlsx)|*.xlsx";
            this.saveFileDialog.Title = "Export my results to Excel";
            // 
            // ResultsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlBody);
            this.Name = "ResultsForm";
            this.PageKey = "progress";
            this.Text = "My Progress";
            this.Load += new System.EventHandler(this.ResultsForm_Load);
            this.pnlBody.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.cardChart.ResumeLayout(false);
            this.cardFilters.ResumeLayout(false);
            this.cardFilters.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private LearnSharp.Controls.CardPanel cardFilters;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private LearnSharp.Controls.RoundedButton btnApply;
        private LearnSharp.Controls.RoundedButton btnExport;
        private LearnSharp.Controls.CardPanel cardChart;
        private LearnSharp.Controls.LineChartControl chartResults;
        private LearnSharp.Controls.CardPanel cardGrid;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLesson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
