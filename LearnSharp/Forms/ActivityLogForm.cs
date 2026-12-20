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
    /// Admin page that shows the ActivityLog table: logins, failed logins, locked accounts,
    /// and every create / update / delete done by an admin. It can be filtered by user,
    /// action and date range. This is an AUDIT TRAIL: it answers "who did what, and when?".
    /// </summary>
    public partial class ActivityLogForm : AdminPageForm
    {
        private readonly ActivityLogRepository logRepository = new ActivityLogRepository();
        private readonly UserRepository userRepository = new UserRepository();

        /// <summary>Creates the page.</summary>
        public ActivityLogForm()
        {
            InitializeComponent();
            dgvLog.AutoGenerateColumns = false;
        }

        private void ActivityLogForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            LoadFilters();
            SetLast30Days();
            LoadLog();
        }

        /// <summary>Fills the user and action ComboBoxes. The first item means "no filter".</summary>
        private void LoadFilters()
        {
            try
            {
                cmbUser.Items.Clear();
                cmbUser.Items.Add("All users");
                foreach (User user in userRepository.GetAll())
                {
                    cmbUser.Items.Add(user);   // shown with User.ToString(): "Full Name (username)"
                }
                cmbUser.SelectedIndex = 0;

                cmbAction.Items.Clear();
                cmbAction.Items.Add("All actions");
                foreach (string action in logRepository.GetActionNames())
                {
                    cmbAction.Items.Add(action);
                }
                cmbAction.SelectedIndex = 0;
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>The default date range: the last 30 days up to today.</summary>
        private void SetLast30Days()
        {
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
        }

        /// <summary>Runs the filtered search and shows the result.</summary>
        private void LoadLog()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The \"From\" date must be before the \"To\" date.", "Check the dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = cmbUser.SelectedItem as User;            // null = "All users"
            int userId = user == null ? 0 : user.Id;
            string action = cmbAction.SelectedIndex > 0 ? cmbAction.SelectedItem.ToString() : "";

            try
            {
                List<ActivityLogEntry> entries = logRepository.Search(userId, action, dtpFrom.Value, dtpTo.Value);
                dgvLog.DataSource = entries;
                lblCount.Text = entries.Count + " entries from " + dtpFrom.Value.ToString("dd MMM yyyy") +
                                " to " + dtpTo.Value.ToString("dd MMM yyyy");
                dgvLog.Visible = entries.Count > 0;
                lblEmpty.Visible = entries.Count == 0;
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            LoadLog();
        }

        /// <summary>Removes all filters again.</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbUser.SelectedIndex = cmbUser.Items.Count > 0 ? 0 : -1;
            cmbAction.SelectedIndex = cmbAction.Items.Count > 0 ? 0 : -1;
            SetLast30Days();
            LoadLog();
        }

        /// <summary>
        /// Rows of deleted users have no username any more (the foreign key is SET NULL),
        /// and failed logins of unknown names have no user at all.
        /// </summary>
        private void dgvLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colUser.Index &&
                (e.Value == null || e.Value.ToString() == ""))
            {
                e.Value = "—";
                e.FormattingApplied = true;
            }
        }

        /// <summary>The action is drawn as a colored badge so problems stand out.</summary>
        private void dgvLog_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index || e.FormattedValue == null)
            {
                return;
            }
            string action = e.FormattedValue.ToString();
            GridStyler.PaintBadgeCell(e, action, GetActionColor(action));
        }

        /// <summary>
        /// Red for security problems, amber for deletes, blue for logins, accent for the rest.
        /// The red check runs first because "LoginFailed" also starts with "Login".
        /// </summary>
        private static Color GetActionColor(string action)
        {
            if (action == ActivityLogger.LoginFailed || action == ActivityLogger.AccountLocked ||
                action == ActivityLogger.AccessDenied)
            {
                return Theme.Danger;
            }
            if (action.EndsWith("Deleted"))
            {
                return Theme.Warning;
            }
            if (action.StartsWith("Login") || action == ActivityLogger.Logout ||
                action == ActivityLogger.AutoLogout || action == ActivityLogger.Registered)
            {
                return Theme.Info;
            }
            if (action == ActivityLogger.QuizCompleted || action == ActivityLogger.BadgeEarned ||
                action == ActivityLogger.SlidesCompleted || action == ActivityLogger.SetupCompleted)
            {
                return Theme.Success;
            }
            return Theme.Accent;
        }
    }
}
