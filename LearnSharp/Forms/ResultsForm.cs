using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Models;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// "My Progress": the quiz attempts of the logged-in student.
    /// A filter card (From / To dates + category), a line chart of the filtered scores,
    /// a styled DataGridView with colored % badges, and export to Excel.
    /// </summary>
    public partial class ResultsForm : PageForm
    {
        private readonly CategoryRepository categoryRepository = new CategoryRepository();
        private readonly QuizAttemptRepository attemptRepository = new QuizAttemptRepository();
        private readonly ExportService exportService = new ExportService();

        /// <summary>Creates the page.</summary>
        public ResultsForm()
        {
            InitializeComponent();
            // We defined the columns ourselves in the Designer (DataPropertyName = property name),
            // so the grid must not add one column for every property of QuizAttempt.
            dgvResults.AutoGenerateColumns = false;
        }

        private void ResultsForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
            LoadCategories();
            LoadResults();
        }

        /// <summary>Fills the category filter. The first item (Id = 0) means "all categories".</summary>
        private void LoadCategories()
        {
            try
            {
                List<Category> categories = categoryRepository.GetAll();
                Category all = new Category();
                all.Id = 0;
                all.Name = "All categories";
                categories.Insert(0, all);
                cmbCategory.DataSource = categories;   // the ComboBox shows Category.ToString()
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Reads the attempts that match the filters and shows them in the grid and the chart.</summary>
        private void LoadResults()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date must be before the 'To' date.", "Filter",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int categoryId = 0;
            Category category = cmbCategory.SelectedItem as Category;
            if (category != null)
            {
                categoryId = category.Id;
            }

            try
            {
                List<QuizAttempt> attempts = attemptRepository.GetByUser(
                    Session.CurrentUser.Id, dtpFrom.Value, dtpTo.Value, categoryId);

                // DATA BINDING: the grid reads the list and shows one row per object
                dgvResults.DataSource = attempts;
                ShowChart(attempts);
                ShowSummary(attempts);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>The line chart shows the same attempts, oldest on the left.</summary>
        private void ShowChart(List<QuizAttempt> attempts)
        {
            List<KeyValuePair<string, double>> points = new List<KeyValuePair<string, double>>();
            // The list is newest first, so we walk it backwards
            for (int i = attempts.Count - 1; i >= 0; i--)
            {
                points.Add(new KeyValuePair<string, double>(attempts[i].AttemptDate.ToString("dd MMM"), attempts[i].Percentage));
            }
            chartResults.SetData(points);
        }

        /// <summary>"N attempts · average X %", or the empty state when there is nothing to show.</summary>
        private void ShowSummary(List<QuizAttempt> attempts)
        {
            bool empty = attempts.Count == 0;
            lblEmpty.Visible = empty;
            dgvResults.Visible = !empty;
            if (empty)
            {
                lblSummary.Text = "No attempts";
                return;
            }

            double sum = 0;
            foreach (QuizAttempt attempt in attempts)
            {
                sum += attempt.Percentage;
            }
            double average = sum / attempts.Count;
            lblSummary.Text = attempts.Count + (attempts.Count == 1 ? " attempt" : " attempts") +
                "  ·  average " + average.ToString("0.#") + " %";
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            LoadResults();
        }

        /// <summary>Asks where to save, then writes the visible grid to an .xlsx file.</summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            // Nothing to export: say so in a friendly toast instead of creating an empty file
            if (dgvResults.Rows.Count == 0)
            {
                ToastNotification.Show("Nothing to export yet", "Take a quiz first, or choose another period.", ToastType.Info);
                return;
            }
            saveFileDialog.FileName = "MyResults_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<DataTable> tables = new List<DataTable>();
                tables.Add(ExportService.GridToDataTable(dgvResults, "My Results"));
                exportService.ExportToExcel(saveFileDialog.FileName, "LearnSharp - " + Session.CurrentUser.FullName, tables);
                ToastNotification.Show("Exported to Excel", System.IO.Path.GetFileName(saveFileDialog.FileName), ToastType.Success);
            }
            catch (System.IO.IOException)
            {
                // Typical reason: the file is open in Excel right now
                MessageBox.Show("Could not write the file. Is it open in another program?", "Export to Excel",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvResults_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvResults.ClearSelection();
        }

        /// <summary>The % column is painted as a colored badge (green / amber / red).</summary>
        private void dgvResults_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colPercentage.Index || e.Value == null)
            {
                return;
            }
            double percentage = Convert.ToDouble(e.Value);
            GridStyler.PaintBadgeCell(e, percentage.ToString("0") + " %", Theme.ScoreColor(percentage));
        }

        /// <summary>The badges use theme colors, so repaint them after a theme change.</summary>
        public override void OnThemeChanged()
        {
            dgvResults.Invalidate();
        }
    }
}
