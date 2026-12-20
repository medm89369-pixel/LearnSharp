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
    /// The LESSON PLAYER: shows a lesson as a series of short slides (Intro, Concept, Code,
    /// Check, Summary), one at a time, like a presentation.
    ///   - Back / Next buttons and the ← → keys move between slides (with a slide animation).
    ///   - Progress dots and "Slide 3 of 6" show where the student is.
    ///   - Code slides show highlighted code with a "Copy code" button.
    ///   - Check slides ask a small question and give instant ✓ / ✗ feedback; Next stays
    ///     disabled until the student answered.
    ///   - The last slide offers "Take the quiz". Reaching it gives XP (only the first time).
    /// </summary>
    public partial class LessonPlayerForm : PageForm
    {
        private readonly LessonSlideRepository slideRepository = new LessonSlideRepository();
        private readonly GamificationService gamificationService = new GamificationService();
        private readonly Lesson lesson;
        private List<LessonSlide> slides = new List<LessonSlide>();

        // The answer the student gave on each Check slide (null = not answered yet)
        private string[] givenAnswers = new string[0];
        private int currentIndex;
        private bool completionAwarded;

        // Moves the slide content sideways: 1 or -1 = one step away, 0 = in place
        private readonly Animation slideAnimation = new Animation();

        /// <summary>Creates an empty player (used by the Visual Studio Designer).</summary>
        public LessonPlayerForm()
        {
            InitializeComponent();
            slideAnimation.Tick += new EventHandler(this.SlideAnimation_Tick);
        }

        /// <summary>Creates the player for one lesson.</summary>
        public LessonPlayerForm(Lesson lesson) : this()
        {
            this.lesson = lesson;
            if (lesson != null)
            {
                Text = lesson.Title;
            }
        }

        /// <summary>"Learn › Category › Lesson" (POLYMORPHISM: overrides PageForm.Breadcrumb).</summary>
        public override string Breadcrumb
        {
            get
            {
                if (lesson == null)
                {
                    return base.Breadcrumb;
                }
                return "Learn  ›  " + lesson.CategoryName + "  ›  " + lesson.Title;
            }
        }

        private void LessonPlayerForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner || lesson == null)
            {
                return;
            }
            LoadSlides();
            ApplyCustomColors();
            ShowSlide(0, 0);
        }

        /// <summary>A size in pixels for the current screen scaling (96 dpi = 100 %).</summary>
        private int S(int pixels)
        {
            return DrawingHelper.Scale(this, pixels);
        }

        /// <summary>
        /// Reads the slides of the lesson. A lesson without slides still works: we build one
        /// slide from the lesson's own text and code example.
        /// </summary>
        private void LoadSlides()
        {
            try
            {
                slides = slideRepository.GetByLesson(lesson.Id);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
                slides = new List<LessonSlide>();
            }

            if (slides.Count == 0)
            {
                LessonSlide fallback = new LessonSlide();
                fallback.LessonId = lesson.Id;
                fallback.OrderNo = 1;
                fallback.SlideType = "Concept";
                fallback.Title = lesson.Title;
                fallback.Body = lesson.Content;
                fallback.CodeExample = lesson.CodeExample;
                slides.Add(fallback);
            }
            givenAnswers = new string[slides.Count];
        }

        // ------------------------------------------------------------------ showing a slide

        /// <summary>
        /// Shows slide number "index". direction = 1 (came with Next), -1 (came with Back)
        /// or 0 (no animation).
        /// </summary>
        private void ShowSlide(int index, int direction)
        {
            currentIndex = index;
            LessonSlide slide = slides[index];
            bool isCheck = slide.SlideType == "Check";

            lblEmoji.Text = slide.Emoji;
            pillType.Text = slide.SlideType.ToUpper();
            pillType.FitToText();
            lblSlideTitle.Text = slide.Title;
            lblBody.Text = slide.Body;
            lblBody.Visible = !isCheck && !string.IsNullOrWhiteSpace(slide.Body);   // on a Check slide the body is the explanation
            cardCode.Visible = !string.IsNullOrWhiteSpace(slide.CodeExample);
            codeViewer.Code = slide.CodeExample ?? "";
            pnlCheck.Visible = isCheck;
            if (isCheck)
            {
                ShowCheck(slide);
            }
            ApplySlideTypeColor(slide);
            UpdateNavigation();

            // Slide animation: start one step to the side and glide into place in 250 ms
            if (direction != 0)
            {
                slideAnimation.SetValue(direction);
                slideAnimation.AnimateTo(0f, 250);
            }
            else
            {
                slideAnimation.SetValue(0f);
            }

            pnlSlideContent.AutoScrollPosition = new Point(0, 0);
            LayoutSlide();

            if (index == slides.Count - 1)
            {
                AwardCompletion();
            }
        }

        /// <summary>Prepares the Check part: True/False buttons or a text box, plus earlier feedback.</summary>
        private void ShowCheck(LessonSlide slide)
        {
            lblCheckQuestion.Text = slide.CheckQuestion;
            bool trueFalse = slide.IsTrueFalse;
            btnTrue.Visible = trueFalse;
            btnFalse.Visible = trueFalse;
            txtAnswer.Visible = !trueFalse;
            btnCheck.Visible = !trueFalse;

            string given = givenAnswers[currentIndex];
            bool answered = given != null;
            btnCheck.Enabled = !answered;
            txtAnswer.ReadOnly = answered;
            txtAnswer.Text = answered ? given : "";
            txtAnswer.ClearError();
            cardFeedback.Visible = answered;
            if (answered)
            {
                ShowFeedback(slide, given);
            }
            else
            {
                btnTrue.Variant = ButtonVariant.Secondary;
                btnFalse.Variant = ButtonVariant.Secondary;
            }
        }

        /// <summary>Back / Next / Take the quiz, the counter text and the dots.</summary>
        private void UpdateNavigation()
        {
            LessonSlide slide = slides[currentIndex];
            bool isLast = currentIndex == slides.Count - 1;
            bool waitingForAnswer = slide.SlideType == "Check" && givenAnswers[currentIndex] == null;

            btnBack.Enabled = currentIndex > 0;
            btnNext.Visible = !isLast;
            btnNext.Enabled = !waitingForAnswer;
            btnTakeQuiz.Visible = isLast;
            toolTip.SetToolTip(btnNext, waitingForAnswer ? "Answer the question first" : "Next slide (→)");
            lblSlideCounter.Text = "Slide " + (currentIndex + 1) + " of " + slides.Count;
            pnlDots.Invalidate();
        }

        /// <summary>
        /// Places the visible parts of the slide under each other. We do it in code because
        /// the height of the texts depends on the slide (long text = taller label).
        /// </summary>
        private void LayoutSlide()
        {
            // Keep room for a vertical scroll bar, so a long slide never needs a horizontal one
            int width = pnlSlideContent.Width - SystemInformation.VerticalScrollBarWidth - S(4);
            int y = pnlSlideContent.AutoScrollPosition.Y;   // negative when the panel is scrolled

            lblEmoji.Location = new Point(0, y);
            pillType.Location = new Point(lblEmoji.Right + S(6), y + (lblEmoji.Height - pillType.Height) / 2);
            y = y + lblEmoji.Height + S(6);

            lblSlideTitle.Bounds = new Rectangle(0, y, width, MeasureHeight(lblSlideTitle, width));
            y = lblSlideTitle.Bottom + S(10);

            if (lblBody.Visible)
            {
                lblBody.Bounds = new Rectangle(0, y, width, MeasureHeight(lblBody, width));
                y = lblBody.Bottom + S(16);
            }
            if (cardCode.Visible)
            {
                int lines = codeViewer.Code.Split('\n').Length;
                int codeHeight = pnlCodeBar.Height + lines * codeViewer.Font.Height + S(44);
                cardCode.Bounds = new Rectangle(0, y, width, Math.Min(codeHeight, S(360)));
                y = cardCode.Bottom + S(16);
            }
            if (pnlCheck.Visible)
            {
                pnlCheck.Bounds = new Rectangle(0, y, width, LayoutCheck(width));
            }
        }

        /// <summary>Places the parts of the Check area and returns its height.</summary>
        private int LayoutCheck(int width)
        {
            lblCheckQuestion.Bounds = new Rectangle(0, 0, width, MeasureHeight(lblCheckQuestion, width));
            int y = lblCheckQuestion.Bottom + S(8);
            txtAnswer.Location = new Point(0, y);
            btnCheck.Location = new Point(txtAnswer.Right + S(12), y);
            btnTrue.Location = new Point(0, y);
            btnFalse.Location = new Point(btnTrue.Right + S(14), y);
            y = y + btnTrue.Height + S(14);

            if (cardFeedback.Visible)
            {
                int textWidth = width - S(36);
                lblFeedbackText.Width = textWidth;
                lblFeedbackText.Height = MeasureHeight(lblFeedbackText, textWidth);
                cardFeedback.Bounds = new Rectangle(0, y, width, lblFeedbackText.Bottom + S(14));
                y = cardFeedback.Bottom;
            }
            return y + S(8);
        }

        /// <summary>How tall a label must be to show its whole (word-wrapped) text.</summary>
        private static int MeasureHeight(Label label, int width)
        {
            Size size = TextRenderer.MeasureText(label.Text, label.Font, new Size(width, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            return size.Height + DrawingHelper.Scale(label, 6);
        }

        /// <summary>Every slide type has its own color: used by the pill and the stripe of the card.</summary>
        private static Color GetSlideTypeColor(string slideType)
        {
            switch (slideType)
            {
                case "Intro": return Theme.Accent;
                case "Concept": return Theme.Info;
                case "Code": return Theme.Warning;
                case "Check": return Theme.Success;
                default: return Theme.Accent;   // Summary
            }
        }

        private void ApplySlideTypeColor(LessonSlide slide)
        {
            Color color = GetSlideTypeColor(slide.SlideType);
            pillType.PillColor = color;
            cardSlide.AccentStripe = color;
        }

        /// <summary>
        /// Colors the ThemeManager does not know: the dark code card and the tinted feedback box.
        /// Called on load and after every theme change.
        /// </summary>
        private void ApplyCustomColors()
        {
            cardCode.CardColor = Theme.CodeBackground;
            cardCode.ApplyTheme();
            pnlCodeBar.BackColor = Theme.CodeBackground;
            lblCodeCaption.ForeColor = Theme.CodeComment;
            lblBody.ForeColor = Theme.TextPrimary;
            lblCheckQuestion.ForeColor = Theme.TextPrimary;
        }

        // ------------------------------------------------------------------ Check slides

        private void btnTrue_Click(object sender, EventArgs e)
        {
            CheckAnswer("True");
        }

        private void btnFalse_Click(object sender, EventArgs e)
        {
            CheckAnswer("False");
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            CheckTypedAnswer();
        }

        /// <summary>Enter in the answer box = click on Check.</summary>
        private void txtAnswer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // no "ding" sound
                CheckTypedAnswer();
            }
        }

        private void CheckTypedAnswer()
        {
            if (Validator.IsEmpty(txtAnswer.Text))
            {
                txtAnswer.ErrorText = "Type an answer first";
                return;
            }
            CheckAnswer(txtAnswer.Text.Trim());
        }

        /// <summary>Remembers the answer, shows ✓ / ✗ with the explanation and unlocks Next.</summary>
        private void CheckAnswer(string answer)
        {
            if (givenAnswers[currentIndex] != null)
            {
                return;   // already answered
            }
            givenAnswers[currentIndex] = answer;
            ShowCheck(slides[currentIndex]);
            UpdateNavigation();
            LayoutSlide();
            if (btnNext.Visible)
            {
                btnNext.Focus();
            }
        }

        /// <summary>Fills the feedback box: green when correct, red with the right answer when not.</summary>
        private void ShowFeedback(LessonSlide slide, string given)
        {
            bool correct = slide.IsCorrectAnswer(given);
            Color color = correct ? Theme.Success : Theme.Danger;
            cardFeedback.CardColor = Theme.Blend(Theme.Surface, color, Theme.IsDark ? 0.22f : 0.12f);
            cardFeedback.ApplyTheme();
            lblFeedbackTitle.ForeColor = color;
            lblFeedbackText.ForeColor = Theme.TextPrimary;
            lblFeedbackTitle.Text = correct ? "✓  Correct!" : "✗  Not quite — the answer is " + slide.CheckAnswer;
            lblFeedbackText.Text = slide.Body;
            // Color the True/False buttons: the right answer green, a wrong choice red.
            // (We do not disable them, because a disabled button is grey and hides these colors;
            // CheckAnswer simply ignores a second click.)
            btnTrue.Variant = GetChoiceVariant(slide, "True", given);
            btnFalse.Variant = GetChoiceVariant(slide, "False", given);
        }

        /// <summary>Green for the correct choice, red for a wrong choice the student made, else normal.</summary>
        private static ButtonVariant GetChoiceVariant(LessonSlide slide, string choice, string given)
        {
            if (slide.IsCorrectAnswer(choice))
            {
                return ButtonVariant.Success;
            }
            return choice == given ? ButtonVariant.Danger : ButtonVariant.Secondary;
        }

        // ------------------------------------------------------------------ navigation

        private void btnNext_Click(object sender, EventArgs e)
        {
            GoNext();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            GoBack();
        }

        private void GoNext()
        {
            if (currentIndex < slides.Count - 1 && btnNext.Enabled)
            {
                ShowSlide(currentIndex + 1, 1);
            }
        }

        private void GoBack()
        {
            if (currentIndex > 0)
            {
                ShowSlide(currentIndex - 1, -1);
            }
        }

        private void btnTakeQuiz_Click(object sender, EventArgs e)
        {
            Shell.ShowPage(new QuizForm(lesson));
        }

        /// <summary>
        /// ← and → move between slides (POLYMORPHISM: overrides PageForm.HandleShortcut).
        /// Not while the student is typing, because then the arrows move the text cursor.
        /// </summary>
        public override bool HandleShortcut(Keys keyData)
        {
            if (lesson == null || IsTypingInTextBox())
            {
                return false;
            }
            if (keyData == Keys.Right)
            {
                GoNext();
                return true;
            }
            if (keyData == Keys.Left)
            {
                GoBack();
                return true;
            }
            return false;
        }

        /// <summary>True when the focused control is an editable text box (ours or the shell's search box).</summary>
        private bool IsTypingInTextBox()
        {
            Control active = Shell != null ? Shell.ActiveControl : ActiveControl;
            // Containers (the page, a ModernTextBox...) remember their own focused child: follow it down
            while (active is ContainerControl && ((ContainerControl)active).ActiveControl != null)
            {
                active = ((ContainerControl)active).ActiveControl;
            }
            TextBoxBase box = active as TextBoxBase;
            return box != null && !box.ReadOnly;
        }

        /// <summary>One animation step: move the content from the side back to its place.</summary>
        private void SlideAnimation_Tick(object sender, EventArgs e)
        {
            PlaceSlideContent();
        }

        /// <summary>The content panel fills the card, shifted by the running animation.</summary>
        private void PlaceSlideContent()
        {
            Rectangle area = cardSlide.DisplayRectangle;
            int offset = (int)(slideAnimation.Value * S(80));
            pnlSlideContent.Bounds = new Rectangle(area.X + offset, area.Y, area.Width, area.Height);
        }

        private void cardSlide_Resize(object sender, EventArgs e)
        {
            PlaceSlideContent();
            if (slides.Count > 0)
            {
                LayoutSlide();
            }
        }

        // ------------------------------------------------------------------ XP and copy

        /// <summary>
        /// The student reached the last slide: give XP for the slides (the service makes sure
        /// this happens only once per lesson), check the badges and update the top bar.
        /// </summary>
        private void AwardCompletion()
        {
            if (completionAwarded || Session.CurrentUser == null)
            {
                return;
            }
            completionAwarded = true;
            try
            {
                int xp = gamificationService.AwardSlidesCompleted(Session.CurrentUser, lesson, slides.Count);
                List<Badge> badges = gamificationService.CheckBadges(Session.CurrentUser);
                if (xp > 0)
                {
                    ToastNotification.Show("Lesson finished 🎉", "+" + xp + " XP for " + slides.Count + " slides. Now try the quiz!", ToastType.Success);
                }
                if (Shell != null)
                {
                    Shell.RefreshUserInfo();
                }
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
        }

        /// <summary>Copies the code of the slide to the clipboard, so it can be pasted into Visual Studio.</summary>
        private void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(codeViewer.Code.Replace("\n", Environment.NewLine));
                ToastNotification.Show("Code copied to the clipboard", ToastType.Success);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                // Another program is using the clipboard right now
                ToastNotification.Show("Could not copy - please try again", ToastType.Error);
            }
        }

        // ------------------------------------------------------------------ painting and theme

        /// <summary>
        /// Draws the progress dots: the current slide is a wide pill, slides already seen are
        /// accent colored, the rest are grey.
        /// </summary>
        private void pnlDots_Paint(object sender, PaintEventArgs e)
        {
            int count = slides.Count;
            if (count == 0)
            {
                return;
            }
            Graphics g = e.Graphics;
            DrawingHelper.SetHighQuality(g);
            int dot = S(8);
            int wide = S(24);
            int gap = S(7);
            int total = (count - 1) * (dot + gap) + wide;
            int x = (pnlDots.Width - total) / 2;
            int y = (pnlDots.Height - dot) / 2;

            for (int i = 0; i < count; i++)
            {
                int width = i == currentIndex ? wide : dot;
                Color color = i == currentIndex ? Theme.Accent : (i < currentIndex ? Theme.WithAlpha(Theme.Accent, 120) : Theme.Border);
                DrawingHelper.FillRounded(g, color, new RectangleF(x, y, width, dot), dot / 2f);
                x = x + width + gap;
            }
        }

        /// <summary>Re-colors the code card, the feedback box and the slide color after a theme change.</summary>
        public override void OnThemeChanged()
        {
            if (lesson == null || slides.Count == 0)
            {
                return;
            }
            ApplyCustomColors();
            LessonSlide slide = slides[currentIndex];
            ApplySlideTypeColor(slide);
            if (givenAnswers[currentIndex] != null)
            {
                ShowFeedback(slide, givenAnswers[currentIndex]);
            }
            pnlDots.Invalidate();
        }

        /// <summary>Stops the animation timer when the page closes.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            slideAnimation.Dispose();
            base.OnFormClosed(e);
        }
    }
}
