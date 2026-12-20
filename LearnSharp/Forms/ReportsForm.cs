using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// Admin reports for a chosen period (From / To): summary cards, average score per category
    /// (bar chart), attempts per day (line chart), passed vs failed and users by role (donut charts),
    /// the top students and the hardest lessons. Everything can be exported to Excel (one sheet per
    /// table) or printed / saved as PDF, charts included.
    /// </summary>
    public partial class ReportsForm : AdminPageForm
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly LessonRepository lessonRepository = new LessonRepository();
        private readonly QuizAttemptRepository attemptRepository = new QuizAttemptRepository();
        private readonly ExportService exportService = new ExportService();

        // The data shown now, kept for the Excel and print buttons
        private List<KeyValuePair<string, double>> categoryAverages = new List<KeyValuePair<string, double>>();
        private List<KeyValuePair<string, double>> attemptsPerDay = new List<KeyValuePair<string, double>>();
        private List<KeyValuePair<string, double>> passFail = new List<KeyValuePair<string, double>>();
        private List<KeyValuePair<string, double>> usersByRole = new List<KeyValuePair<string, double>>();
        private DataTable topStudents = new DataTable("Top Students");
        private DataTable hardestLessons = new DataTable("Hardest Lessons");
        private DateTime reportFrom;
        private DateTime reportTo;

        /// <summary>Creates the page.</summary>
        public ReportsForm()
        {
            InitializeComponent();
            // The columns are defined in the Designer; DataPropertyName = the DataTable column name
            dgvTopStudents.AutoGenerateColumns = false;
            dgvHardest.AutoGenerateColumns = false;
            GridStyler.SetEmptyText(dgvTopStudents, "No data yet: no student took a quiz in this period.");
            GridStyler.SetEmptyText(dgvHardest, "No data yet");
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            dtpFrom.Value = DateTime.Today.AddDays(-29);
            dtpTo.Value = DateTime.Today;
            LoadReport();
        }

        /// <summary>Checks the dates, then reads every number for the period and refreshes ALL charts and tables.</summary>
        private void LoadReport()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date must be before the 'To' date.", "Reports",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            reportFrom = dtpFrom.Value.Date;
            reportTo = dtpTo.Value.Date;
            int days = (int)(reportTo - reportFrom).TotalDays + 1;
            lblRange.Text = "Showing " + days + (days == 1 ? " day" : " days") + ": " +
                reportFrom.ToString("dd MMM yyyy") + " – " + reportTo.ToString("dd MMM yyyy");

            try
            {
                ShowSummary();
                ShowCharts();
                ShowTables();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>The 4 stat cards at the top.</summary>
        private void ShowSummary()
        {
            statUsers.SetValue(userRepository.Count());
            statUsers.TrendText = "all accounts";
            statLessons.SetValue(lessonRepository.Count());
            statLessons.TrendText = "in the course";
            statLessons.IconColor = Theme.Info;
            statAttempts.SetValue(attemptRepository.CountInRange(reportFrom, reportTo));
            statAttempts.TrendText = "quizzes taken";
            statAttempts.IconColor = Theme.Success;
            statAverage.SetValue(attemptRepository.GetAverageInRange(reportFrom, reportTo));
            statAverage.TrendText = "score in this period";
            statAverage.IconColor = Theme.Accent2;
        }

        /// <summary>Bar, line and both donut charts.</summary>
        private void ShowCharts()
        {
            // The lists are still filled (every category / day with 0) so the Excel export has rows,
            // but with no attempts in the period the charts show their empty-state message instead.
            bool hasAttempts = attemptRepository.CountInRange(reportFrom, reportTo) > 0;
            categoryAverages = attemptRepository.GetAverageByCategory(reportFrom, reportTo);
            attemptsPerDay = attemptRepository.GetAttemptsPerDay(reportFrom, reportTo);
            chartAttempts.MaxValue = GetWholeNumberMaximum(attemptsPerDay);
            if (hasAttempts)
            {
                chartCategories.SetData(categoryAverages);
                chartAttempts.SetData(attemptsPerDay);
            }
            else
            {
                chartCategories.ClearData();
                chartAttempts.ClearData();
            }

            passFail = attemptRepository.GetPassFail(reportFrom, reportTo);
            double passed = passFail[0].Value;
            double total = passFail[0].Value + passFail[1].Value;
            chartPassFail.SetColors(new Color[] { Theme.Success, Theme.Danger });
            chartPassFail.CenterText = total > 0 ? (passed * 100 / total).ToString("0") + " %" : "—";
            // An empty list shows the chart's "empty state" message instead of an empty ring
            chartPassFail.SetData(total > 0 ? passFail : new List<KeyValuePair<string, double>>());

            usersByRole = userRepository.CountByRole();
            chartRoles.SetColors(new Color[] { Theme.Accent, Theme.Warning });
            chartRoles.CenterText = "";   // empty = the total number of users
            chartRoles.SetData(usersByRole);
        }

        /// <summary>The two DataGridViews (bound to DataTables).</summary>
        private void ShowTables()
        {
            topStudents = attemptRepository.GetTopStudents(10, reportFrom, reportTo);
            dgvTopStudents.DataSource = topStudents;
            hardestLessons = attemptRepository.GetHardestLessons(5, reportFrom, reportTo);
            dgvHardest.DataSource = hardestLessons;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        // ---------------- Badges in the grids ----------------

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

        private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ((DataGridView)sender).ClearSelection();
        }

        /// <summary>Rank 1, 2, 3 get "medal" colors; the average is a green / amber / red badge.</summary>
        private void dgvTopStudents_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }
            if (e.ColumnIndex == colRank.Index)
            {
                int rank = Convert.ToInt32(e.Value);
                GridStyler.PaintBadgeCell(e, "#" + rank, GetRankColor(rank));
            }
            else if (e.ColumnIndex == colAverage.Index)
            {
                PaintPercentBadge(e);
            }
        }

        private void dgvHardest_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colLessonAverage.Index && e.Value != null && e.Value != DBNull.Value)
            {
                PaintPercentBadge(e);
            }
        }

        /// <summary>Gold-like for 1st, blue for 2nd, the second accent for 3rd, grey for the rest.</summary>
        private static Color GetRankColor(int rank)
        {
            if (rank == 1)
            {
                return Theme.Warning;
            }
            if (rank == 2)
            {
                return Theme.Info;
            }
            if (rank == 3)
            {
                return Theme.Accent2;
            }
            return Theme.TextMuted;
        }

        private static void PaintPercentBadge(DataGridViewCellPaintingEventArgs e)
        {
            double percentage = Convert.ToDouble(e.Value);
            GridStyler.PaintBadgeCell(e, percentage.ToString("0.#") + " %", Theme.ScoreColor(percentage));
        }

        // ---------------- Export and print ----------------

        /// <summary>The summary as text lines (printed at the top of the report).</summary>
        private List<string> GetSummaryLines()
        {
            List<string> lines = new List<string>();
            lines.Add("Period: " + reportFrom.ToString("dd.MM.yyyy") + " - " + reportTo.ToString("dd.MM.yyyy"));
            lines.Add("Total users: " + statUsers.Value.ToString("0"));
            lines.Add("Total lessons: " + statLessons.Value.ToString("0"));
            lines.Add("Quiz attempts in period: " + statAttempts.Value.ToString("0"));
            lines.Add("Average score in period: " + statAverage.Value.ToString("0.#") + " %");
            lines.Add("Pass rate (50 % or more): " + chartPassFail.CenterText);
            return lines;
        }

        /// <summary>The "Summary" sheet: two columns, Metric and Value.</summary>
        private DataTable BuildSummaryTable()
        {
            DataTable table = new DataTable("Summary");
            table.Columns.Add("Metric", typeof(string));
            table.Columns.Add("Value", typeof(string));
            foreach (string line in GetSummaryLines())
            {
                int colon = line.IndexOf(':');
                table.Rows.Add(line.Substring(0, colon), line.Substring(colon + 1).Trim());
            }
            foreach (KeyValuePair<string, double> item in passFail)
            {
                table.Rows.Add(item.Key + " attempts", item.Value.ToString("0"));
            }
            foreach (KeyValuePair<string, double> item in usersByRole)
            {
                table.Rows.Add(item.Key, item.Value.ToString("0"));
            }
            return table;
        }

        /// <summary>Turns chart data (label + number) into a small two-column table.</summary>
        private static DataTable PairsToTable(string tableName, string labelColumn, string valueColumn,
            List<KeyValuePair<string, double>> pairs)
        {
            DataTable table = new DataTable(tableName);
            table.Columns.Add(labelColumn, typeof(string));
            table.Columns.Add(valueColumn, typeof(double));
            foreach (KeyValuePair<string, double> item in pairs)
            {
                table.Rows.Add(item.Key, Math.Round(item.Value, 1));
            }
            return table;
        }

        /// <summary>Exports 5 sheets (summary, categories, attempts per day, top students, hardest lessons).</summary>
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            saveFileDialog.FileName = "LearnSharp_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<DataTable> tables = new List<DataTable>();
                tables.Add(BuildSummaryTable());
                tables.Add(PairsToTable("Category Averages", "Category", "Average %", categoryAverages));
                tables.Add(PairsToTable("Attempts per Day", "Day", "Attempts", attemptsPerDay));
                tables.Add(topStudents.Copy());       // Copy() keeps the TableName "Top Students"
                tables.Add(hardestLessons.Copy());
                exportService.ExportToExcel(saveFileDialog.FileName, "LearnSharp Report", tables);
                ToastNotification.Show("Report exported", System.IO.Path.GetFileName(saveFileDialog.FileName), ToastType.Success);
            }
            catch (System.IO.IOException)
            {
                MessageBox.Show("Could not write the file. Is it open in another program?", "Export to Excel",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Shows a print preview. To save a PDF, print it to "Microsoft Print to PDF".
        /// Every chart is copied into a picture with ToBitmap() (DrawToBitmap inside), so charts are printed too.
        /// </summary>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            List<Image> images = GetChartImagesForPaper();

            List<DataTable> tables = new List<DataTable>();
            tables.Add(topStudents);
            tables.Add(hardestLessons);
            try
            {
                exportService.ShowPrintPreview("LearnSharp Report", GetSummaryLines(), images, tables);
            }
            finally
            {
                // Bitmaps hold memory outside .NET, so we free them as soon as the preview is closed
                foreach (Image image in images)
                {
                    image.Dispose();
                }
            }
        }

        /// <summary>
        /// Copies the 4 charts into pictures. Paper is white, so in dark mode we switch to the light
        /// colors for a moment, take the pictures, and switch back. This all happens in one method call,
        /// so the screen never repaints in between and the user sees nothing.
        /// </summary>
        private List<Image> GetChartImagesForPaper()
        {
            ChartBase[] charts = { chartCategories, chartAttempts, chartPassFail, chartRoles };
            bool wasDark = Theme.IsDark;
            Theme.SetDark(false);
            chartPassFail.SetColors(new Color[] { Theme.Success, Theme.Danger });
            chartRoles.SetColors(new Color[] { Theme.Accent, Theme.Warning });
            List<Image> images = new List<Image>();
            foreach (ChartBase chart in charts)
            {
                ApplyThemeToChart(chart);
                images.Add(chart.ToBitmap());
            }
            Theme.SetDark(wasDark);
            foreach (ChartBase chart in charts)
            {
                ApplyThemeToChart(chart);
            }
            OnThemeChanged();   // gives the donuts their colors for the current theme again
            return images;
        }

        /// <summary>The chart paints its corners with the card color, so the card is re-colored first.</summary>
        private static void ApplyThemeToChart(ChartBase chart)
        {
            CardPanel card = chart.Parent as CardPanel;
            if (card != null)
            {
                card.ApplyTheme();
            }
            chart.ApplyTheme();
        }

        /// <summary>Badges and donut colors come from the theme, so refresh them after a theme change.</summary>
        public override void OnThemeChanged()
        {
            chartPassFail.SetColors(new Color[] { Theme.Success, Theme.Danger });
            chartRoles.SetColors(new Color[] { Theme.Accent, Theme.Warning });
            dgvTopStudents.Invalidate();
            dgvHardest.Invalidate();
        }
    }
}
