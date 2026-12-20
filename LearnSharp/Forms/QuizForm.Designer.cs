namespace LearnSharp.Forms
{
    partial class QuizForm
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
            this.pnlQuiz = new System.Windows.Forms.Panel();
            this.cardQuestion = new LearnSharp.Controls.CardPanel();
            this.pnlQuestion = new System.Windows.Forms.Panel();
            this.optD = new LearnSharp.Controls.OptionCard();
            this.optC = new LearnSharp.Controls.OptionCard();
            this.optB = new LearnSharp.Controls.OptionCard();
            this.optA = new LearnSharp.Controls.OptionCard();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.cardHeader = new LearnSharp.Controls.CardPanel();
            this.ringTimer = new LearnSharp.Controls.CircularProgress();
            this.progressQuiz = new LearnSharp.Controls.LinearProgress();
            this.lblCounter = new System.Windows.Forms.Label();
            this.lblQuizTitle = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnNext = new LearnSharp.Controls.RoundedButton();
            this.btnPrevious = new LearnSharp.Controls.RoundedButton();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.pnlReview = new System.Windows.Forms.Panel();
            this.lblReviewTitle = new System.Windows.Forms.Label();
            this.cardScore = new LearnSharp.Controls.CardPanel();
            this.btnBackToLessons = new LearnSharp.Controls.RoundedButton();
            this.btnRetry = new LearnSharp.Controls.RoundedButton();
            this.pillXp = new LearnSharp.Controls.PillLabel();
            this.lblResultMessage = new System.Windows.Forms.Label();
            this.lblResultInfo = new System.Windows.Forms.Label();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.ringScore = new LearnSharp.Controls.CircularProgress();
            this.tmrCountdown = new System.Windows.Forms.Timer(this.components);
            this.tmrConfetti = new System.Windows.Forms.Timer(this.components);
            this.pnlQuiz.SuspendLayout();
            this.cardQuestion.SuspendLayout();
            this.pnlQuestion.SuspendLayout();
            this.cardHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlResult.SuspendLayout();
            this.cardScore.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlQuiz
            // 
            this.pnlQuiz.Controls.Add(this.cardQuestion);
            this.pnlQuiz.Controls.Add(this.cardHeader);
            this.pnlQuiz.Controls.Add(this.pnlFooter);
            this.pnlQuiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuiz.Location = new System.Drawing.Point(0, 0);
            this.pnlQuiz.Name = "pnlQuiz";
            this.pnlQuiz.Padding = new System.Windows.Forms.Padding(20, 12, 20, 8);
            this.pnlQuiz.Size = new System.Drawing.Size(1040, 690);
            this.pnlQuiz.TabIndex = 0;
            // 
            // cardQuestion
            // 
            this.cardQuestion.Controls.Add(this.pnlQuestion);
            this.cardQuestion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardQuestion.Location = new System.Drawing.Point(20, 132);
            this.cardQuestion.Name = "cardQuestion";
            this.cardQuestion.Padding = new System.Windows.Forms.Padding(28, 20, 28, 16);
            this.cardQuestion.Size = new System.Drawing.Size(1000, 478);
            this.cardQuestion.TabIndex = 2;
            this.cardQuestion.Resize += new System.EventHandler(this.cardQuestion_Resize);
            // 
            // pnlQuestion
            // 
            this.pnlQuestion.AutoScroll = true;
            this.pnlQuestion.Controls.Add(this.optD);
            this.pnlQuestion.Controls.Add(this.optC);
            this.pnlQuestion.Controls.Add(this.optB);
            this.pnlQuestion.Controls.Add(this.optA);
            this.pnlQuestion.Controls.Add(this.lblQuestion);
            this.pnlQuestion.Location = new System.Drawing.Point(34, 23);
            this.pnlQuestion.Name = "pnlQuestion";
            this.pnlQuestion.Size = new System.Drawing.Size(932, 433);
            this.pnlQuestion.TabIndex = 0;
            // 
            // optD
            // 
            this.optD.Letter = "D";
            this.optD.Location = new System.Drawing.Point(0, 270);
            this.optD.Name = "optD";
            this.optD.Size = new System.Drawing.Size(900, 56);
            this.optD.TabIndex = 4;
            this.optD.Text = "Option D";
            this.optD.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // optC
            // 
            this.optC.Letter = "C";
            this.optC.Location = new System.Drawing.Point(0, 204);
            this.optC.Name = "optC";
            this.optC.Size = new System.Drawing.Size(900, 56);
            this.optC.TabIndex = 3;
            this.optC.Text = "Option C";
            this.optC.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // optB
            // 
            this.optB.Letter = "B";
            this.optB.Location = new System.Drawing.Point(0, 138);
            this.optB.Name = "optB";
            this.optB.Size = new System.Drawing.Size(900, 56);
            this.optB.TabIndex = 2;
            this.optB.Text = "Option B";
            this.optB.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // optA
            // 
            this.optA.Location = new System.Drawing.Point(0, 72);
            this.optA.Name = "optA";
            this.optA.Size = new System.Drawing.Size(900, 56);
            this.optA.TabIndex = 1;
            this.optA.Text = "Option A";
            this.optA.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // lblQuestion
            // 
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblQuestion.Location = new System.Drawing.Point(0, 0);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(900, 56);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "1. Question text";
            this.lblQuestion.UseMnemonic = false;
            // 
            // cardHeader
            // 
            this.cardHeader.Controls.Add(this.ringTimer);
            this.cardHeader.Controls.Add(this.progressQuiz);
            this.cardHeader.Controls.Add(this.lblCounter);
            this.cardHeader.Controls.Add(this.lblQuizTitle);
            this.cardHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardHeader.Location = new System.Drawing.Point(20, 12);
            this.cardHeader.Name = "cardHeader";
            this.cardHeader.Size = new System.Drawing.Size(1000, 120);
            this.cardHeader.TabIndex = 1;
            this.cardHeader.Resize += new System.EventHandler(this.cardHeader_Resize);
            // 
            // ringTimer
            // 
            this.ringTimer.Location = new System.Drawing.Point(894, 12);
            this.ringTimer.Name = "ringTimer";
            this.ringTimer.Size = new System.Drawing.Size(86, 86);
            this.ringTimer.SubText = "left";
            this.ringTimer.TabIndex = 3;
            this.ringTimer.Thickness = 7;
            this.ringTimer.Value = 100F;
            // 
            // progressQuiz
            // 
            this.progressQuiz.Location = new System.Drawing.Point(28, 84);
            this.progressQuiz.Name = "progressQuiz";
            this.progressQuiz.Size = new System.Drawing.Size(840, 8);
            this.progressQuiz.TabIndex = 2;
            // 
            // lblCounter
            // 
            this.lblCounter.AutoSize = true;
            this.lblCounter.Location = new System.Drawing.Point(28, 54);
            this.lblCounter.Name = "lblCounter";
            this.lblCounter.Size = new System.Drawing.Size(110, 19);
            this.lblCounter.TabIndex = 1;
            this.lblCounter.Tag = "muted";
            this.lblCounter.Text = "Question 1 of 4";
            // 
            // lblQuizTitle
            // 
            this.lblQuizTitle.AutoEllipsis = true;
            this.lblQuizTitle.Location = new System.Drawing.Point(26, 16);
            this.lblQuizTitle.Name = "lblQuizTitle";
            this.lblQuizTitle.Size = new System.Drawing.Size(840, 32);
            this.lblQuizTitle.TabIndex = 0;
            this.lblQuizTitle.Tag = "h2";
            this.lblQuizTitle.Text = "Quiz";
            this.lblQuizTitle.UseMnemonic = false;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.lblHint);
            this.pnlFooter.Controls.Add(this.btnNext);
            this.pnlFooter.Controls.Add(this.btnPrevious);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(20, 610);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1000, 72);
            this.pnlFooter.TabIndex = 0;
            // 
            // lblHint
            // 
            this.lblHint.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblHint.Location = new System.Drawing.Point(300, 24);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(400, 24);
            this.lblHint.TabIndex = 2;
            this.lblHint.Tag = "caption";
            this.lblHint.Text = "Choose an answer (click, or press 1-4)";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.IconGlyph = "\uE72A";
            this.btnNext.Location = new System.Drawing.Point(846, 14);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(150, 44);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Next";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.IconGlyph = "\uE72B";
            this.btnPrevious.Location = new System.Drawing.Point(4, 14);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(150, 44);
            this.btnPrevious.TabIndex = 0;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // pnlResult
            // 
            this.pnlResult.AutoScroll = true;
            this.pnlResult.Controls.Add(this.pnlReview);
            this.pnlResult.Controls.Add(this.lblReviewTitle);
            this.pnlResult.Controls.Add(this.cardScore);
            this.pnlResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResult.Location = new System.Drawing.Point(0, 0);
            this.pnlResult.Name = "pnlResult";
            this.pnlResult.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlResult.Size = new System.Drawing.Size(1040, 690);
            this.pnlResult.TabIndex = 1;
            this.pnlResult.Visible = false;
            this.pnlResult.Resize += new System.EventHandler(this.pnlResult_Resize);
            // 
            // pnlReview
            // 
            this.pnlReview.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReview.Location = new System.Drawing.Point(20, 316);
            this.pnlReview.Name = "pnlReview";
            this.pnlReview.Size = new System.Drawing.Size(1000, 300);
            this.pnlReview.TabIndex = 2;
            // 
            // lblReviewTitle
            // 
            this.lblReviewTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReviewTitle.Location = new System.Drawing.Point(20, 266);
            this.lblReviewTitle.Name = "lblReviewTitle";
            this.lblReviewTitle.Padding = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.lblReviewTitle.Size = new System.Drawing.Size(1000, 50);
            this.lblReviewTitle.TabIndex = 1;
            this.lblReviewTitle.Tag = "h2";
            this.lblReviewTitle.Text = "Review your answers";
            this.lblReviewTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cardScore
            // 
            this.cardScore.Controls.Add(this.btnBackToLessons);
            this.cardScore.Controls.Add(this.btnRetry);
            this.cardScore.Controls.Add(this.pillXp);
            this.cardScore.Controls.Add(this.lblResultMessage);
            this.cardScore.Controls.Add(this.lblResultInfo);
            this.cardScore.Controls.Add(this.lblResultTitle);
            this.cardScore.Controls.Add(this.ringScore);
            this.cardScore.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardScore.Location = new System.Drawing.Point(20, 12);
            this.cardScore.Name = "cardScore";
            this.cardScore.Size = new System.Drawing.Size(1000, 254);
            this.cardScore.TabIndex = 0;
            this.cardScore.Paint += new System.Windows.Forms.PaintEventHandler(this.cardScore_Paint);
            // 
            // btnBackToLessons
            // 
            this.btnBackToLessons.IconGlyph = "\uE82D";
            this.btnBackToLessons.Location = new System.Drawing.Point(402, 186);
            this.btnBackToLessons.Name = "btnBackToLessons";
            this.btnBackToLessons.Size = new System.Drawing.Size(190, 42);
            this.btnBackToLessons.TabIndex = 1;
            this.btnBackToLessons.Text = "Back to lessons";
            this.btnBackToLessons.Click += new System.EventHandler(this.btnBackToLessons_Click);
            // 
            // btnRetry
            // 
            this.btnRetry.IconGlyph = "\uE72C";
            this.btnRetry.Location = new System.Drawing.Point(248, 186);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(140, 42);
            this.btnRetry.TabIndex = 0;
            this.btnRetry.Text = "Retry";
            this.btnRetry.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // pillXp
            // 
            this.pillXp.Location = new System.Drawing.Point(250, 146);
            this.pillXp.Name = "pillXp";
            this.pillXp.Size = new System.Drawing.Size(110, 26);
            this.pillXp.Solid = true;
            this.pillXp.TabIndex = 5;
            this.pillXp.Text = "+50 XP";
            // 
            // lblResultMessage
            // 
            this.lblResultMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResultMessage.Location = new System.Drawing.Point(250, 104);
            this.lblResultMessage.Name = "lblResultMessage";
            this.lblResultMessage.Size = new System.Drawing.Size(720, 40);
            this.lblResultMessage.TabIndex = 4;
            this.lblResultMessage.Tag = "muted";
            this.lblResultMessage.Text = "Message";
            // 
            // lblResultInfo
            // 
            this.lblResultInfo.AutoSize = true;
            this.lblResultInfo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblResultInfo.Location = new System.Drawing.Point(250, 72);
            this.lblResultInfo.Name = "lblResultInfo";
            this.lblResultInfo.Size = new System.Drawing.Size(180, 21);
            this.lblResultInfo.TabIndex = 3;
            this.lblResultInfo.Text = "3 / 4 correct  ·  75 %";
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Location = new System.Drawing.Point(246, 28);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(160, 37);
            this.lblResultTitle.TabIndex = 2;
            this.lblResultTitle.Tag = "h1";
            this.lblResultTitle.Text = "Great job!";
            // 
            // ringScore
            // 
            this.ringScore.Location = new System.Drawing.Point(36, 26);
            this.ringScore.Name = "ringScore";
            this.ringScore.Size = new System.Drawing.Size(180, 180);
            this.ringScore.TabIndex = 6;
            this.ringScore.Thickness = 14;
            // 
            // tmrCountdown
            // 
            this.tmrCountdown.Interval = 1000;
            this.tmrCountdown.Tick += new System.EventHandler(this.tmrCountdown_Tick);
            // 
            // tmrConfetti
            // 
            this.tmrConfetti.Interval = 15;
            this.tmrConfetti.Tick += new System.EventHandler(this.tmrConfetti_Tick);
            // 
            // QuizForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlQuiz);
            this.Controls.Add(this.pnlResult);
            this.Name = "QuizForm";
            this.PageKey = "learn";
            this.Text = "Quiz";
            this.Load += new System.EventHandler(this.QuizForm_Load);
            this.pnlQuiz.ResumeLayout(false);
            this.cardQuestion.ResumeLayout(false);
            this.pnlQuestion.ResumeLayout(false);
            this.cardHeader.ResumeLayout(false);
            this.cardHeader.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlResult.ResumeLayout(false);
            this.cardScore.ResumeLayout(false);
            this.cardScore.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlQuiz;
        private LearnSharp.Controls.CardPanel cardHeader;
        private System.Windows.Forms.Label lblQuizTitle;
        private System.Windows.Forms.Label lblCounter;
        private LearnSharp.Controls.LinearProgress progressQuiz;
        private LearnSharp.Controls.CircularProgress ringTimer;
        private LearnSharp.Controls.CardPanel cardQuestion;
        private System.Windows.Forms.Panel pnlQuestion;
        private System.Windows.Forms.Label lblQuestion;
        private LearnSharp.Controls.OptionCard optA;
        private LearnSharp.Controls.OptionCard optB;
        private LearnSharp.Controls.OptionCard optC;
        private LearnSharp.Controls.OptionCard optD;
        private System.Windows.Forms.Panel pnlFooter;
        private LearnSharp.Controls.RoundedButton btnPrevious;
        private LearnSharp.Controls.RoundedButton btnNext;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlResult;
        private LearnSharp.Controls.CardPanel cardScore;
        private LearnSharp.Controls.CircularProgress ringScore;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.Label lblResultInfo;
        private System.Windows.Forms.Label lblResultMessage;
        private LearnSharp.Controls.PillLabel pillXp;
        private LearnSharp.Controls.RoundedButton btnRetry;
        private LearnSharp.Controls.RoundedButton btnBackToLessons;
        private System.Windows.Forms.Label lblReviewTitle;
        private System.Windows.Forms.Panel pnlReview;
        private System.Windows.Forms.Timer tmrCountdown;
        private System.Windows.Forms.Timer tmrConfetti;
    }
}
