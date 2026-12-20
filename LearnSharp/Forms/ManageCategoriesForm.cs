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
    /// Admin page for categories (CRUD). Left: searchable grid with the number of lessons
    /// per category. Right: edit card. A category that still has lessons cannot be deleted:
    /// the FOREIGN KEY in the database refuses it and we show a friendly message.
    /// </summary>
    public partial class ManageCategoriesForm : AdminPageForm
    {
        private readonly CategoryRepository categoryRepository = new CategoryRepository();

        // All categories from the database; the search box filters this list in memory.
        private List<Category> allCategories = new List<Category>();

        // Category Id -> number of lessons, shown in the "Lessons" column.
        private Dictionary<int, int> lessonCounts = new Dictionary<int, int>();

        private int selectedId;   // 0 = new category

        /// <summary>Creates the page.</summary>
        public ManageCategoriesForm()
        {
            InitializeComponent();
            dgvCategories.AutoGenerateColumns = false;
        }

        private void ManageCategoriesForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            LoadData();
        }

        /// <summary>Ctrl+S saves (POLYMORPHISM: overrides PageForm.HandleShortcut).</summary>
        public override bool HandleShortcut(Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                SaveCategory();
                return true;
            }
            return false;
        }

        /// <summary>Reads the categories and the lesson counts from the database.</summary>
        private void LoadData()
        {
            try
            {
                allCategories = categoryRepository.GetAll();
                lessonCounts = categoryRepository.GetLessonCounts();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
            ShowFilteredList();
        }

        /// <summary>Shows only the categories whose name or description contains the search text.</summary>
        private void ShowFilteredList()
        {
            string search = txtSearch.Text.Trim().ToLower();
            List<Category> visible = new List<Category>();
            foreach (Category category in allCategories)
            {
                if (search == "" || category.Name.ToLower().Contains(search) ||
                    category.Description.ToLower().Contains(search))
                {
                    visible.Add(category);
                }
            }

            dgvCategories.DataSource = visible;
            lblCount.Text = visible.Count + " of " + allCategories.Count + " categories";

            // Empty state: a friendly message instead of an empty grid
            dgvCategories.Visible = visible.Count > 0;
            lblEmpty.Visible = visible.Count == 0;
            ClearFields();
        }

        /// <summary>Empties the edit card and prepares it for a new category.</summary>
        private void ClearFields()
        {
            selectedId = 0;
            dgvCategories.ClearSelection();
            txtName.Clear();
            txtName.ClearError();
            txtDescription.Clear();
            UpdateButtons();
        }

        /// <summary>Enables only the buttons that make sense right now.</summary>
        private void UpdateButtons()
        {
            btnDelete.Enabled = selectedId > 0;
            if (selectedId > 0)
            {
                int count = GetLessonCount(selectedId);
                lblMode.Text = "Editing category #" + selectedId;
                lblLessonInfo.Text = count == 0
                    ? "This category has no lessons, so it can be deleted."
                    : "This category has " + count + " lesson(s). Move or delete them before deleting the category.";
            }
            else
            {
                lblMode.Text = "New category";
                lblLessonInfo.Text = "A category groups lessons on the Learn page.";
            }
        }

        /// <summary>The number of lessons of a category (0 when unknown).</summary>
        private int GetLessonCount(int categoryId)
        {
            int count;
            if (lessonCounts.TryGetValue(categoryId, out count))
            {
                return count;
            }
            return 0;
        }

        /// <summary>
        /// When the grid is filled it selects the first row by itself.
        /// We undo that, so the edit card stays empty until the user really clicks a row.
        /// </summary>
        private void dgvCategories_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ClearFields();
        }

        /// <summary>Copies the selected category into the fields.</summary>
        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                return;
            }
            Category category = dgvCategories.SelectedRows[0].DataBoundItem as Category;
            if (category == null)
            {
                return;
            }
            selectedId = category.Id;
            txtName.Text = category.Name;
            txtName.ClearError();
            txtDescription.Text = category.Description;
            UpdateButtons();
        }

        /// <summary>The "Lessons" column is not a property of Category, so we fill it here.</summary>
        private void dgvCategories_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colLessons.Index)
            {
                return;
            }
            Category category = dgvCategories.Rows[e.RowIndex].DataBoundItem as Category;
            if (category != null)
            {
                e.Value = GetLessonCount(category.Id).ToString();
                e.FormattingApplied = true;
            }
        }

        /// <summary>Draws the lesson count as a small badge (grey when the category is empty).</summary>
        private void dgvCategories_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colLessons.Index || e.FormattedValue == null)
            {
                return;
            }
            string text = e.FormattedValue.ToString();
            GridStyler.PaintBadgeCell(e, text, text == "0" ? Theme.TextMuted : Theme.Accent);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveCategory();
        }

        /// <summary>INSERT when the category is new, otherwise UPDATE.</summary>
        private void SaveCategory()
        {
            Category category = new Category();
            category.Id = selectedId;
            category.Name = txtName.Text.Trim();
            category.Description = txtDescription.Text.Trim();

            string error = category.Validate();   // POLYMORPHISM: Category's own Validate()
            if (error != "")
            {
                txtName.ErrorText = error;          // inline error under the name box
                txtName.Focus();
                return;
            }

            try
            {
                if (category.Id == 0)
                {
                    categoryRepository.Add(category);
                    ActivityLogger.Log(ActivityLogger.CategoryCreated, category.Name);
                    ToastNotification.Show("Category added", "\"" + category.Name + "\" was created.", ToastType.Success);
                }
                else
                {
                    categoryRepository.Update(category);
                    ActivityLogger.Log(ActivityLogger.CategoryUpdated, category.Name);
                    ToastNotification.Show("Category saved", "\"" + category.Name + "\" was updated.", ToastType.Success);
                }
                LoadData();
            }
            catch (DatabaseException ex)
            {
                // For example: a category with the same name already exists (UNIQUE)
                MessageBox.Show(ex.Message, "Could not save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Deletes the category after a confirmation; the repository turns a FOREIGN KEY error into a friendly message.</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                return;
            }
            string name = txtName.Text.Trim();
            DialogResult answer = MessageBox.Show("Delete the category \"" + name + "\"?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                categoryRepository.Delete(selectedId);
                ActivityLogger.Log(ActivityLogger.CategoryDeleted, name);
                ToastNotification.Show("Category deleted", "\"" + name + "\" was deleted.", ToastType.Success);
                LoadData();
            }
            catch (DatabaseException ex)
            {
                // "This category still has lessons..." (the FOREIGN KEY protected the data)
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        /// <summary>Live filter: the grid changes while the admin types.</summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowFilteredList();
        }
    }
}
