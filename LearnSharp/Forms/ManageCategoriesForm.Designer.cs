namespace LearnSharp.Forms
{
    partial class ManageCategoriesForm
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
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLessons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.cardEdit = new LearnSharp.Controls.CardPanel();
            this.pnlEditFields = new System.Windows.Forms.Panel();
            this.lblLessonInfo = new System.Windows.Forms.Label();
            this.txtDescription = new LearnSharp.Controls.ModernTextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtName = new LearnSharp.Controls.ModernTextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblModeSub = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.cardToolbar = new LearnSharp.Controls.CardPanel();
            this.btnNew = new LearnSharp.Controls.RoundedButton();
            this.btnSave = new LearnSharp.Controls.RoundedButton();
            this.btnDelete = new LearnSharp.Controls.RoundedButton();
            this.btnClear = new LearnSharp.Controls.RoundedButton();
            this.txtSearch = new LearnSharp.Controls.ModernTextBox();
            this.pnlPage.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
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
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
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
            this.cardGrid.Controls.Add(this.dgvCategories);
            this.cardGrid.Controls.Add(this.lblEmpty);
            this.cardGrid.Controls.Add(this.lblCount);
            this.cardGrid.Controls.Add(this.lblGridTitle);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(0, 0);
            this.cardGrid.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Size = new System.Drawing.Size(554, 566);
            this.cardGrid.TabIndex = 0;
            // 
            // dgvCategories
            // 
            this.dgvCategories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colDescription,
            this.colLessons});
            this.dgvCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCategories.Location = new System.Drawing.Point(22, 71);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.Size = new System.Drawing.Size(510, 473);
            this.dgvCategories.TabIndex = 0;
            this.dgvCategories.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCategories_CellFormatting);
            this.dgvCategories.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvCategories_CellPainting);
            this.dgvCategories.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvCategories_DataBindingComplete);
            this.dgvCategories.SelectionChanged += new System.EventHandler(this.dgvCategories_SelectionChanged);
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "Name";
            this.colName.Name = "colName";
            this.colName.Width = 190;
            // 
            // colDescription
            // 
            this.colDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDescription.DataPropertyName = "Description";
            this.colDescription.HeaderText = "Description";
            this.colDescription.Name = "colDescription";
            // 
            // colLessons
            // 
            this.colLessons.HeaderText = "Lessons";
            this.colLessons.Name = "colLessons";
            this.colLessons.Width = 90;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Location = new System.Drawing.Point(22, 71);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(510, 473);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Tag = "muted";
            this.lblEmpty.Text = "📂\r\nNo categories found.\r\nClick \"New\" to create the first one.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCount.Location = new System.Drawing.Point(22, 49);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(510, 22);
            this.lblCount.TabIndex = 2;
            this.lblCount.Tag = "caption";
            this.lblCount.Text = "0 categories";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Location = new System.Drawing.Point(22, 19);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(510, 30);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Tag = "h3";
            this.lblGridTitle.Text = "All categories";
            // 
            // cardEdit
            // 
            this.pnlEditFields.Controls.Add(this.lblLessonInfo);
            this.pnlEditFields.Controls.Add(this.txtDescription);
            this.pnlEditFields.Controls.Add(this.lblDescription);
            this.pnlEditFields.Controls.Add(this.txtName);
            this.pnlEditFields.Controls.Add(this.lblName);
            this.pnlEditFields.Controls.Add(this.lblModeSub);
            this.pnlEditFields.Controls.Add(this.lblMode);
            this.cardEdit.Controls.Add(this.pnlEditFields);
            this.cardEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardEdit.Location = new System.Drawing.Point(566, 0);
            this.cardEdit.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.cardEdit.Name = "cardEdit";
            this.cardEdit.Size = new System.Drawing.Size(434, 566);
            this.cardEdit.TabIndex = 1;
            // 
            // pnlEditFields
            // 
            this.pnlEditFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEditFields.Location = new System.Drawing.Point(22, 19);
            this.pnlEditFields.Name = "pnlEditFields";
            this.pnlEditFields.Size = new System.Drawing.Size(390, 525);
            this.pnlEditFields.TabIndex = 0;
            // 
            // lblLessonInfo
            // 
            this.lblLessonInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLessonInfo.Location = new System.Drawing.Point(0, 335);
            this.lblLessonInfo.Name = "lblLessonInfo";
            this.lblLessonInfo.UseMnemonic = false;
            this.lblLessonInfo.Size = new System.Drawing.Size(390, 48);
            this.lblLessonInfo.TabIndex = 6;
            this.lblLessonInfo.Tag = "caption";
            this.lblLessonInfo.Text = "A category groups lessons on the Learn page.";
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.Location = new System.Drawing.Point(0, 181);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PlaceholderText = "What is this category about?";
            this.txtDescription.Size = new System.Drawing.Size(390, 140);
            this.txtDescription.TabIndex = 1;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(0, 157);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(76, 19);
            this.lblDescription.TabIndex = 4;
            this.lblDescription.Tag = "muted";
            this.lblDescription.Text = "Description";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.IconGlyph = "\uE8B7";
            this.txtName.Location = new System.Drawing.Point(0, 91);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderText = "For example: Collections";
            this.txtName.ShowErrorArea = true;
            this.txtName.Size = new System.Drawing.Size(390, 60);
            this.txtName.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(0, 67);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(45, 19);
            this.lblName.TabIndex = 3;
            this.lblName.Tag = "muted";
            this.lblName.Text = "Name";
            // 
            // lblModeSub
            // 
            this.lblModeSub.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModeSub.Location = new System.Drawing.Point(0, 30);
            this.lblModeSub.Name = "lblModeSub";
            this.lblModeSub.Size = new System.Drawing.Size(390, 22);
            this.lblModeSub.TabIndex = 2;
            this.lblModeSub.Tag = "caption";
            this.lblModeSub.Text = "Fill in the fields and click Save (Ctrl+S).";
            // 
            // lblMode
            // 
            this.lblMode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMode.Location = new System.Drawing.Point(0, 0);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(390, 30);
            this.lblMode.TabIndex = 1;
            this.lblMode.Tag = "h3";
            this.lblMode.Text = "New category";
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
            this.cardToolbar.Controls.Add(this.btnNew);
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
            // btnNew
            // 
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNew.IconGlyph = "\uE710";
            this.btnNew.Location = new System.Drawing.Point(528, 20);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 40);
            this.btnNew.TabIndex = 1;
            this.btnNew.Text = "New";
            this.btnNew.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.IconGlyph = "\uE74E";
            this.btnSave.Location = new System.Drawing.Point(636, 20);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 40);
            this.btnSave.TabIndex = 2;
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
            this.btnDelete.TabIndex = 3;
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
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.IconGlyph = "\uE721";
            this.txtSearch.Location = new System.Drawing.Point(22, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search categories...";
            this.txtSearch.Size = new System.Drawing.Size(340, 40);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // ManageCategoriesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlPage);
            this.Name = "ManageCategoriesForm";
            this.PageKey = "categories";
            this.Text = "Categories";
            this.Load += new System.EventHandler(this.ManageCategoriesForm_Load);
            this.pnlPage.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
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
        private LearnSharp.Controls.RoundedButton btnNew;
        private LearnSharp.Controls.RoundedButton btnSave;
        private LearnSharp.Controls.RoundedButton btnDelete;
        private LearnSharp.Controls.RoundedButton btnClear;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private LearnSharp.Controls.CardPanel cardGrid;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLessons;
        private LearnSharp.Controls.CardPanel cardEdit;
        private System.Windows.Forms.Panel pnlEditFields;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblModeSub;
        private System.Windows.Forms.Label lblName;
        private LearnSharp.Controls.ModernTextBox txtName;
        private System.Windows.Forms.Label lblDescription;
        private LearnSharp.Controls.ModernTextBox txtDescription;
        private System.Windows.Forms.Label lblLessonInfo;
    }
}
