namespace LearnSharp.Forms
{
    partial class LessonPlayerForm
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.cardSlide = new LearnSharp.Controls.CardPanel();
            this.pnlSlideContent = new System.Windows.Forms.Panel();
            this.pnlCheck = new System.Windows.Forms.Panel();
            this.cardFeedback = new LearnSharp.Controls.CardPanel();
            this.lblFeedbackText = new System.Windows.Forms.Label();
            this.lblFeedbackTitle = new System.Windows.Forms.Label();
            this.btnFalse = new LearnSharp.Controls.RoundedButton();
            this.btnTrue = new LearnSharp.Controls.RoundedButton();
            this.btnCheck = new LearnSharp.Controls.RoundedButton();
            this.txtAnswer = new LearnSharp.Controls.ModernTextBox();
            this.lblCheckQuestion = new System.Windows.Forms.Label();
            this.cardCode = new LearnSharp.Controls.CardPanel();
            this.codeViewer = new LearnSharp.Controls.CodeViewer();
            this.pnlCodeBar = new System.Windows.Forms.Panel();
            this.btnCopy = new LearnSharp.Controls.RoundedButton();
            this.lblCodeCaption = new System.Windows.Forms.Label();
            this.lblBody = new System.Windows.Forms.Label();
            this.lblSlideTitle = new System.Windows.Forms.Label();
            this.pillType = new LearnSharp.Controls.PillLabel();
            this.lblEmoji = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblSlideCounter = new System.Windows.Forms.Label();
            this.pnlDots = new System.Windows.Forms.Panel();
            this.btnTakeQuiz = new LearnSharp.Controls.RoundedButton();
            this.btnNext = new LearnSharp.Controls.RoundedButton();
            this.btnBack = new LearnSharp.Controls.RoundedButton();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlMain.SuspendLayout();
            this.cardSlide.SuspendLayout();
            this.pnlSlideContent.SuspendLayout();
            this.pnlCheck.SuspendLayout();
            this.cardFeedback.SuspendLayout();
            this.cardCode.SuspendLayout();
            this.pnlCodeBar.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.cardSlide);
            this.pnlMain.Controls.Add(this.pnlFooter);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20, 12, 20, 8);
            this.pnlMain.Size = new System.Drawing.Size(1040, 690);
            this.pnlMain.TabIndex = 0;
            // 
            // cardSlide
            // 
            this.cardSlide.Controls.Add(this.pnlSlideContent);
            this.cardSlide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSlide.Location = new System.Drawing.Point(20, 12);
            this.cardSlide.Name = "cardSlide";
            this.cardSlide.Padding = new System.Windows.Forms.Padding(28, 22, 28, 18);
            this.cardSlide.Size = new System.Drawing.Size(1000, 598);
            this.cardSlide.TabIndex = 0;
            this.cardSlide.Resize += new System.EventHandler(this.cardSlide_Resize);
            // 
            // pnlSlideContent
            // 
            this.pnlSlideContent.AutoScroll = true;
            this.pnlSlideContent.Controls.Add(this.pnlCheck);
            this.pnlSlideContent.Controls.Add(this.cardCode);
            this.pnlSlideContent.Controls.Add(this.lblBody);
            this.pnlSlideContent.Controls.Add(this.lblSlideTitle);
            this.pnlSlideContent.Controls.Add(this.pillType);
            this.pnlSlideContent.Controls.Add(this.lblEmoji);
            this.pnlSlideContent.Location = new System.Drawing.Point(34, 25);
            this.pnlSlideContent.Name = "pnlSlideContent";
            this.pnlSlideContent.Size = new System.Drawing.Size(932, 549);
            this.pnlSlideContent.TabIndex = 0;
            // 
            // pnlCheck
            // 
            this.pnlCheck.Controls.Add(this.cardFeedback);
            this.pnlCheck.Controls.Add(this.btnFalse);
            this.pnlCheck.Controls.Add(this.btnTrue);
            this.pnlCheck.Controls.Add(this.btnCheck);
            this.pnlCheck.Controls.Add(this.txtAnswer);
            this.pnlCheck.Controls.Add(this.lblCheckQuestion);
            this.pnlCheck.Location = new System.Drawing.Point(0, 380);
            this.pnlCheck.Name = "pnlCheck";
            this.pnlCheck.Size = new System.Drawing.Size(900, 210);
            this.pnlCheck.TabIndex = 5;
            // 
            // cardFeedback
            // 
            this.cardFeedback.Controls.Add(this.lblFeedbackText);
            this.cardFeedback.Controls.Add(this.lblFeedbackTitle);
            this.cardFeedback.CornerRadius = 10;
            this.cardFeedback.Location = new System.Drawing.Point(0, 108);
            this.cardFeedback.Name = "cardFeedback";
            this.cardFeedback.ShadowDepth = 0;
            this.cardFeedback.ShowBorder = false;
            this.cardFeedback.Size = new System.Drawing.Size(900, 96);
            this.cardFeedback.TabIndex = 5;
            this.cardFeedback.Visible = false;
            // 
            // lblFeedbackText
            // 
            this.lblFeedbackText.Location = new System.Drawing.Point(18, 42);
            this.lblFeedbackText.Name = "lblFeedbackText";
            this.lblFeedbackText.Size = new System.Drawing.Size(864, 44);
            this.lblFeedbackText.TabIndex = 1;
            this.lblFeedbackText.Text = "Explanation";
            this.lblFeedbackText.UseMnemonic = false;
            // 
            // lblFeedbackTitle
            // 
            this.lblFeedbackTitle.AutoSize = true;
            this.lblFeedbackTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblFeedbackTitle.Location = new System.Drawing.Point(16, 12);
            this.lblFeedbackTitle.Name = "lblFeedbackTitle";
            this.lblFeedbackTitle.Size = new System.Drawing.Size(76, 20);
            this.lblFeedbackTitle.TabIndex = 0;
            this.lblFeedbackTitle.Text = "✓ Correct!";
            this.lblFeedbackTitle.UseMnemonic = false;
            // 
            // btnFalse
            // 
            this.btnFalse.Location = new System.Drawing.Point(166, 56);
            this.btnFalse.Name = "btnFalse";
            this.btnFalse.Size = new System.Drawing.Size(150, 44);
            this.btnFalse.TabIndex = 4;
            this.btnFalse.Text = "False";
            this.btnFalse.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnFalse.Click += new System.EventHandler(this.btnFalse_Click);
            // 
            // btnTrue
            // 
            this.btnTrue.Location = new System.Drawing.Point(0, 56);
            this.btnTrue.Name = "btnTrue";
            this.btnTrue.Size = new System.Drawing.Size(150, 44);
            this.btnTrue.TabIndex = 3;
            this.btnTrue.Text = "True";
            this.btnTrue.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnTrue.Click += new System.EventHandler(this.btnTrue_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.IconGlyph = "\uE73E";
            this.btnCheck.Location = new System.Drawing.Point(334, 56);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(130, 40);
            this.btnCheck.TabIndex = 2;
            this.btnCheck.Text = "Check";
            this.btnCheck.Variant = LearnSharp.Controls.ButtonVariant.Success;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // txtAnswer
            // 
            this.txtAnswer.IconGlyph = "\uE70F";
            this.txtAnswer.Location = new System.Drawing.Point(0, 56);
            this.txtAnswer.MaxLength = 60;
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.PlaceholderText = "Type your answer";
            this.txtAnswer.Size = new System.Drawing.Size(320, 40);
            this.txtAnswer.TabIndex = 1;
            this.txtAnswer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAnswer_KeyDown);
            // 
            // lblCheckQuestion
            // 
            this.lblCheckQuestion.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblCheckQuestion.Location = new System.Drawing.Point(0, 0);
            this.lblCheckQuestion.Name = "lblCheckQuestion";
            this.lblCheckQuestion.Size = new System.Drawing.Size(900, 48);
            this.lblCheckQuestion.TabIndex = 0;
            this.lblCheckQuestion.Text = "Check question";
            this.lblCheckQuestion.UseMnemonic = false;
            // 
            // cardCode
            // 
            this.cardCode.Controls.Add(this.codeViewer);
            this.cardCode.Controls.Add(this.pnlCodeBar);
            this.cardCode.CornerRadius = 10;
            this.cardCode.Location = new System.Drawing.Point(0, 190);
            this.cardCode.Name = "cardCode";
            this.cardCode.Padding = new System.Windows.Forms.Padding(16, 8, 16, 12);
            this.cardCode.ShadowDepth = 0;
            this.cardCode.ShowBorder = false;
            this.cardCode.Size = new System.Drawing.Size(900, 180);
            this.cardCode.TabIndex = 4;
            // 
            // codeViewer
            // 
            this.codeViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.codeViewer.Location = new System.Drawing.Point(16, 44);
            this.codeViewer.Name = "codeViewer";
            this.codeViewer.Size = new System.Drawing.Size(868, 124);
            this.codeViewer.TabIndex = 1;
            this.codeViewer.TabStop = false;
            this.codeViewer.Text = "";
            // 
            // pnlCodeBar
            // 
            this.pnlCodeBar.Controls.Add(this.btnCopy);
            this.pnlCodeBar.Controls.Add(this.lblCodeCaption);
            this.pnlCodeBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCodeBar.Location = new System.Drawing.Point(16, 8);
            this.pnlCodeBar.Name = "pnlCodeBar";
            this.pnlCodeBar.Size = new System.Drawing.Size(868, 36);
            this.pnlCodeBar.TabIndex = 0;
            // 
            // btnCopy
            // 
            this.btnCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopy.IconGlyph = "\uE8C8";
            this.btnCopy.Location = new System.Drawing.Point(740, 2);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(128, 30);
            this.btnCopy.TabIndex = 1;
            this.btnCopy.Text = "Copy code";
            this.btnCopy.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // lblCodeCaption
            // 
            this.lblCodeCaption.AutoSize = true;
            this.lblCodeCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblCodeCaption.Location = new System.Drawing.Point(0, 9);
            this.lblCodeCaption.Name = "lblCodeCaption";
            this.lblCodeCaption.Size = new System.Drawing.Size(64, 15);
            this.lblCodeCaption.TabIndex = 0;
            this.lblCodeCaption.Text = "C# CODE";
            // 
            // lblBody
            // 
            this.lblBody.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblBody.Location = new System.Drawing.Point(0, 108);
            this.lblBody.Name = "lblBody";
            this.lblBody.Size = new System.Drawing.Size(900, 70);
            this.lblBody.TabIndex = 3;
            this.lblBody.Text = "Slide text";
            this.lblBody.UseMnemonic = false;
            // 
            // lblSlideTitle
            // 
            this.lblSlideTitle.Location = new System.Drawing.Point(0, 56);
            this.lblSlideTitle.Name = "lblSlideTitle";
            this.lblSlideTitle.Size = new System.Drawing.Size(900, 44);
            this.lblSlideTitle.TabIndex = 2;
            this.lblSlideTitle.Tag = "h1";
            this.lblSlideTitle.Text = "Slide title";
            this.lblSlideTitle.UseMnemonic = false;
            // 
            // pillType
            // 
            this.pillType.Location = new System.Drawing.Point(58, 14);
            this.pillType.Name = "pillType";
            this.pillType.Size = new System.Drawing.Size(90, 24);
            this.pillType.TabIndex = 1;
            this.pillType.Text = "CONCEPT";
            // 
            // lblEmoji
            // 
            this.lblEmoji.Font = new System.Drawing.Font("Segoe UI Emoji", 20F);
            this.lblEmoji.Location = new System.Drawing.Point(0, 0);
            this.lblEmoji.Name = "lblEmoji";
            this.lblEmoji.Size = new System.Drawing.Size(52, 50);
            this.lblEmoji.TabIndex = 0;
            this.lblEmoji.Text = "💡";
            this.lblEmoji.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.lblSlideCounter);
            this.pnlFooter.Controls.Add(this.pnlDots);
            this.pnlFooter.Controls.Add(this.btnTakeQuiz);
            this.pnlFooter.Controls.Add(this.btnNext);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(20, 610);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1000, 72);
            this.pnlFooter.TabIndex = 1;
            // 
            // lblSlideCounter
            // 
            this.lblSlideCounter.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblSlideCounter.Location = new System.Drawing.Point(380, 38);
            this.lblSlideCounter.Name = "lblSlideCounter";
            this.lblSlideCounter.Size = new System.Drawing.Size(240, 22);
            this.lblSlideCounter.TabIndex = 4;
            this.lblSlideCounter.Tag = "muted";
            this.lblSlideCounter.Text = "Slide 1 of 6";
            this.lblSlideCounter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDots
            // 
            this.pnlDots.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlDots.Location = new System.Drawing.Point(300, 14);
            this.pnlDots.Name = "pnlDots";
            this.pnlDots.Size = new System.Drawing.Size(400, 20);
            this.pnlDots.TabIndex = 3;
            this.pnlDots.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDots_Paint);
            // 
            // btnTakeQuiz
            // 
            this.btnTakeQuiz.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTakeQuiz.IconGlyph = "\uE897";
            this.btnTakeQuiz.Location = new System.Drawing.Point(810, 14);
            this.btnTakeQuiz.Name = "btnTakeQuiz";
            this.btnTakeQuiz.Size = new System.Drawing.Size(186, 44);
            this.btnTakeQuiz.TabIndex = 2;
            this.btnTakeQuiz.Text = "Take the quiz";
            this.btnTakeQuiz.Variant = LearnSharp.Controls.ButtonVariant.Success;
            this.btnTakeQuiz.Visible = false;
            this.btnTakeQuiz.Click += new System.EventHandler(this.btnTakeQuiz_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.IconGlyph = "\uE72A";
            this.btnNext.Location = new System.Drawing.Point(856, 14);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(140, 44);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Next";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnBack
            // 
            this.btnBack.IconGlyph = "\uE72B";
            this.btnBack.Location = new System.Drawing.Point(4, 14);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(140, 44);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // LessonPlayerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlMain);
            this.Name = "LessonPlayerForm";
            this.PageKey = "learn";
            this.Text = "Lesson";
            this.Load += new System.EventHandler(this.LessonPlayerForm_Load);
            this.pnlMain.ResumeLayout(false);
            this.cardSlide.ResumeLayout(false);
            this.pnlSlideContent.ResumeLayout(false);
            this.pnlCheck.ResumeLayout(false);
            this.cardFeedback.ResumeLayout(false);
            this.cardFeedback.PerformLayout();
            this.cardCode.ResumeLayout(false);
            this.pnlCodeBar.ResumeLayout(false);
            this.pnlCodeBar.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private LearnSharp.Controls.CardPanel cardSlide;
        private System.Windows.Forms.Panel pnlSlideContent;
        private System.Windows.Forms.Label lblEmoji;
        private LearnSharp.Controls.PillLabel pillType;
        private System.Windows.Forms.Label lblSlideTitle;
        private System.Windows.Forms.Label lblBody;
        private LearnSharp.Controls.CardPanel cardCode;
        private System.Windows.Forms.Panel pnlCodeBar;
        private System.Windows.Forms.Label lblCodeCaption;
        private LearnSharp.Controls.RoundedButton btnCopy;
        private LearnSharp.Controls.CodeViewer codeViewer;
        private System.Windows.Forms.Panel pnlCheck;
        private System.Windows.Forms.Label lblCheckQuestion;
        private LearnSharp.Controls.ModernTextBox txtAnswer;
        private LearnSharp.Controls.RoundedButton btnCheck;
        private LearnSharp.Controls.RoundedButton btnTrue;
        private LearnSharp.Controls.RoundedButton btnFalse;
        private LearnSharp.Controls.CardPanel cardFeedback;
        private System.Windows.Forms.Label lblFeedbackTitle;
        private System.Windows.Forms.Label lblFeedbackText;
        private System.Windows.Forms.Panel pnlFooter;
        private LearnSharp.Controls.RoundedButton btnBack;
        private LearnSharp.Controls.RoundedButton btnNext;
        private LearnSharp.Controls.RoundedButton btnTakeQuiz;
        private System.Windows.Forms.Panel pnlDots;
        private System.Windows.Forms.Label lblSlideCounter;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
