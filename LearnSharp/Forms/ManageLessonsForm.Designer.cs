namespace LearnSharp.Forms
{
    partial class ManageLessonsForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlPage = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.cardGrid = new LearnSharp.Controls.CardPanel();
            this.dgvLessons = new System.Windows.Forms.DataGridView();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDifficulty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.cardEdit = new LearnSharp.Controls.CardPanel();
            this.pnlLessonEditor = new System.Windows.Forms.Panel();
            this.lblLessonError = new System.Windows.Forms.Label();
            this.txtCode = new LearnSharp.Controls.ModernTextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtContent = new LearnSharp.Controls.ModernTextBox();
            this.lblContent = new System.Windows.Forms.Label();
            this.numOrderNo = new System.Windows.Forms.NumericUpDown();
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtTitle = new LearnSharp.Controls.ModernTextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSlidesEditor = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSlideList = new System.Windows.Forms.Panel();
            this.pnlSlideFields = new System.Windows.Forms.Panel();
            this.lblSlideError = new System.Windows.Forms.Label();
            this.txtCheckAnswer = new LearnSharp.Controls.ModernTextBox();
            this.lblCheckAnswer = new System.Windows.Forms.Label();
            this.txtCheckQuestion = new LearnSharp.Controls.ModernTextBox();
            this.lblCheckQuestion = new System.Windows.Forms.Label();
            this.txtSlideCode = new LearnSharp.Controls.ModernTextBox();
            this.lblSlideCode = new System.Windows.Forms.Label();
            this.txtSlideBody = new LearnSharp.Controls.ModernTextBox();
            this.lblSlideBody = new System.Windows.Forms.Label();
            this.txtSlideTitle = new LearnSharp.Controls.ModernTextBox();
            this.lblSlideTitle = new System.Windows.Forms.Label();
            this.cmbSlideType = new System.Windows.Forms.ComboBox();
            this.lblSlideType = new System.Windows.Forms.Label();
            this.lblSlideMode = new System.Windows.Forms.Label();
            this.dgvSlides = new System.Windows.Forms.DataGridView();
            this.colSlideNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlideType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlideTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flpSlideButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSaveSlide = new LearnSharp.Controls.RoundedButton();
            this.btnNewSlide = new LearnSharp.Controls.RoundedButton();
            this.btnDeleteSlide = new LearnSharp.Controls.RoundedButton();
            this.btnMoveUp = new LearnSharp.Controls.RoundedButton();
            this.btnMoveDown = new LearnSharp.Controls.RoundedButton();
            this.cardPreview = new LearnSharp.Controls.CardPanel();
            this.lblPreviewCheck = new System.Windows.Forms.Label();
            this.codePreview = new LearnSharp.Controls.CodeViewer();
            this.lblPreviewBody = new System.Windows.Forms.Label();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.pnlPreviewType = new System.Windows.Forms.Panel();
            this.pillPreviewType = new LearnSharp.Controls.PillLabel();
            this.lblPreviewCaption = new System.Windows.Forms.Label();
            this.pnlEditHeader = new System.Windows.Forms.Panel();
            this.btnTabSlides = new LearnSharp.Controls.RoundedButton();
            this.btnTabLesson = new LearnSharp.Controls.RoundedButton();
            this.lblModeSub = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.cardToolbar = new LearnSharp.Controls.CardPanel();
            this.btnNew = new LearnSharp.Controls.RoundedButton();
            this.btnSave = new LearnSharp.Controls.RoundedButton();
            this.btnDelete = new LearnSharp.Controls.RoundedButton();
            this.btnClear = new LearnSharp.Controls.RoundedButton();
            this.txtSearch = new LearnSharp.Controls.ModernTextBox();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlPage.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLessons)).BeginInit();
            this.cardEdit.SuspendLayout();
            this.pnlLessonEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOrderNo)).BeginInit();
            this.pnlSlidesEditor.SuspendLayout();
            this.pnlSlideList.SuspendLayout();
            this.pnlSlideFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlides)).BeginInit();
            this.flpSlideButtons.SuspendLayout();
            this.cardPreview.SuspendLayout();
            this.pnlPreviewType.SuspendLayout();
            this.pnlEditHeader.SuspendLayout();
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
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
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
            this.cardGrid.Controls.Add(this.dgvLessons);
            this.cardGrid.Controls.Add(this.lblEmpty);
            this.cardGrid.Controls.Add(this.lblCount);
            this.cardGrid.Controls.Add(this.lblGridTitle);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Location = new System.Drawing.Point(0, 0);
            this.cardGrid.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Size = new System.Drawing.Size(374, 566);
            this.cardGrid.TabIndex = 0;
            // 
            // dgvLessons
            // 
            this.dgvLessons.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTitle,
            this.colCategory,
            this.colDifficulty});
            this.dgvLessons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLessons.Location = new System.Drawing.Point(22, 71);
            this.dgvLessons.Name = "dgvLessons";
            this.dgvLessons.Size = new System.Drawing.Size(330, 473);
            this.dgvLessons.TabIndex = 0;
            this.dgvLessons.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvLessons_CellPainting);
            this.dgvLessons.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvLessons_DataBindingComplete);
            this.dgvLessons.SelectionChanged += new System.EventHandler(this.dgvLessons_SelectionChanged);
            // 
            // colTitle
            // 
            this.colTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTitle.DataPropertyName = "Title";
            this.colTitle.HeaderText = "Lesson";
            this.colTitle.MinimumWidth = 120;
            this.colTitle.Name = "colTitle";
            // 
            // colCategory
            // 
            this.colCategory.DataPropertyName = "CategoryName";
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.Width = 130;
            // 
            // colDifficulty
            // 
            this.colDifficulty.DataPropertyName = "Difficulty";
            this.colDifficulty.HeaderText = "Level";
            this.colDifficulty.Name = "colDifficulty";
            this.colDifficulty.Width = 115;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Location = new System.Drawing.Point(22, 71);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(330, 473);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Tag = "muted";
            this.lblEmpty.Text = "📚\r\nNo lessons found.\r\nClick \"New\" to write a lesson.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCount.Location = new System.Drawing.Point(22, 49);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(330, 22);
            this.lblCount.TabIndex = 2;
            this.lblCount.Tag = "caption";
            this.lblCount.Text = "0 lessons";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Location = new System.Drawing.Point(22, 19);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(330, 30);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Tag = "h3";
            this.lblGridTitle.Text = "Lessons";
            // 
            // cardEdit
            // 
            this.cardEdit.Controls.Add(this.pnlLessonEditor);
            this.cardEdit.Controls.Add(this.pnlSlidesEditor);
            this.cardEdit.Controls.Add(this.pnlEditHeader);
            this.cardEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardEdit.Location = new System.Drawing.Point(386, 0);
            this.cardEdit.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.cardEdit.Name = "cardEdit";
            this.cardEdit.Size = new System.Drawing.Size(614, 566);
            this.cardEdit.TabIndex = 1;
            // 
            // pnlLessonEditor
            // 
            this.pnlLessonEditor.AutoScroll = true;
            this.pnlLessonEditor.Controls.Add(this.lblLessonError);
            this.pnlLessonEditor.Controls.Add(this.txtCode);
            this.pnlLessonEditor.Controls.Add(this.lblCode);
            this.pnlLessonEditor.Controls.Add(this.txtContent);
            this.pnlLessonEditor.Controls.Add(this.lblContent);
            this.pnlLessonEditor.Controls.Add(this.numOrderNo);
            this.pnlLessonEditor.Controls.Add(this.lblOrderNo);
            this.pnlLessonEditor.Controls.Add(this.cmbDifficulty);
            this.pnlLessonEditor.Controls.Add(this.lblDifficulty);
            this.pnlLessonEditor.Controls.Add(this.cmbCategory);
            this.pnlLessonEditor.Controls.Add(this.lblCategory);
            this.pnlLessonEditor.Controls.Add(this.txtTitle);
            this.pnlLessonEditor.Controls.Add(this.lblTitle);
            this.pnlLessonEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLessonEditor.Location = new System.Drawing.Point(22, 111);
            this.pnlLessonEditor.Name = "pnlLessonEditor";
            this.pnlLessonEditor.Size = new System.Drawing.Size(570, 433);
            this.pnlLessonEditor.TabIndex = 1;
            // 
            // lblLessonError
            // 
            this.lblLessonError.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLessonError.Location = new System.Drawing.Point(0, 408);
            this.lblLessonError.Name = "lblLessonError";
            this.lblLessonError.UseMnemonic = false;
            this.lblLessonError.Size = new System.Drawing.Size(566, 22);
            this.lblLessonError.TabIndex = 12;
            this.lblLessonError.Tag = "danger";
            // 
            // txtCode
            // 
            this.txtCode.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCode.Location = new System.Drawing.Point(0, 284);
            this.txtCode.Multiline = true;
            this.txtCode.Name = "txtCode";
            this.txtCode.PlaceholderText = "A short C# example that the students can read";
            this.txtCode.Size = new System.Drawing.Size(566, 118);
            this.txtCode.TabIndex = 5;
            this.txtCode.UseCodeFont = true;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(0, 262);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(97, 19);
            this.lblCode.TabIndex = 11;
            this.lblCode.Tag = "muted";
            this.lblCode.Text = "Code example";
            // 
            // txtContent
            // 
            this.txtContent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContent.Location = new System.Drawing.Point(0, 144);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.PlaceholderText = "Explain the topic in simple words";
            this.txtContent.Size = new System.Drawing.Size(566, 110);
            this.txtContent.TabIndex = 4;
            // 
            // lblContent
            // 
            this.lblContent.AutoSize = true;
            this.lblContent.Location = new System.Drawing.Point(0, 122);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(85, 19);
            this.lblContent.TabIndex = 10;
            this.lblContent.Tag = "muted";
            this.lblContent.Text = "Explanation";
            // 
            // numOrderNo
            // 
            this.numOrderNo.Location = new System.Drawing.Point(436, 90);
            this.numOrderNo.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numOrderNo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numOrderNo.Name = "numOrderNo";
            this.numOrderNo.Size = new System.Drawing.Size(100, 25);
            this.numOrderNo.TabIndex = 3;
            this.numOrderNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblOrderNo
            // 
            this.lblOrderNo.AutoSize = true;
            this.lblOrderNo.Location = new System.Drawing.Point(436, 66);
            this.lblOrderNo.Name = "lblOrderNo";
            this.lblOrderNo.Size = new System.Drawing.Size(45, 19);
            this.lblOrderNo.TabIndex = 9;
            this.lblOrderNo.Tag = "muted";
            this.lblOrderNo.Text = "Order";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.FormattingEnabled = true;
            this.cmbDifficulty.Location = new System.Drawing.Point(254, 90);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(170, 25);
            this.cmbDifficulty.TabIndex = 2;
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.Location = new System.Drawing.Point(254, 66);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(68, 19);
            this.lblDifficulty.TabIndex = 8;
            this.lblDifficulty.Tag = "muted";
            this.lblDifficulty.Text = "Difficulty";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(0, 90);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(242, 25);
            this.cmbCategory.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(0, 66);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(67, 19);
            this.lblCategory.TabIndex = 7;
            this.lblCategory.Tag = "muted";
            this.lblCategory.Text = "Category";
            // 
            // txtTitle
            // 
            this.txtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTitle.IconGlyph = "\uE82D";
            this.txtTitle.Location = new System.Drawing.Point(0, 22);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.PlaceholderText = "Lesson title";
            this.txtTitle.Size = new System.Drawing.Size(566, 40);
            this.txtTitle.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(35, 19);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Tag = "muted";
            this.lblTitle.Text = "Title";
            // 
            // pnlSlidesEditor
            // 
            this.pnlSlidesEditor.ColumnCount = 2;
            this.pnlSlidesEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.pnlSlidesEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.pnlSlidesEditor.Controls.Add(this.pnlSlideList, 0, 0);
            this.pnlSlidesEditor.Controls.Add(this.cardPreview, 1, 0);
            this.pnlSlidesEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSlidesEditor.Location = new System.Drawing.Point(22, 111);
            this.pnlSlidesEditor.Name = "pnlSlidesEditor";
            this.pnlSlidesEditor.RowCount = 1;
            this.pnlSlidesEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlSlidesEditor.Size = new System.Drawing.Size(570, 433);
            this.pnlSlidesEditor.TabIndex = 2;
            this.pnlSlidesEditor.Visible = false;
            // 
            // pnlSlideList
            // 
            this.pnlSlideList.Controls.Add(this.pnlSlideFields);
            this.pnlSlideList.Controls.Add(this.lblSlideMode);
            this.pnlSlideList.Controls.Add(this.dgvSlides);
            this.pnlSlideList.Controls.Add(this.flpSlideButtons);
            this.pnlSlideList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSlideList.Location = new System.Drawing.Point(0, 0);
            this.pnlSlideList.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlSlideList.Name = "pnlSlideList";
            this.pnlSlideList.Size = new System.Drawing.Size(288, 433);
            this.pnlSlideList.TabIndex = 0;
            // 
            // pnlSlideFields
            // 
            this.pnlSlideFields.AutoScroll = true;
            this.pnlSlideFields.Controls.Add(this.lblSlideError);
            this.pnlSlideFields.Controls.Add(this.txtCheckAnswer);
            this.pnlSlideFields.Controls.Add(this.lblCheckAnswer);
            this.pnlSlideFields.Controls.Add(this.txtCheckQuestion);
            this.pnlSlideFields.Controls.Add(this.lblCheckQuestion);
            this.pnlSlideFields.Controls.Add(this.txtSlideCode);
            this.pnlSlideFields.Controls.Add(this.lblSlideCode);
            this.pnlSlideFields.Controls.Add(this.txtSlideBody);
            this.pnlSlideFields.Controls.Add(this.lblSlideBody);
            this.pnlSlideFields.Controls.Add(this.txtSlideTitle);
            this.pnlSlideFields.Controls.Add(this.lblSlideTitle);
            this.pnlSlideFields.Controls.Add(this.cmbSlideType);
            this.pnlSlideFields.Controls.Add(this.lblSlideType);
            this.pnlSlideFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSlideFields.Location = new System.Drawing.Point(0, 228);
            this.pnlSlideFields.Name = "pnlSlideFields";
            this.pnlSlideFields.Size = new System.Drawing.Size(288, 205);
            this.pnlSlideFields.TabIndex = 3;
            // 
            // lblSlideError
            // 
            this.lblSlideError.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSlideError.Location = new System.Drawing.Point(0, 480);
            this.lblSlideError.Name = "lblSlideError";
            this.lblSlideError.UseMnemonic = false;
            this.lblSlideError.Size = new System.Drawing.Size(266, 40);
            this.lblSlideError.TabIndex = 12;
            this.lblSlideError.Tag = "danger";
            // 
            // txtCheckAnswer
            // 
            this.txtCheckAnswer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCheckAnswer.IconGlyph = "\uE73E";
            this.txtCheckAnswer.Location = new System.Drawing.Point(0, 434);
            this.txtCheckAnswer.Name = "txtCheckAnswer";
            this.txtCheckAnswer.PlaceholderText = "Answer, or True / False";
            this.txtCheckAnswer.Size = new System.Drawing.Size(266, 40);
            this.txtCheckAnswer.TabIndex = 5;
            this.txtCheckAnswer.TextChanged += new System.EventHandler(this.SlideField_Changed);
            // 
            // lblCheckAnswer
            // 
            this.lblCheckAnswer.AutoSize = true;
            this.lblCheckAnswer.Location = new System.Drawing.Point(0, 412);
            this.lblCheckAnswer.Name = "lblCheckAnswer";
            this.lblCheckAnswer.Size = new System.Drawing.Size(98, 19);
            this.lblCheckAnswer.TabIndex = 11;
            this.lblCheckAnswer.Tag = "muted";
            this.lblCheckAnswer.Text = "Check answer";
            // 
            // txtCheckQuestion
            // 
            this.txtCheckQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCheckQuestion.IconGlyph = "\uE897";
            this.txtCheckQuestion.Location = new System.Drawing.Point(0, 366);
            this.txtCheckQuestion.Name = "txtCheckQuestion";
            this.txtCheckQuestion.PlaceholderText = "What does this print?";
            this.txtCheckQuestion.Size = new System.Drawing.Size(266, 40);
            this.txtCheckQuestion.TabIndex = 4;
            this.txtCheckQuestion.TextChanged += new System.EventHandler(this.SlideField_Changed);
            // 
            // lblCheckQuestion
            // 
            this.lblCheckQuestion.AutoSize = true;
            this.lblCheckQuestion.Location = new System.Drawing.Point(0, 344);
            this.lblCheckQuestion.Name = "lblCheckQuestion";
            this.lblCheckQuestion.Size = new System.Drawing.Size(108, 19);
            this.lblCheckQuestion.TabIndex = 10;
            this.lblCheckQuestion.Tag = "muted";
            this.lblCheckQuestion.Text = "Check question";
            // 
            // txtSlideCode
            // 
            this.txtSlideCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSlideCode.Location = new System.Drawing.Point(0, 248);
            this.txtSlideCode.Multiline = true;
            this.txtSlideCode.Name = "txtSlideCode";
            this.txtSlideCode.PlaceholderText = "Optional code";
            this.txtSlideCode.Size = new System.Drawing.Size(266, 90);
            this.txtSlideCode.TabIndex = 3;
            this.txtSlideCode.UseCodeFont = true;
            this.txtSlideCode.TextChanged += new System.EventHandler(this.SlideField_Changed);
            // 
            // lblSlideCode
            // 
            this.lblSlideCode.AutoSize = true;
            this.lblSlideCode.Location = new System.Drawing.Point(0, 226);
            this.lblSlideCode.Name = "lblSlideCode";
            this.lblSlideCode.Size = new System.Drawing.Size(97, 19);
            this.lblSlideCode.TabIndex = 9;
            this.lblSlideCode.Tag = "muted";
            this.lblSlideCode.Text = "Code example";
            // 
            // txtSlideBody
            // 
            this.txtSlideBody.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSlideBody.Location = new System.Drawing.Point(0, 130);
            this.txtSlideBody.Multiline = true;
            this.txtSlideBody.Name = "txtSlideBody";
            this.txtSlideBody.PlaceholderText = "The text of the slide";
            this.txtSlideBody.Size = new System.Drawing.Size(266, 90);
            this.txtSlideBody.TabIndex = 2;
            this.txtSlideBody.TextChanged += new System.EventHandler(this.SlideField_Changed);
            // 
            // lblSlideBody
            // 
            this.lblSlideBody.AutoSize = true;
            this.lblSlideBody.Location = new System.Drawing.Point(0, 108);
            this.lblSlideBody.Name = "lblSlideBody";
            this.lblSlideBody.Size = new System.Drawing.Size(34, 19);
            this.lblSlideBody.TabIndex = 8;
            this.lblSlideBody.Tag = "muted";
            this.lblSlideBody.Text = "Text";
            // 
            // txtSlideTitle
            // 
            this.txtSlideTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSlideTitle.Location = new System.Drawing.Point(0, 62);
            this.txtSlideTitle.Name = "txtSlideTitle";
            this.txtSlideTitle.PlaceholderText = "Slide title";
            this.txtSlideTitle.Size = new System.Drawing.Size(266, 40);
            this.txtSlideTitle.TabIndex = 1;
            this.txtSlideTitle.TextChanged += new System.EventHandler(this.SlideField_Changed);
            // 
            // lblSlideTitle
            // 
            this.lblSlideTitle.AutoSize = true;
            this.lblSlideTitle.Location = new System.Drawing.Point(0, 40);
            this.lblSlideTitle.Name = "lblSlideTitle";
            this.lblSlideTitle.Size = new System.Drawing.Size(35, 19);
            this.lblSlideTitle.TabIndex = 7;
            this.lblSlideTitle.Tag = "muted";
            this.lblSlideTitle.Text = "Title";
            // 
            // cmbSlideType
            // 
            this.cmbSlideType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSlideType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSlideType.FormattingEnabled = true;
            this.cmbSlideType.Location = new System.Drawing.Point(80, 6);
            this.cmbSlideType.Name = "cmbSlideType";
            this.cmbSlideType.Size = new System.Drawing.Size(186, 25);
            this.cmbSlideType.TabIndex = 0;
            this.cmbSlideType.SelectedIndexChanged += new System.EventHandler(this.SlideField_Changed);
            // 
            // lblSlideType
            // 
            this.lblSlideType.AutoSize = true;
            this.lblSlideType.Location = new System.Drawing.Point(0, 9);
            this.lblSlideType.Name = "lblSlideType";
            this.lblSlideType.Size = new System.Drawing.Size(73, 19);
            this.lblSlideType.TabIndex = 6;
            this.lblSlideType.Tag = "muted";
            this.lblSlideType.Text = "Slide type";
            // 
            // lblSlideMode
            // 
            this.lblSlideMode.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSlideMode.Location = new System.Drawing.Point(0, 198);
            this.lblSlideMode.Name = "lblSlideMode";
            this.lblSlideMode.UseMnemonic = false;
            this.lblSlideMode.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblSlideMode.Size = new System.Drawing.Size(288, 30);
            this.lblSlideMode.TabIndex = 2;
            this.lblSlideMode.Tag = "accent";
            this.lblSlideMode.Text = "New slide";
            // 
            // dgvSlides
            // 
            this.dgvSlides.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSlideNo,
            this.colSlideType,
            this.colSlideTitle});
            this.dgvSlides.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvSlides.Location = new System.Drawing.Point(0, 44);
            this.dgvSlides.Name = "dgvSlides";
            this.dgvSlides.Size = new System.Drawing.Size(288, 154);
            this.dgvSlides.TabIndex = 1;
            this.dgvSlides.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvSlides_CellPainting);
            this.dgvSlides.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvSlides_DataBindingComplete);
            this.dgvSlides.SelectionChanged += new System.EventHandler(this.dgvSlides_SelectionChanged);
            // 
            // colSlideNo
            // 
            this.colSlideNo.DataPropertyName = "OrderNo";
            this.colSlideNo.HeaderText = "#";
            this.colSlideNo.Name = "colSlideNo";
            this.colSlideNo.Width = 44;
            // 
            // colSlideType
            // 
            this.colSlideType.DataPropertyName = "SlideType";
            this.colSlideType.HeaderText = "Type";
            this.colSlideType.Name = "colSlideType";
            this.colSlideType.Width = 96;
            // 
            // colSlideTitle
            // 
            this.colSlideTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSlideTitle.DataPropertyName = "Title";
            this.colSlideTitle.HeaderText = "Title";
            this.colSlideTitle.Name = "colSlideTitle";
            // 
            // flpSlideButtons
            // 
            this.flpSlideButtons.Controls.Add(this.btnSaveSlide);
            this.flpSlideButtons.Controls.Add(this.btnNewSlide);
            this.flpSlideButtons.Controls.Add(this.btnDeleteSlide);
            this.flpSlideButtons.Controls.Add(this.btnMoveUp);
            this.flpSlideButtons.Controls.Add(this.btnMoveDown);
            this.flpSlideButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpSlideButtons.Location = new System.Drawing.Point(0, 0);
            this.flpSlideButtons.Name = "flpSlideButtons";
            this.flpSlideButtons.Size = new System.Drawing.Size(288, 44);
            this.flpSlideButtons.TabIndex = 0;
            this.flpSlideButtons.WrapContents = false;
            // 
            // btnSaveSlide
            // 
            this.btnSaveSlide.IconGlyph = "\uE74E";
            this.btnSaveSlide.Location = new System.Drawing.Point(0, 3);
            this.btnSaveSlide.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.btnSaveSlide.Name = "btnSaveSlide";
            this.btnSaveSlide.Size = new System.Drawing.Size(100, 36);
            this.btnSaveSlide.TabIndex = 0;
            this.btnSaveSlide.Text = "Save slide";
            this.toolTip.SetToolTip(this.btnSaveSlide, "Save this slide (Ctrl+S)");
            this.btnSaveSlide.Click += new System.EventHandler(this.btnSaveSlide_Click);
            // 
            // btnNewSlide
            // 
            this.btnNewSlide.IconGlyph = "\uE710";
            this.btnNewSlide.Location = new System.Drawing.Point(106, 3);
            this.btnNewSlide.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.btnNewSlide.Name = "btnNewSlide";
            this.btnNewSlide.Size = new System.Drawing.Size(40, 36);
            this.btnNewSlide.TabIndex = 1;
            this.toolTip.SetToolTip(this.btnNewSlide, "New slide");
            this.btnNewSlide.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnNewSlide.Click += new System.EventHandler(this.btnNewSlide_Click);
            // 
            // btnDeleteSlide
            // 
            this.btnDeleteSlide.IconGlyph = "\uE74D";
            this.btnDeleteSlide.Location = new System.Drawing.Point(152, 3);
            this.btnDeleteSlide.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.btnDeleteSlide.Name = "btnDeleteSlide";
            this.btnDeleteSlide.Size = new System.Drawing.Size(40, 36);
            this.btnDeleteSlide.TabIndex = 2;
            this.toolTip.SetToolTip(this.btnDeleteSlide, "Delete the selected slide");
            this.btnDeleteSlide.Variant = LearnSharp.Controls.ButtonVariant.Danger;
            this.btnDeleteSlide.Click += new System.EventHandler(this.btnDeleteSlide_Click);
            // 
            // btnMoveUp
            // 
            this.btnMoveUp.IconGlyph = "\uE70E";
            this.btnMoveUp.Location = new System.Drawing.Point(198, 3);
            this.btnMoveUp.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.btnMoveUp.Name = "btnMoveUp";
            this.btnMoveUp.Size = new System.Drawing.Size(40, 36);
            this.btnMoveUp.TabIndex = 3;
            this.toolTip.SetToolTip(this.btnMoveUp, "Move up");
            this.btnMoveUp.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);
            // 
            // btnMoveDown
            // 
            this.btnMoveDown.IconGlyph = "\uE70D";
            this.btnMoveDown.Location = new System.Drawing.Point(244, 3);
            this.btnMoveDown.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnMoveDown.Name = "btnMoveDown";
            this.btnMoveDown.Size = new System.Drawing.Size(40, 36);
            this.btnMoveDown.TabIndex = 4;
            this.toolTip.SetToolTip(this.btnMoveDown, "Move down");
            this.btnMoveDown.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);
            // 
            // cardPreview
            // 
            this.cardPreview.AutoScroll = true;
            this.cardPreview.Controls.Add(this.lblPreviewCheck);
            this.cardPreview.Controls.Add(this.codePreview);
            this.cardPreview.Controls.Add(this.lblPreviewBody);
            this.cardPreview.Controls.Add(this.lblPreviewTitle);
            this.cardPreview.Controls.Add(this.pnlPreviewType);
            this.cardPreview.Controls.Add(this.lblPreviewCaption);
            this.cardPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPreview.Location = new System.Drawing.Point(304, 0);
            this.cardPreview.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardPreview.Name = "cardPreview";
            this.cardPreview.ShadowDepth = 3;
            this.cardPreview.ShowBorder = true;
            this.cardPreview.Size = new System.Drawing.Size(266, 433);
            this.cardPreview.TabIndex = 1;
            this.cardPreview.Resize += new System.EventHandler(this.cardPreview_Resize);
            // 
            // lblPreviewCheck
            // 
            this.lblPreviewCheck.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewCheck.Location = new System.Drawing.Point(19, 302);
            this.lblPreviewCheck.Name = "lblPreviewCheck";
            this.lblPreviewCheck.UseMnemonic = false;
            this.lblPreviewCheck.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblPreviewCheck.Size = new System.Drawing.Size(228, 60);
            this.lblPreviewCheck.TabIndex = 5;
            this.lblPreviewCheck.Tag = "warning";
            this.lblPreviewCheck.Text = "🤔 Check question";
            // 
            // codePreview
            // 
            this.codePreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.codePreview.Location = new System.Drawing.Point(19, 182);
            this.codePreview.Name = "codePreview";
            this.codePreview.Size = new System.Drawing.Size(228, 120);
            this.codePreview.TabIndex = 4;
            this.codePreview.TabStop = false;
            this.codePreview.Text = "";
            // 
            // lblPreviewBody
            // 
            this.lblPreviewBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewBody.Location = new System.Drawing.Point(19, 122);
            this.lblPreviewBody.Name = "lblPreviewBody";
            this.lblPreviewBody.UseMnemonic = false;
            this.lblPreviewBody.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblPreviewBody.Size = new System.Drawing.Size(228, 60);
            this.lblPreviewBody.TabIndex = 3;
            this.lblPreviewBody.Text = "The text of the slide appears here while you type.";
            // 
            // lblPreviewTitle
            // 
            this.lblPreviewTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewTitle.Location = new System.Drawing.Point(19, 82);
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.UseMnemonic = false;
            this.lblPreviewTitle.Size = new System.Drawing.Size(228, 40);
            this.lblPreviewTitle.TabIndex = 2;
            this.lblPreviewTitle.Tag = "h2";
            this.lblPreviewTitle.Text = "Slide title";
            // 
            // pnlPreviewType
            // 
            this.pnlPreviewType.Controls.Add(this.pillPreviewType);
            this.pnlPreviewType.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPreviewType.Location = new System.Drawing.Point(19, 44);
            this.pnlPreviewType.Name = "pnlPreviewType";
            this.pnlPreviewType.Size = new System.Drawing.Size(228, 38);
            this.pnlPreviewType.TabIndex = 1;
            // 
            // pillPreviewType
            // 
            this.pillPreviewType.Location = new System.Drawing.Point(0, 4);
            this.pillPreviewType.Name = "pillPreviewType";
            this.pillPreviewType.Size = new System.Drawing.Size(110, 26);
            this.pillPreviewType.TabIndex = 0;
            this.pillPreviewType.Text = "💡 Concept";
            // 
            // lblPreviewCaption
            // 
            this.lblPreviewCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblPreviewCaption.Location = new System.Drawing.Point(19, 19);
            this.lblPreviewCaption.Name = "lblPreviewCaption";
            this.lblPreviewCaption.Size = new System.Drawing.Size(228, 25);
            this.lblPreviewCaption.TabIndex = 0;
            this.lblPreviewCaption.Tag = "caption";
            this.lblPreviewCaption.Text = "LIVE PREVIEW";
            // 
            // pnlEditHeader
            // 
            this.pnlEditHeader.Controls.Add(this.btnTabSlides);
            this.pnlEditHeader.Controls.Add(this.btnTabLesson);
            this.pnlEditHeader.Controls.Add(this.lblModeSub);
            this.pnlEditHeader.Controls.Add(this.lblMode);
            this.pnlEditHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditHeader.Location = new System.Drawing.Point(22, 19);
            this.pnlEditHeader.Name = "pnlEditHeader";
            this.pnlEditHeader.Size = new System.Drawing.Size(570, 92);
            this.pnlEditHeader.TabIndex = 0;
            // 
            // btnTabSlides
            // 
            this.btnTabSlides.IconGlyph = "\uE8A1";
            this.btnTabSlides.Location = new System.Drawing.Point(158, 54);
            this.btnTabSlides.Name = "btnTabSlides";
            this.btnTabSlides.Size = new System.Drawing.Size(150, 34);
            this.btnTabSlides.TabIndex = 1;
            this.btnTabSlides.Text = "Slides";
            this.btnTabSlides.Variant = LearnSharp.Controls.ButtonVariant.Ghost;
            this.btnTabSlides.Click += new System.EventHandler(this.btnTabSlides_Click);
            // 
            // btnTabLesson
            // 
            this.btnTabLesson.IconGlyph = "\uE70F";
            this.btnTabLesson.Location = new System.Drawing.Point(0, 54);
            this.btnTabLesson.Name = "btnTabLesson";
            this.btnTabLesson.Size = new System.Drawing.Size(150, 34);
            this.btnTabLesson.TabIndex = 0;
            this.btnTabLesson.Text = "Lesson details";
            this.btnTabLesson.Click += new System.EventHandler(this.btnTabLesson_Click);
            // 
            // lblModeSub
            // 
            this.lblModeSub.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModeSub.Location = new System.Drawing.Point(0, 30);
            this.lblModeSub.Name = "lblModeSub";
            this.lblModeSub.UseMnemonic = false;
            this.lblModeSub.Size = new System.Drawing.Size(570, 22);
            this.lblModeSub.TabIndex = 3;
            this.lblModeSub.Tag = "caption";
            this.lblModeSub.Text = "Fill in the fields and click Save (Ctrl+S).";
            // 
            // lblMode
            // 
            this.lblMode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMode.AutoEllipsis = true;
            this.lblMode.Location = new System.Drawing.Point(0, 0);
            this.lblMode.Name = "lblMode";
            this.lblMode.UseMnemonic = false;
            this.lblMode.Size = new System.Drawing.Size(570, 30);
            this.lblMode.TabIndex = 2;
            this.lblMode.Tag = "h3";
            this.lblMode.Text = "New lesson";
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
            this.toolTip.SetToolTip(this.btnNew, "New lesson");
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
            this.toolTip.SetToolTip(this.btnSave, "Save the lesson (Ctrl+S)");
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
            this.toolTip.SetToolTip(this.btnDelete, "Delete the lesson");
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
            this.txtSearch.PlaceholderText = "Search by title or category...";
            this.txtSearch.Size = new System.Drawing.Size(340, 40);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // ManageLessonsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlPage);
            this.Name = "ManageLessonsForm";
            this.PageKey = "lessons";
            this.Text = "Lessons & Slides";
            this.Load += new System.EventHandler(this.ManageLessonsForm_Load);
            this.pnlPage.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLessons)).EndInit();
            this.cardEdit.ResumeLayout(false);
            this.pnlLessonEditor.ResumeLayout(false);
            this.pnlLessonEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOrderNo)).EndInit();
            this.pnlSlidesEditor.ResumeLayout(false);
            this.pnlSlideList.ResumeLayout(false);
            this.pnlSlideFields.ResumeLayout(false);
            this.pnlSlideFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlides)).EndInit();
            this.flpSlideButtons.ResumeLayout(false);
            this.cardPreview.ResumeLayout(false);
            this.pnlPreviewType.ResumeLayout(false);
            this.pnlEditHeader.ResumeLayout(false);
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
        private System.Windows.Forms.DataGridView dgvLessons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDifficulty;
        private LearnSharp.Controls.CardPanel cardEdit;
        private System.Windows.Forms.Panel pnlEditHeader;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblModeSub;
        private LearnSharp.Controls.RoundedButton btnTabLesson;
        private LearnSharp.Controls.RoundedButton btnTabSlides;
        private System.Windows.Forms.Panel pnlLessonEditor;
        private System.Windows.Forms.Label lblTitle;
        private LearnSharp.Controls.ModernTextBox txtTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.NumericUpDown numOrderNo;
        private System.Windows.Forms.Label lblContent;
        private LearnSharp.Controls.ModernTextBox txtContent;
        private System.Windows.Forms.Label lblCode;
        private LearnSharp.Controls.ModernTextBox txtCode;
        private System.Windows.Forms.Label lblLessonError;
        private System.Windows.Forms.TableLayoutPanel pnlSlidesEditor;
        private System.Windows.Forms.Panel pnlSlideList;
        private System.Windows.Forms.FlowLayoutPanel flpSlideButtons;
        private LearnSharp.Controls.RoundedButton btnSaveSlide;
        private LearnSharp.Controls.RoundedButton btnNewSlide;
        private LearnSharp.Controls.RoundedButton btnDeleteSlide;
        private LearnSharp.Controls.RoundedButton btnMoveUp;
        private LearnSharp.Controls.RoundedButton btnMoveDown;
        private System.Windows.Forms.DataGridView dgvSlides;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlideNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlideType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlideTitle;
        private System.Windows.Forms.Label lblSlideMode;
        private System.Windows.Forms.Panel pnlSlideFields;
        private System.Windows.Forms.Label lblSlideType;
        private System.Windows.Forms.ComboBox cmbSlideType;
        private System.Windows.Forms.Label lblSlideTitle;
        private LearnSharp.Controls.ModernTextBox txtSlideTitle;
        private System.Windows.Forms.Label lblSlideBody;
        private LearnSharp.Controls.ModernTextBox txtSlideBody;
        private System.Windows.Forms.Label lblSlideCode;
        private LearnSharp.Controls.ModernTextBox txtSlideCode;
        private System.Windows.Forms.Label lblCheckQuestion;
        private LearnSharp.Controls.ModernTextBox txtCheckQuestion;
        private System.Windows.Forms.Label lblCheckAnswer;
        private LearnSharp.Controls.ModernTextBox txtCheckAnswer;
        private System.Windows.Forms.Label lblSlideError;
        private LearnSharp.Controls.CardPanel cardPreview;
        private System.Windows.Forms.Label lblPreviewCaption;
        private System.Windows.Forms.Panel pnlPreviewType;
        private LearnSharp.Controls.PillLabel pillPreviewType;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.Label lblPreviewBody;
        private LearnSharp.Controls.CodeViewer codePreview;
        private System.Windows.Forms.Label lblPreviewCheck;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
