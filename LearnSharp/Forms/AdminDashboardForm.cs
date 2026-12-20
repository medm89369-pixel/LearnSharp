using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// The admin "Overview" page (first page of the admin console): 5 animated stat cards,
    /// the average score per category, the number of quiz attempts per day for the last 30 days
    /// and the newest rows of the activity log.
    /// It inherits AdminPageForm, so a non-admin can never see it (security check in OnLoad).
    /// </summary>
    public partial class AdminDashboardForm : AdminPageForm
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly LessonRepository lessonRepository = new LessonRepository();
        private readonly CategoryRepository categoryRepository = new CategoryRepository();
        private readonly QuestionRepository questionRepository = new QuestionRepository();
        private readonly QuizAttemptRepository attemptRepository = new QuizAttemptRepository();
        private readonly ActivityLogRepository activityLogRepository = new ActivityLogRepository();

        /// <summary>Creates the page.</summary>
        public AdminDashboardForm()
        {
            InitializeComponent();
            dgvRecent.AutoGenerateColumns = false;
            GridStyler.SetEmptyText(dgvRecent, "No activity yet");
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            lblTitle.Text = "Admin console 🛡";
            lblSubtitle.Text = "Welcome back, " + Session.CurrentUser.FullName + ". Here is what happens in LearnSharp.";
            LoadStatistics();
        }

        /// <summary>Reads every number from the repositories and gives it to the cards and charts.</summary>
        private void LoadStatistics()
        {
            try
            {
                DateTime from = DateTime.Today.AddDays(-29);
                DateTime to = DateTime.Today;

                // SetValue animates the number from 0 up to the value (count-up effect)
                statUsers.SetValue(userRepository.Count());
                statUsers.TrendText = userRepository.CountActiveAdmins() + " active admin(s)";
                statLessons.SetValue(lessonRepository.Count());
                statLessons.TrendText = "in " + categoryRepository.GetAll().Count + " categories";
                statLessons.IconColor = Theme.Info;
                statQuestions.SetValue(questionRepository.GetAll().Count);
                statQuestions.TrendText = "multiple choice";
                statQuestions.IconColor = Theme.Warning;
                statAttempts.SetValue(attemptRepository.Count());
                statAttempts.TrendText = "+" + attemptRepository.CountInRange(DateTime.Today.AddDays(-6), to) + " this week";
                statAttempts.IconColor = Theme.Success;
                statAverage.SetValue(attemptRepository.GetOverallAverage());
                statAverage.TrendText = "over all quizzes";
                statAverage.IconColor = Theme.Accent2;

                // EMPTY STATE: the queries return every category / every day with 0, so without any
                // attempts we clear the charts and they show their friendly "No quiz attempts" message.
                if (attemptRepository.Count() > 0)
                {
                    chartCategories.SetData(attemptRepository.GetAverageByCategory());
                }
                else
                {
                    chartCategories.ClearData();
                }
                if (attemptRepository.CountInRange(from, to) > 0)
                {
                    List<KeyValuePair<string, double>> perDay = attemptRepository.GetAttemptsPerDay(from, to);
                    chartAttempts.MaxValue = GetWholeNumberMaximum(perDay);
                    chartAttempts.SetData(perDay);
                }
                else
                {
                    chartAttempts.ClearData();
                }

                dgvRecent.DataSource = activityLogRepository.GetRecent(8);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>
        /// The color of an action badge: red for failures and deletes, green for logins,
        /// accent for created, blue for updates, grey for the rest.
        /// </summary>
        private static Color GetActionColor(string action)
        {
            if (action == ActivityLogger.LoginFailed || action == ActivityLogger.AccountLocked ||
                action == ActivityLogger.AccessDenied || action.EndsWith("Deleted"))
            {
                return Theme.Danger;
            }
            if (action == ActivityLogger.Login || action == ActivityLogger.Registered || action == ActivityLogger.SetupCompleted ||
                action == ActivityLogger.QuizCompleted || action == ActivityLogger.BadgeEarned)
            {
                return Theme.Success;
            }
            if (action.EndsWith("Created"))
            {
                return Theme.Accent;
            }
            if (action.EndsWith("Updated") || action == ActivityLogger.PasswordReset || action == ActivityLogger.PasswordChanged)
            {
                return Theme.Info;
            }
            return Theme.TextMuted;
        }

        /// <summary>
        /// The top of the "attempts per day" axis. The chart draws 4 grid steps, so a multiple of 4
        /// gives whole numbers on every line (0, 1, 2, 3, 4) instead of 1.25, 2.5...
        /// </summary>
        private static double GetWholeNumberMaximum(List<KeyValuePair<string, double>> counts)
        {
            double max = 0;
            foreach (KeyValuePair<string, double> item in counts)
            {
                max = Math.Max(max, item.Value);
            }
            return Math.Max(4, Math.Ceiling(max / 4) * 4);
        }

        private void dgvRecent_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRecent.ClearSelection();
        }

        /// <summary>Empty details are shown as a dash, so the row does not look broken.</summary>
        private void dgvRecent_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colDetails.Index && (e.Value == null || Convert.ToString(e.Value) == ""))
            {
                e.Value = "—";
                e.FormattingApplied = true;
            }
        }

        /// <summary>The Action column is painted as a colored badge.</summary>
        private void dgvRecent_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index || e.Value == null)
            {
                return;
            }
            string action = Convert.ToString(e.Value);
            GridStyler.PaintBadgeCell(e, action, GetActionColor(action));
        }

        private void btnLessons_Click(object sender, EventArgs e)
        {
            Shell.OpenPage("lessons");
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Shell.OpenPage("reports");
        }

        private void lnkActivityLog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Shell.OpenPage("activity");
        }

        /// <summary>The badges use theme colors, so repaint them after a theme change.</summary>
        public override void OnThemeChanged()
        {
            dgvRecent.Invalidate();
        }
    }
}
