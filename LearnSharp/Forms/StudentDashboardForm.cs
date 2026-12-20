using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Models;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// The student's Home page: a greeting, 4 animated stat cards, the course completion ring,
    /// a line chart of the scores over time, a bar chart per category, the "Continue learning"
    /// card and the most recent quiz attempts.
    /// EMPTY STATE: a brand-new student (no quizzes yet) sees a "Start your first lesson" card,
    /// charts with a friendly message and stat cards that show 0 - never an error.
    /// </summary>
    public partial class StudentDashboardForm : PageForm
    {
        private readonly QuizAttemptRepository attemptRepository = new QuizAttemptRepository();
        private readonly LearningPathService learningPathService = new LearningPathService();
        private LessonProgress nextLesson;

        /// <summary>Creates the page.</summary>
        public StudentDashboardForm()
        {
            InitializeComponent();
            dgvRecent.AutoGenerateColumns = false;
            GridStyler.SetEmptyText(dgvRecent, "No quizzes yet. Your results will appear here.");
        }

        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            ShowGreeting();
            LoadStatistics();
        }

        /// <summary>"Good morning / afternoon / evening" depending on the clock.</summary>
        private void ShowGreeting()
        {
            User user = Session.CurrentUser;
            int hour = DateTime.Now.Hour;
            string partOfDay = hour < 12 ? "Good morning" : (hour < 18 ? "Good afternoon" : "Good evening");
            string firstName = user.FullName.Split(' ')[0];
            lblGreeting.Text = partOfDay + ", " + firstName + " 👋";
            if (user.Xp == 0)   // nothing learned yet: a brand-new student
            {
                lblGreetingSub.Text = "Welcome to LearnSharp! Your first lesson takes about 5 minutes.";
            }
            else if (user.StreakDays > 1)
            {
                lblGreetingSub.Text = "🔥 You are on a " + user.StreakDays + "-day streak. Keep it up!";
            }
            else
            {
                lblGreetingSub.Text = "Ready for today's lesson? Every day counts.";
            }
        }

        /// <summary>Reads all numbers and gives them to the cards and charts.</summary>
        private void LoadStatistics()
        {
            int userId = Session.CurrentUser.Id;
            try
            {
                List<LessonProgress> path = learningPathService.GetPath(userId);
                int completed = LearningPathService.CountCompleted(path);
                int quizzes = attemptRepository.CountForUser(userId);
                List<QuizAttempt> lastWeek = attemptRepository.GetByUser(userId, DateTime.Today.AddDays(-6), DateTime.Today, 0);

                statLessons.SetValue(completed);
                statLessons.TrendText = "of " + path.Count + " lessons";
                statAverage.SetValue(attemptRepository.GetAverageForUser(userId));
                statAverage.TrendText = quizzes > 0 ? "over all your quizzes" : "no quizzes yet";
                statQuizzes.SetValue(quizzes);
                statQuizzes.TrendText = "+" + lastWeek.Count + " this week";
                statQuizzes.IconColor = Theme.Success;
                ShowBestCategory(userId);

                double percent = path.Count > 0 ? completed * 100.0 / path.Count : 0;
                ringCompletion.Value = 0;
                ringCompletion.AnimateTo((float)percent);
                lblCompletionInfo.Text = completed + " of " + path.Count + " lessons passed";

                ShowScoresOverTime(userId);
                // The query lists EVERY category (0 when there are no attempts), so with no quizzes we
                // clear the chart to show its empty-state message instead of a row of empty bars.
                if (quizzes > 0)
                {
                    chartCategories.SetData(attemptRepository.GetAverageByCategoryForUser(userId));
                }
                else
                {
                    chartCategories.ClearData();
                }
                ShowNextLesson(path, quizzes == 0 && completed == 0);
                ShowRecentAttempts(userId);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>The category with the highest average (shown as text in the stat card).</summary>
        private void ShowBestCategory(int userId)
        {
            List<KeyValuePair<string, double>> averages = attemptRepository.GetAverageByCategoryForUser(userId);
            statBestCategory.IconColor = Theme.Warning;
            if (averages.Count == 0)
            {
                statBestCategory.DisplayText = "—";
                statBestCategory.TrendText = "take a quiz first";
                return;
            }
            KeyValuePair<string, double> best = averages[0];
            foreach (KeyValuePair<string, double> item in averages)
            {
                if (item.Value > best.Value)
                {
                    best = item;
                }
            }
            statBestCategory.DisplayText = best.Key;
            statBestCategory.TrendText = "average " + best.Value.ToString("0.#") + " %";
        }

        /// <summary>The line chart: every attempt (oldest first) as one point.</summary>
        private void ShowScoresOverTime(int userId)
        {
            List<QuizAttempt> attempts = attemptRepository.GetByUser(userId, DateTime.Today.AddYears(-5), DateTime.Today, 0);
            attempts.Reverse();   // the repository returns newest first; the chart needs oldest first
            List<KeyValuePair<string, double>> points = new List<KeyValuePair<string, double>>();
            foreach (QuizAttempt attempt in attempts)
            {
                points.Add(new KeyValuePair<string, double>(attempt.AttemptDate.ToString("dd MMM"), attempt.Percentage));
            }
            chartScores.SetData(points);
        }

        /// <summary>
        /// The gradient card with the suggested next lesson. For a new student (isNewStudent)
        /// it becomes the welcome card "Start your first lesson".
        /// </summary>
        private void ShowNextLesson(List<LessonProgress> path, bool isNewStudent)
        {
            nextLesson = null;
            foreach (LessonProgress item in path)
            {
                if (item.IsNext)
                {
                    nextLesson = item;
                }
            }
            if (nextLesson == null)
            {
                lblContinueCaption.Text = "ALL DONE";
                lblNextLesson.Text = "Course completed 🎉";
                lblNextInfo.Text = "You passed every lesson. Retake quizzes to beat your scores!";
                btnContinue.Text = "Open courses";
                return;
            }
            if (isNewStudent)
            {
                lblContinueCaption.Text = "START HERE";
                lblNextLesson.Text = "Start your first lesson";
                lblNextInfo.Text = nextLesson.Lesson.Title + "  ·  " + nextLesson.Lesson.Difficulty + "  ·  short slides, then a 4-question quiz";
                btnContinue.Text = "Start lesson";
                return;
            }
            lblNextLesson.Text = nextLesson.Lesson.Title;
            lblNextInfo.Text = nextLesson.Lesson.CategoryName + "  ·  " + nextLesson.Lesson.Difficulty +
                (nextLesson.BestScore >= 0 ? "  ·  best score " + nextLesson.BestScore.ToString("0") + " %" : "  ·  not started yet");
        }

        /// <summary>The last 5 quiz attempts.</summary>
        private void ShowRecentAttempts(int userId)
        {
            List<QuizAttempt> attempts = attemptRepository.GetByUser(userId, DateTime.Today.AddYears(-5), DateTime.Today, 0);
            if (attempts.Count > 5)
            {
                attempts = attempts.GetRange(0, 5);
            }
            dgvRecent.DataSource = attempts;
        }

        private void dgvRecent_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRecent.ClearSelection();
        }

        /// <summary>The score column is painted as a colored badge (green / amber / red).</summary>
        private void dgvRecent_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colScore.Index || e.Value == null)
            {
                return;
            }
            double percentage = Convert.ToDouble(e.Value);
            GridStyler.PaintBadgeCell(e, percentage.ToString("0") + " %", Theme.ScoreColor(percentage));
        }

        /// <summary>Opens the next lesson in the slide player (or the course map when all are done).</summary>
        private void btnContinue_Click(object sender, EventArgs e)
        {
            if (nextLesson == null)
            {
                Shell.OpenPage("learn");
                return;
            }
            Shell.ShowPage(new LessonPlayerForm(nextLesson.Lesson));
        }

        /// <summary>The badges in the grid use theme colors, so repaint them.</summary>
        public override void OnThemeChanged()
        {
            dgvRecent.Invalidate();
        }
    }
}
