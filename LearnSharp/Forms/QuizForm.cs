using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Models;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// The QUIZ of one lesson: one multiple-choice question at a time.
    ///   - The 4 answers are OptionCards (RadioButtons), so only one can be chosen.
    ///   - Next stays disabled until an answer is chosen; Previous keeps the answers.
    ///   - A countdown ring shows the time left (60 seconds per question for the whole quiz).
    ///   - At the end the attempt is saved, XP and badges are given, and a result screen shows
    ///     the score ring, confetti (75 % or more) and a review of every question.
    /// </summary>
    public partial class QuizForm : PageForm
    {
        /// <summary>Seconds the student gets per question (for the whole quiz together).</summary>
        public const int SecondsPerQuestion = 60;

        private static readonly string[] Letters = { "A", "B", "C", "D" };

        private readonly QuestionRepository questionRepository = new QuestionRepository();
        private readonly QuizAttemptRepository attemptRepository = new QuizAttemptRepository();
        private readonly GamificationService gamificationService = new GamificationService();
        private readonly Lesson lesson;
        private readonly OptionCard[] optionCards;
        private List<Question> questions = new List<Question>();

        private string[] answers = new string[0];   // the chosen letter per question (null = none)
        private int currentIndex;
        private int totalSeconds;
        private int secondsLeft;
        private bool isFinished;
        private bool isShowingQuestion;              // true while we fill the cards (ignore their events)
        private int reviewWidth;
        private double resultPercent;

        // The question panel slides in from the side when the question changes
        private readonly Animation questionAnimation = new Animation();

        // Confetti for a great result: small colored pieces that fall for about 1.5 seconds
        private readonly List<ConfettiPiece> confetti = new List<ConfettiPiece>();
        private readonly Random random = new Random();
        private int confettiTicks;

        /// <summary>One piece of confetti: position, speed, size, rotation and color.</summary>
        private class ConfettiPiece
        {
            public float X;
            public float Y;
            public float SpeedX;
            public float SpeedY;
            public float Size;
            public float Angle;
            public float Spin;
            public Color Color;
        }

        /// <summary>Creates an empty quiz page (used by the Visual Studio Designer).</summary>
        public QuizForm()
        {
            InitializeComponent();
            optionCards = new OptionCard[] { optA, optB, optC, optD };
            questionAnimation.Tick += new EventHandler(this.QuestionAnimation_Tick);
        }

        /// <summary>Creates the quiz for one lesson.</summary>
        public QuizForm(Lesson lesson) : this()
        {
            this.lesson = lesson;
            if (lesson != null)
            {
                Text = "Quiz: " + lesson.Title;
            }
        }

        /// <summary>"Learn › Category › Lesson › Quiz" (POLYMORPHISM: overrides PageForm.Breadcrumb).</summary>
        public override string Breadcrumb
        {
            get
            {
                if (lesson == null)
                {
                    return base.Breadcrumb;
                }
                return "Learn  ›  " + lesson.CategoryName + "  ›  " + lesson.Title + "  ›  Quiz";
            }
        }

        private void QuizForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner || lesson == null)
            {
                return;
            }
            lblQuizTitle.Text = lesson.Title + "  —  Quiz";
            try
            {
                questions = questionRepository.GetByLesson(lesson.Id);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }

            if (questions.Count == 0)
            {
                ShowEmptyState();
                return;
            }
            answers = new string[questions.Count];
            totalSeconds = questions.Count * SecondsPerQuestion;
            secondsLeft = totalSeconds;
            progressQuiz.Maximum = questions.Count;
            UpdateTimer();
            ShowQuestion(0, 0);
            tmrCountdown.Start();
        }

        /// <summary>A size in pixels for the current screen scaling (96 dpi = 100 %).</summary>
        private int S(int pixels)
        {
            return DrawingHelper.Scale(this, pixels);
        }

        /// <summary>A lesson without questions: a friendly message and a way back.</summary>
        private void ShowEmptyState()
        {
            lblCounter.Text = "No questions yet";
            lblQuestion.Text = "This lesson has no quiz questions yet. 🙂\nAn administrator can add them in the admin console.";
            foreach (OptionCard card in optionCards)
            {
                card.Visible = false;
            }
            ringTimer.Visible = false;
            btnPrevious.Visible = false;
            lblHint.Visible = false;
            btnNext.Text = "Back to lessons";
            btnNext.IconGlyph = Theme.IconBook;
            btnNext.Width = S(190);
            btnNext.Left = pnlFooter.ClientSize.Width - btnNext.Width - S(4);
            btnNext.Enabled = true;
            LayoutQuestion();
        }

        // ------------------------------------------------------------------ questions

        /// <summary>Shows question number "index". direction 1 = forward, -1 = back, 0 = no animation.</summary>
        private void ShowQuestion(int index, int direction)
        {
            currentIndex = index;
            Question question = questions[index];

            isShowingQuestion = true;
            lblQuestion.Text = (index + 1) + ".  " + question.QuestionText;
            for (int i = 0; i < optionCards.Length; i++)
            {
                OptionCard card = optionCards[i];
                card.Text = question.GetOptionText(Letters[i]);
                card.Result = OptionResult.None;
                card.Checked = answers[index] == Letters[i];
                // A RadioButton CHECKS ITSELF when it gets the focus. While nothing is chosen we take
                // the cards out of the Tab order, so focus can never land on one and choose "A" by itself.
                card.TabStop = answers[index] != null && card.Checked;
            }
            isShowingQuestion = false;

            lblCounter.Text = "Question " + (index + 1) + " of " + questions.Count;
            progressQuiz.Value = index + 1;
            btnPrevious.Enabled = index > 0;
            bool isLast = index == questions.Count - 1;
            btnNext.Text = isLast ? "Finish" : "Next";
            btnNext.IconGlyph = isLast ? Theme.IconCheck : Theme.IconNext;
            btnNext.Variant = isLast ? ButtonVariant.Success : ButtonVariant.Primary;
            UpdateNextButton();

            // Slide in from the side in 200 ms (or appear at once for the first question)
            if (direction != 0)
            {
                questionAnimation.SetValue(direction);
                questionAnimation.AnimateTo(0f, 200);
            }
            else
            {
                questionAnimation.SetValue(0f);
            }
            pnlQuestion.AutoScrollPosition = new Point(0, 0);
            LayoutQuestion();
        }

        /// <summary>Next is only possible after choosing an answer.</summary>
        private void UpdateNextButton()
        {
            bool answered = answers.Length > 0 && answers[currentIndex] != null;
            btnNext.Enabled = answered;
            lblHint.Text = answered ? "Press Next when you are ready (or →)" : "Choose an answer (click, or press 1-4)";
        }

        /// <summary>One of the 4 cards was checked: remember the letter.</summary>
        private void Option_CheckedChanged(object sender, EventArgs e)
        {
            OptionCard card = (OptionCard)sender;
            if (isShowingQuestion || !card.Checked || isFinished || answers.Length == 0)
            {
                return;
            }
            answers[currentIndex] = card.Letter;
            UpdateNextButton();
        }

        /// <summary>
        /// Places the question and the 4 cards under each other. A card is taller when its
        /// answer text needs two lines.
        /// </summary>
        private void LayoutQuestion()
        {
            int width = pnlQuestion.Width - SystemInformation.VerticalScrollBarWidth - S(4);
            int y = pnlQuestion.AutoScrollPosition.Y;
            lblQuestion.Bounds = new Rectangle(0, y, width, MeasureHeight(lblQuestion.Text, lblQuestion.Font, width));
            y = lblQuestion.Bottom + S(16);

            foreach (OptionCard card in optionCards)
            {
                if (!card.Visible)
                {
                    continue;
                }
                int textWidth = width - S(88);   // the letter circle and the margins take about 88 px
                int height = Math.Max(S(56), MeasureHeight(card.Text, card.Font, textWidth) + S(22));
                card.Bounds = new Rectangle(0, y, width, height);
                y = card.Bottom + S(10);
            }
        }

        /// <summary>How tall a (word-wrapped) text is at the given width.</summary>
        private static int MeasureHeight(string text, Font font, int width)
        {
            Size size = TextRenderer.MeasureText(text, font, new Size(Math.Max(1, width), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            return size.Height + 6;
        }

        private void QuestionAnimation_Tick(object sender, EventArgs e)
        {
            PlaceQuestionPanel();
        }

        /// <summary>The question panel fills the card, shifted by the running animation.</summary>
        private void PlaceQuestionPanel()
        {
            Rectangle area = cardQuestion.DisplayRectangle;
            int offset = (int)(questionAnimation.Value * S(60));
            pnlQuestion.Bounds = new Rectangle(area.X + offset, area.Y, area.Width, area.Height);
        }

        /// <summary>
        /// Keeps the timer ring at the right edge of the header card and makes the title and the
        /// progress bar end before it (so they never overlap at any window size or DPI).
        /// </summary>
        private void cardHeader_Resize(object sender, EventArgs e)
        {
            Rectangle area = cardHeader.DisplayRectangle;
            ringTimer.Location = new Point(area.Right - ringTimer.Width,
                area.Top + (area.Height - ringTimer.Height) / 2);
            int right = ringTimer.Left - S(24);
            lblQuizTitle.Width = Math.Max(S(50), right - lblQuizTitle.Left);
            progressQuiz.Width = Math.Max(S(50), right - progressQuiz.Left);
        }

        private void cardQuestion_Resize(object sender, EventArgs e)
        {
            if (optionCards == null)
            {
                return;   // still inside InitializeComponent (the Designer scales the form)
            }
            PlaceQuestionPanel();
            LayoutQuestion();
        }

        // ------------------------------------------------------------------ buttons and keys

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (questions.Count == 0)
            {
                Shell.OpenPage("learn");
                return;
            }
            GoNext();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            GoPrevious();
        }

        private void GoNext()
        {
            if (isFinished || answers[currentIndex] == null)
            {
                return;   // must answer first
            }
            if (currentIndex == questions.Count - 1)
            {
                FinishQuiz(false);
            }
            else
            {
                ShowQuestion(currentIndex + 1, 1);
            }
        }

        private void GoPrevious()
        {
            if (!isFinished && currentIndex > 0)
            {
                ShowQuestion(currentIndex - 1, -1);
            }
        }

        /// <summary>
        /// Keyboard: 1-4 or A-D choose an answer, ← → move between questions
        /// (POLYMORPHISM: overrides PageForm.HandleShortcut). Not while typing in a text box.
        /// </summary>
        public override bool HandleShortcut(Keys keyData)
        {
            if (isFinished || questions.Count == 0 || IsTypingInTextBox())
            {
                return false;
            }
            int choice = -1;
            if (keyData >= Keys.D1 && keyData <= Keys.D4)
            {
                choice = keyData - Keys.D1;
            }
            else if (keyData >= Keys.NumPad1 && keyData <= Keys.NumPad4)
            {
                choice = keyData - Keys.NumPad1;
            }
            else if (keyData >= Keys.A && keyData <= Keys.D)
            {
                choice = keyData - Keys.A;
            }
            if (choice >= 0)
            {
                optionCards[choice].Checked = true;   // raises CheckedChanged, which saves the answer
                return true;
            }
            if (keyData == Keys.Right)
            {
                GoNext();
                return true;
            }
            if (keyData == Keys.Left)
            {
                GoPrevious();
                return true;
            }
            return false;
        }

        /// <summary>True when the focused control is an editable text box (for example the shell's search box).</summary>
        private bool IsTypingInTextBox()
        {
            Control active = Shell != null ? Shell.ActiveControl : ActiveControl;
            while (active is ContainerControl && ((ContainerControl)active).ActiveControl != null)
            {
                active = ((ContainerControl)active).ActiveControl;
            }
            TextBoxBase box = active as TextBoxBase;
            return box != null && !box.ReadOnly;
        }

        // ------------------------------------------------------------------ countdown

        /// <summary>Once per second: one second less. At 0 the quiz ends by itself.</summary>
        private void tmrCountdown_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            UpdateTimer();
            if (secondsLeft <= 0)
            {
                FinishQuiz(true);
            }
        }

        /// <summary>The ring shows the time left; it turns amber under 30 % and red under 10 %.</summary>
        private void UpdateTimer()
        {
            float percent = totalSeconds > 0 ? secondsLeft * 100f / totalSeconds : 0;
            ringTimer.AnimateTo(percent);
            ringTimer.CenterText = (secondsLeft / 60) + ":" + (secondsLeft % 60).ToString("00");
            if (percent < 10)
            {
                ringTimer.ProgressColor = Theme.Danger;
            }
            else if (percent < 30)
            {
                ringTimer.ProgressColor = Theme.Warning;
            }
            else
            {
                ringTimer.ProgressColor = Theme.Accent;
            }
        }

        // ------------------------------------------------------------------ finishing

        /// <summary>
        /// Counts the correct answers, saves the attempt, gives XP and badges and shows the
        /// result screen. timeUp = true when the countdown reached 0.
        /// </summary>
        private void FinishQuiz(bool timeUp)
        {
            if (isFinished)
            {
                return;
            }
            isFinished = true;
            tmrCountdown.Stop();

            int score = 0;
            for (int i = 0; i < questions.Count; i++)
            {
                if (answers[i] == questions[i].CorrectOption)
                {
                    score++;
                }
            }

            QuizAttempt attempt = new QuizAttempt();
            attempt.UserId = Session.CurrentUser.Id;
            attempt.LessonId = lesson.Id;
            attempt.LessonTitle = lesson.Title;
            attempt.CategoryName = lesson.CategoryName;
            attempt.Score = score;
            attempt.Total = questions.Count;
            attempt.AttemptDate = DateTime.Now;

            int xp = SaveAttempt(attempt);
            ShowResult(attempt, xp, timeUp);
        }

        /// <summary>Saves the attempt, logs it, gives XP and checks badges. Returns the XP earned.</summary>
        private int SaveAttempt(QuizAttempt attempt)
        {
            int xp = 0;
            try
            {
                attemptRepository.Add(attempt);
                ActivityLogger.Log(ActivityLogger.QuizCompleted, attempt.LessonTitle + ": " + attempt.Score + "/" + attempt.Total);
                xp = gamificationService.AwardQuiz(Session.CurrentUser, attempt);
                List<Badge> badges = gamificationService.CheckBadges(Session.CurrentUser);
                Shell.RefreshUserInfo();
                StudentShellForm studentShell = Shell as StudentShellForm;
                if (studentShell != null)
                {
                    studentShell.ShowNewBadges(badges);
                }
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
            return xp;
        }

        /// <summary>The result screen: big score ring, message, XP, confetti and the review list.</summary>
        private void ShowResult(QuizAttempt attempt, int xp, bool timeUp)
        {
            double percent = attempt.Percentage;
            bool passed = GamificationService.IsPassed(percent);
            resultPercent = percent;

            pnlQuiz.Visible = false;
            pnlResult.Visible = true;

            ringScore.ProgressColor = Theme.ScoreColor(percent);
            ringScore.CenterText = percent.ToString("0") + "%";
            ringScore.SubText = attempt.Score + " / " + attempt.Total;
            ringScore.Value = 0;
            ringScore.AnimateTo((float)percent);

            if (percent >= 75)
            {
                lblResultTitle.Text = "Excellent work! 🎉";
            }
            else if (passed)
            {
                lblResultTitle.Text = "Well done, you passed! 👍";
            }
            else
            {
                lblResultTitle.Text = "Keep practicing 💪";
            }
            lblResultInfo.Text = attempt.Score + " / " + attempt.Total + " correct  ·  " + percent.ToString("0") + " %";

            string message = timeUp ? "⏰ Time is up - unanswered questions count as wrong. " : "";
            message += passed
                ? "This lesson counts as completed, so the next lesson of the category is open."
                : "You need " + GamificationService.PassPercentage + " % to pass. Read the slides again and retry.";
            lblResultMessage.Text = message;

            pillXp.Text = xp > 0 ? "+" + xp + " XP" : "No XP this time";
            pillXp.PillColor = xp > 0 ? Theme.Success : Theme.TextMuted;
            pillXp.FitToText();

            reviewWidth = 0;
            BuildReview();
            if (percent >= 75)
            {
                StartConfetti();
            }
            btnBackToLessons.Focus();
        }

        // ------------------------------------------------------------------ review list

        /// <summary>One card per question: ✓ or ✗, the student's answer and (when wrong) the correct one.</summary>
        private void BuildReview()
        {
            int width = pnlReview.ClientSize.Width;
            if (width <= 0 || width == reviewWidth)
            {
                return;
            }
            reviewWidth = width;

            pnlReview.SuspendLayout();
            while (pnlReview.Controls.Count > 0)
            {
                pnlReview.Controls[0].Dispose();
            }
            int y = 0;
            for (int i = 0; i < questions.Count; i++)
            {
                CardPanel card = CreateReviewCard(i, width);
                card.Top = y;
                pnlReview.Controls.Add(card);
                y = card.Bottom + S(4);
            }
            pnlReview.Height = y + S(8);
            ThemeManager.Apply(pnlReview);
            pnlReview.ResumeLayout();
        }

        /// <summary>Creates the review card of question number "index".</summary>
        private CardPanel CreateReviewCard(int index, int width)
        {
            Question question = questions[index];
            string given = answers[index];
            bool correct = given == question.CorrectOption;
            Color color = correct ? Theme.Success : Theme.Danger;

            CardPanel card = new CardPanel();
            card.Width = width;
            card.AccentStripe = color;
            int textLeft = S(30);
            int textWidth = width - S(60);
            int y = S(16);

            Label lblTitle = CreateReviewLabel((correct ? "✓  " : "✗  ") + (index + 1) + ".  " + question.QuestionText,
                Theme.BodyBold, Theme.TextPrimary, textLeft, y, textWidth);
            card.Controls.Add(lblTitle);
            y = lblTitle.Bottom + S(4);

            string givenText = given == null ? "(no answer)" : given + ")  " + question.GetOptionText(given);
            Label lblGiven = CreateReviewLabel("Your answer:  " + givenText, Theme.Body, color, textLeft, y, textWidth);
            card.Controls.Add(lblGiven);
            y = lblGiven.Bottom;

            if (!correct)
            {
                string correctText = question.CorrectOption + ")  " + question.GetOptionText(question.CorrectOption);
                Label lblCorrect = CreateReviewLabel("Correct answer:  " + correctText, Theme.Body, Theme.Success, textLeft, y + S(2), textWidth);
                card.Controls.Add(lblCorrect);
                y = lblCorrect.Bottom;
            }
            card.Height = y + S(22);
            return card;
        }

        /// <summary>A word-wrapped label exactly as tall as its text.</summary>
        private static Label CreateReviewLabel(string text, Font font, Color color, int left, int top, int width)
        {
            Label label = new Label();
            label.AutoSize = false;
            label.UseMnemonic = false;
            label.Font = font;
            label.ForeColor = color;
            label.Text = text;
            label.Bounds = new Rectangle(left, top, width, MeasureHeight(text, font, width));
            return label;
        }

        private void pnlResult_Resize(object sender, EventArgs e)
        {
            if (isFinished)
            {
                BuildReview();
            }
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            Shell.ShowPage(new QuizForm(lesson));
        }

        private void btnBackToLessons_Click(object sender, EventArgs e)
        {
            Shell.OpenPage("learn");
        }

        // ------------------------------------------------------------------ confetti

        /// <summary>Creates 90 pieces above the score card and starts the 15 ms animation timer.</summary>
        private void StartConfetti()
        {
            confetti.Clear();
            for (int i = 0; i < 90; i++)
            {
                ConfettiPiece piece = new ConfettiPiece();
                piece.X = random.Next(0, Math.Max(1, cardScore.Width));
                piece.Y = -random.Next(0, S(120));
                piece.SpeedX = (float)(random.NextDouble() * 3 - 1.5);
                piece.SpeedY = (float)(random.NextDouble() * 3 + 2);
                piece.Size = S(5) + random.Next(0, S(6));
                piece.Angle = random.Next(0, 360);
                piece.Spin = (float)(random.NextDouble() * 16 - 8);
                piece.Color = Theme.GetChartColor(random.Next(0, 6));
                confetti.Add(piece);
            }
            confettiTicks = 0;
            tmrConfetti.Start();
        }

        /// <summary>One animation step: every piece falls a little (with gravity) and turns.</summary>
        private void tmrConfetti_Tick(object sender, EventArgs e)
        {
            confettiTicks++;
            foreach (ConfettiPiece piece in confetti)
            {
                piece.X += piece.SpeedX;
                piece.Y += piece.SpeedY;
                piece.SpeedY += 0.12f;      // gravity: falling gets faster
                piece.Angle += piece.Spin;
            }
            if (confettiTicks > 100)        // 100 ticks x 15 ms = about 1.5 seconds
            {
                tmrConfetti.Stop();
                confetti.Clear();
            }
            cardScore.Invalidate();
        }

        /// <summary>Draws the confetti on the score card (behind its labels and buttons).</summary>
        private void cardScore_Paint(object sender, PaintEventArgs e)
        {
            if (confetti.Count == 0)
            {
                return;
            }
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            foreach (ConfettiPiece piece in confetti)
            {
                g.TranslateTransform(piece.X, piece.Y);
                g.RotateTransform(piece.Angle);
                using (SolidBrush brush = new SolidBrush(piece.Color))
                {
                    g.FillRectangle(brush, -piece.Size / 2, -piece.Size / 4, piece.Size, piece.Size / 2);
                }
                g.ResetTransform();
            }
        }

        // ------------------------------------------------------------------ theme and cleanup

        /// <summary>The review cards and rings use theme colors, so rebuild / recolor them.</summary>
        public override void OnThemeChanged()
        {
            if (isFinished)
            {
                reviewWidth = 0;
                BuildReview();
                ringScore.ProgressColor = Theme.ScoreColor(resultPercent);
            }
            else if (questions.Count > 0)
            {
                UpdateTimer();
            }
        }

        /// <summary>Stops the timers when the page closes (for example when the student leaves the quiz).</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrCountdown.Stop();
            tmrConfetti.Stop();
            questionAnimation.Dispose();
            base.OnFormClosed(e);
        }
    }
}
