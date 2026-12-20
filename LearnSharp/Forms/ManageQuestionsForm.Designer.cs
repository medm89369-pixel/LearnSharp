namespace LearnSharp.Forms
{
    partial class ManageQuestionsForm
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
            this.dgvQuestions = new System.Windows.Forms.DataGridView();
            this.colLesson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuestion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCorrect = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.cardEdit = new LearnSharp.Controls.CardPanel();
            this.pnlEditFields = new System.Windows.Forms.Panel();
            this.lblError = new System.Windows.Forms.Label();
            this.txtOptionD = new LearnSharp.Controls.ModernTextBox();
            this.rbCorrectD = new System.Windows.Forms.RadioButton();
            this.txtOptionC = new LearnSharp.Controls.ModernTextBox();
            this.rbCorrectC = new System.Windows.Forms.RadioButton();
            this.txtOptionB = new LearnSharp.Controls.ModernTextBox();
            this.rbCorrectB = new System.Windows.Forms.RadioButton();
            this.txtOptionA = new LearnSharp.Controls.ModernTextBox();
            this.rbCorrectA = new System.Windows.Forms.RadioButton();
            this.lblOptions = new System.Windows.Forms.Label();
            this.txtQuestion = new LearnSharp.Controls.ModernTextBox();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.cmbLesson = new System.Windows.Forms.ComboBox();
            this.lblLesson = new System.Windows.Forms.Label();
            this.lblModeSub = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.cardToolbar = new LearnSharp.Controls.CardPanel();
            this.cmbLessonFilter = new System.Windows.Forms.ComboBox();
            this.btnNew = new LearnSharp.Controls.RoundedButton();
            this.btnSave = new LearnSharp.Controls.RoundedButton();
            this.btnDelete = new LearnSharp.Controls.RoundedButton();
            this.btnClear = new LearnSharp.Controls.RoundedButton();
            this.txtSearch = new LearnSharp.Controls.ModernTextBox();
            this.pnlPage.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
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
            this.cardGrid.Controls.Add(this.dgvQuestions);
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
            // dgvQuestions
            // 
            this.dgvQuestions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLesson,
            this.colQuestion,
            this.colCorrect});
            this.dgvQuestions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvQuestions.Location = new System.Drawing.Point(22, 71);
            this.dgvQuestions.Name = "dgvQuestions";
            this.dgvQuestions.Size = new System.Drawing.Size(510, 473);
            this.dgvQuestions.TabIndex = 0;
            this.dgvQuestions.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvQuestions_CellFormatting);
            this.dgvQuestions.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvQuestions_CellPainting);
            this.dgvQuestions.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvQuestions_DataBindingComplete);
            this.dgvQuestions.SelectionChanged += new System.EventHandler(this.dgvQuestions_SelectionChanged);
            // 
            // colLesson
            // 
            this.colLesson.HeaderText = "Lesson";
            this.colLesson.Name = "colLesson";
            this.colLesson.Width = 170;
            // 
            // colQuestion
            // 
            this.colQuestion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colQuestion.DataPropertyName = "QuestionText";
            this.colQuestion.HeaderText = "Question";
            this.colQuestion.Name = "colQuestion";
            // 
            // colCorrect
            // 
            this.colCorrect.DataPropertyName = "CorrectOption";
            this.colCorrect.HeaderText = "Answer";
            this.colCorrect.Name = "colCorrect";
            this.colCorrect.Width = 80;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Location = new System.Drawing.Point(22, 71);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(510, 473);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Tag = "muted";
            this.lblEmpty.Text = "❓\r\nNo questions found.\r\nClick \"New\" to write the first question.";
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
            this.lblCount.Text = "0 questions";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Location = new System.Drawing.Point(22, 19);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(510, 30);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Tag = "h3";
            this.lblGridTitle.Text = "Quiz questions";
            // 
            // cardEdit
            // 
            this.pnlEditFields.Controls.Add(this.lblError);
            this.pnlEditFields.Controls.Add(this.txtOptionD);
            this.pnlEditFields.Controls.Add(this.rbCorrectD);
            this.pnlEditFields.Controls.Add(this.txtOptionC);
            this.pnlEditFields.Controls.Add(this.rbCorrectC);
            this.pnlEditFields.Controls.Add(this.txtOptionB);
            this.pnlEditFields.Controls.Add(this.rbCorrectB);
            this.pnlEditFields.Controls.Add(this.txtOptionA);
            this.pnlEditFields.Controls.Add(this.rbCorrectA);
            this.pnlEditFields.Controls.Add(this.lblOptions);
            this.pnlEditFields.Controls.Add(this.txtQuestion);
            this.pnlEditFields.Controls.Add(this.lblQuestion);
            this.pnlEditFields.Controls.Add(this.cmbLesson);
            this.pnlEditFields.Controls.Add(this.lblLesson);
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
            // lblError
            // 
            this.lblError.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblError.Location = new System.Drawing.Point(0, 459);
            this.lblError.Name = "lblError";
            this.lblError.UseMnemonic = false;
            this.lblError.Size = new System.Drawing.Size(390, 44);
            this.lblError.TabIndex = 15;
            this.lblError.Tag = "danger";
            // 
            // txtOptionD
            // 
            this.txtOptionD.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOptionD.Location = new System.Drawing.Point(50, 409);
            this.txtOptionD.Name = "txtOptionD";
            this.txtOptionD.PlaceholderText = "Option D";
            this.txtOptionD.Size = new System.Drawing.Size(340, 40);
            this.txtOptionD.TabIndex = 9;
            // 
            // rbCorrectD
            // 
            this.rbCorrectD.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbCorrectD.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.rbCorrectD.Location = new System.Drawing.Point(0, 409);
            this.rbCorrectD.Name = "rbCorrectD";
            this.rbCorrectD.Size = new System.Drawing.Size(42, 40);
            this.rbCorrectD.TabIndex = 8;
            this.rbCorrectD.Text = "D";
            this.rbCorrectD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbCorrectD.CheckedChanged += new System.EventHandler(this.rbCorrect_CheckedChanged);
            // 
            // txtOptionC
            // 
            this.txtOptionC.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOptionC.Location = new System.Drawing.Point(50, 361);
            this.txtOptionC.Name = "txtOptionC";
            this.txtOptionC.PlaceholderText = "Option C";
            this.txtOptionC.Size = new System.Drawing.Size(340, 40);
            this.txtOptionC.TabIndex = 7;
            // 
            // rbCorrectC
            // 
            this.rbCorrectC.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbCorrectC.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.rbCorrectC.Location = new System.Drawing.Point(0, 361);
            this.rbCorrectC.Name = "rbCorrectC";
            this.rbCorrectC.Size = new System.Drawing.Size(42, 40);
            this.rbCorrectC.TabIndex = 6;
            this.rbCorrectC.Text = "C";
            this.rbCorrectC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbCorrectC.CheckedChanged += new System.EventHandler(this.rbCorrect_CheckedChanged);
            // 
            // txtOptionB
            // 
            this.txtOptionB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOptionB.Location = new System.Drawing.Point(50, 313);
            this.txtOptionB.Name = "txtOptionB";
            this.txtOptionB.PlaceholderText = "Option B";
            this.txtOptionB.Size = new System.Drawing.Size(340, 40);
            this.txtOptionB.TabIndex = 5;
            // 
            // rbCorrectB
            // 
            this.rbCorrectB.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbCorrectB.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.rbCorrectB.Location = new System.Drawing.Point(0, 313);
            this.rbCorrectB.Name = "rbCorrectB";
            this.rbCorrectB.Size = new System.Drawing.Size(42, 40);
            this.rbCorrectB.TabIndex = 4;
            this.rbCorrectB.Text = "B";
            this.rbCorrectB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbCorrectB.CheckedChanged += new System.EventHandler(this.rbCorrect_CheckedChanged);
            // 
            // txtOptionA
            // 
            this.txtOptionA.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOptionA.Location = new System.Drawing.Point(50, 265);
            this.txtOptionA.Name = "txtOptionA";
            this.txtOptionA.PlaceholderText = "Option A";
            this.txtOptionA.Size = new System.Drawing.Size(340, 40);
            this.txtOptionA.TabIndex = 3;
            // 
            // rbCorrectA
            // 
            this.rbCorrectA.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbCorrectA.Checked = true;
            this.rbCorrectA.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.rbCorrectA.Location = new System.Drawing.Point(0, 265);
            this.rbCorrectA.Name = "rbCorrectA";
            this.rbCorrectA.Size = new System.Drawing.Size(42, 40);
            this.rbCorrectA.TabIndex = 2;
            this.rbCorrectA.TabStop = true;
            this.rbCorrectA.Text = "A";
            this.rbCorrectA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbCorrectA.CheckedChanged += new System.EventHandler(this.rbCorrect_CheckedChanged);
            // 
            // lblOptions
            // 
            this.lblOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOptions.Location = new System.Drawing.Point(0, 239);
            this.lblOptions.Name = "lblOptions";
            this.lblOptions.Size = new System.Drawing.Size(390, 22);
            this.lblOptions.TabIndex = 14;
            this.lblOptions.Tag = "muted";
            this.lblOptions.Text = "Options  (click the letter of the correct answer)";
            // 
            // txtQuestion
            // 
            this.txtQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuestion.IconGlyph = "\uE897";
            this.txtQuestion.Location = new System.Drawing.Point(0, 145);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.PlaceholderText = "Write the question";
            this.txtQuestion.Size = new System.Drawing.Size(390, 84);
            this.txtQuestion.TabIndex = 1;
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Location = new System.Drawing.Point(0, 121);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(63, 19);
            this.lblQuestion.TabIndex = 13;
            this.lblQuestion.Tag = "muted";
            this.lblQuestion.Text = "Question";
            // 
            // cmbLesson
            // 
            this.cmbLesson.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLesson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLesson.FormattingEnabled = true;
            this.cmbLesson.Location = new System.Drawing.Point(0, 85);
            this.cmbLesson.Name = "cmbLesson";
            this.cmbLesson.Size = new System.Drawing.Size(390, 25);
            this.cmbLesson.TabIndex = 0;
            // 
            // lblLesson
            // 
            this.lblLesson.AutoSize = true;
            this.lblLesson.Location = new System.Drawing.Point(0, 61);
            this.lblLesson.Name = "lblLesson";
            this.lblLesson.Size = new System.Drawing.Size(51, 19);
            this.lblLesson.TabIndex = 12;
            this.lblLesson.Tag = "muted";
            this.lblLesson.Text = "Lesson";
            // 
            // lblModeSub
            // 
            this.lblModeSub.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModeSub.Location = new System.Drawing.Point(0, 30);
            this.lblModeSub.Name = "lblModeSub";
            this.lblModeSub.Size = new System.Drawing.Size(390, 22);
            this.lblModeSub.TabIndex = 11;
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
            this.lblMode.TabIndex = 10;
            this.lblMode.Tag = "h3";
            this.lblMode.Text = "New question";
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
            this.cardToolbar.Controls.Add(this.cmbLessonFilter);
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
            // cmbLessonFilter
            // 
            this.cmbLessonFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLessonFilter.FormattingEnabled = true;
            this.cmbLessonFilter.Location = new System.Drawing.Point(294, 27);
            this.cmbLessonFilter.Name = "cmbLessonFilter";
            this.cmbLessonFilter.Size = new System.Drawing.Size(220, 25);
            this.cmbLessonFilter.TabIndex = 1;
            this.cmbLessonFilter.SelectionChangeCommitted += new System.EventHandler(this.cmbLessonFilter_SelectionChangeCommitted);
            // 
            // btnNew
            // 
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNew.IconGlyph = "\uE710";
            this.btnNew.Location = new System.Drawing.Point(528, 20);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 40);
            this.btnNew.TabIndex = 2;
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
            this.btnSave.TabIndex = 3;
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
            this.btnDelete.TabIndex = 4;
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
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.IconGlyph = "\uE721";
            this.txtSearch.Location = new System.Drawing.Point(22, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search questions...";
            this.txtSearch.Size = new System.Drawing.Size(260, 40);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // ManageQuestionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlPage);
            this.Name = "ManageQuestionsForm";
            this.PageKey = "questions";
            this.Text = "Questions";
            this.Load += new System.EventHandler(this.ManageQuestionsForm_Load);
            this.pnlPage.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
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
        private System.Windows.Forms.ComboBox cmbLessonFilter;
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
        private System.Windows.Forms.DataGridView dgvQuestions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLesson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuestion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCorrect;
        private LearnSharp.Controls.CardPanel cardEdit;
        private System.Windows.Forms.Panel pnlEditFields;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblModeSub;
        private System.Windows.Forms.Label lblLesson;
        private System.Windows.Forms.ComboBox cmbLesson;
        private System.Windows.Forms.Label lblQuestion;
        private LearnSharp.Controls.ModernTextBox txtQuestion;
        private System.Windows.Forms.Label lblOptions;
        private System.Windows.Forms.RadioButton rbCorrectA;
        private LearnSharp.Controls.ModernTextBox txtOptionA;
        private System.Windows.Forms.RadioButton rbCorrectB;
        private LearnSharp.Controls.ModernTextBox txtOptionB;
        private System.Windows.Forms.RadioButton rbCorrectC;
        private LearnSharp.Controls.ModernTextBox txtOptionC;
        private System.Windows.Forms.RadioButton rbCorrectD;
        private LearnSharp.Controls.ModernTextBox txtOptionD;
        private System.Windows.Forms.Label lblError;
    }
}
