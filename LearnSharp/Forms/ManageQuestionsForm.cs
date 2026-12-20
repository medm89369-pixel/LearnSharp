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
    /// Admin page for the quiz questions of each lesson (CRUD).
    /// A lesson filter and a live search box choose which questions the grid shows.
    /// The correct answer is chosen with four RadioButtons (A–D), one next to each option.
    /// </summary>
    public partial class ManageQuestionsForm : AdminPageForm
    {
        private readonly QuestionRepository questionRepository = new QuestionRepository();
        private readonly LessonRepository lessonRepository = new LessonRepository();

        // Questions of the chosen lesson (or all questions); the search box filters this list.
        private List<Question> loadedQuestions = new List<Question>();

        // Lesson Id -> lesson title, for the "Lesson" column of the grid.
        private readonly Dictionary<int, string> lessonTitles = new Dictionary<int, string>();

        private int selectedId;   // 0 = new question

        /// <summary>Creates the page.</summary>
        public ManageQuestionsForm()
        {
            InitializeComponent();
            dgvQuestions.AutoGenerateColumns = false;
        }

        private void ManageQuestionsForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            LoadLessons();
            LoadQuestions();
        }

        /// <summary>Ctrl+S saves (POLYMORPHISM: overrides PageForm.HandleShortcut).</summary>
        public override bool HandleShortcut(Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                SaveQuestion();
                return true;
            }
            return false;
        }

        /// <summary>After a theme change the letter buttons need their colors again.</summary>
        public override void OnThemeChanged()
        {
            PaintLetterButtons();
        }

        /// <summary>
        /// Fills both lesson ComboBoxes. The filter also gets "All lessons" as first item.
        /// The items are Lesson objects; the ComboBox shows them with Lesson.ToString().
        /// </summary>
        private void LoadLessons()
        {
            try
            {
                List<Lesson> lessons = lessonRepository.GetAll();
                cmbLessonFilter.Items.Clear();
                cmbLesson.Items.Clear();
                lessonTitles.Clear();
                cmbLessonFilter.Items.Add("All lessons");
                foreach (Lesson lesson in lessons)
                {
                    cmbLessonFilter.Items.Add(lesson);
                    cmbLesson.Items.Add(lesson);
                    lessonTitles[lesson.Id] = lesson.Title;
                }
                cmbLessonFilter.SelectedIndex = 0;
                if (cmbLesson.Items.Count > 0)
                {
                    cmbLesson.SelectedIndex = 0;
                }
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>The lesson chosen in the filter, or null for "All lessons".</summary>
        private Lesson GetFilterLesson()
        {
            return cmbLessonFilter.SelectedItem as Lesson;
        }

        /// <summary>Selects the lesson with this Id in a lesson ComboBox.</summary>
        private static void SelectLesson(ComboBox comboBox, int lessonId)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                Lesson lesson = comboBox.Items[i] as Lesson;
                if (lesson != null && lesson.Id == lessonId)
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }
        }

        /// <summary>Reads the questions of the filtered lesson (or all) from the database.</summary>
        private void LoadQuestions()
        {
            try
            {
                Lesson filter = GetFilterLesson();
                loadedQuestions = filter == null ? questionRepository.GetAll() : questionRepository.GetByLesson(filter.Id);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
            ShowFilteredList();
        }

        /// <summary>Shows only the questions whose text or options contain the search text.</summary>
        private void ShowFilteredList()
        {
            string search = txtSearch.Text.Trim().ToLower();
            List<Question> visible = new List<Question>();
            foreach (Question question in loadedQuestions)
            {
                string allText = (question.QuestionText + " " + question.OptionA + " " + question.OptionB + " " +
                                  question.OptionC + " " + question.OptionD).ToLower();
                if (search == "" || allText.Contains(search))
                {
                    visible.Add(question);
                }
            }

            dgvQuestions.DataSource = visible;
            lblCount.Text = visible.Count + " question(s)" + (GetFilterLesson() == null ? " in all lessons" : " in this lesson");
            dgvQuestions.Visible = visible.Count > 0;
            lblEmpty.Visible = visible.Count == 0;
            ClearFields();
        }

        /// <summary>Empties the fields; a new question belongs to the filtered lesson.</summary>
        private void ClearFields()
        {
            selectedId = 0;
            dgvQuestions.ClearSelection();
            Lesson filter = GetFilterLesson();
            if (filter != null)
            {
                SelectLesson(cmbLesson, filter.Id);
            }
            txtQuestion.Clear();
            txtOptionA.Clear();
            txtOptionB.Clear();
            txtOptionC.Clear();
            txtOptionD.Clear();
            rbCorrectA.Checked = true;
            lblError.Text = "";
            UpdateButtons();
        }

        /// <summary>Enables only the buttons that make sense right now.</summary>
        private void UpdateButtons()
        {
            btnDelete.Enabled = selectedId > 0;
            lblMode.Text = selectedId > 0 ? "Editing question #" + selectedId : "New question";
        }

        private void cmbLessonFilter_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadQuestions();
        }

        /// <summary>
        /// When the grid is filled it selects the first row by itself.
        /// We undo that, so the edit card stays empty until the user really clicks a row.
        /// </summary>
        private void dgvQuestions_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ClearFields();
        }

        /// <summary>Copies the selected question into the fields.</summary>
        private void dgvQuestions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvQuestions.SelectedRows.Count == 0)
            {
                return;
            }
            Question question = dgvQuestions.SelectedRows[0].DataBoundItem as Question;
            if (question == null)
            {
                return;
            }
            selectedId = question.Id;
            SelectLesson(cmbLesson, question.LessonId);
            txtQuestion.Text = question.QuestionText;
            txtOptionA.Text = question.OptionA;
            txtOptionB.Text = question.OptionB;
            txtOptionC.Text = question.OptionC;
            txtOptionD.Text = question.OptionD;
            rbCorrectA.Checked = question.CorrectOption == "A";
            rbCorrectB.Checked = question.CorrectOption == "B";
            rbCorrectC.Checked = question.CorrectOption == "C";
            rbCorrectD.Checked = question.CorrectOption == "D";
            lblError.Text = "";
            UpdateButtons();
        }

        /// <summary>The "Lesson" column is not a property of Question, so we fill it from the dictionary.</summary>
        private void dgvQuestions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colLesson.Index)
            {
                return;
            }
            Question question = dgvQuestions.Rows[e.RowIndex].DataBoundItem as Question;
            string title;
            if (question != null && lessonTitles.TryGetValue(question.LessonId, out title))
            {
                e.Value = title;
                e.FormattingApplied = true;
            }
        }

        /// <summary>The correct letter is drawn as a green badge.</summary>
        private void dgvQuestions_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colCorrect.Index || e.FormattedValue == null)
            {
                return;
            }
            GridStyler.PaintBadgeCell(e, e.FormattedValue.ToString(), Theme.Success);
        }

        /// <summary>One handler for the four letter buttons: color the checked one.</summary>
        private void rbCorrect_CheckedChanged(object sender, EventArgs e)
        {
            PaintLetterButtons();
        }

        /// <summary>The chosen letter gets the accent color with white text, the others stay plain.</summary>
        private void PaintLetterButtons()
        {
            RadioButton[] buttons = { rbCorrectA, rbCorrectB, rbCorrectC, rbCorrectD };
            foreach (RadioButton button in buttons)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = button.Checked ? Theme.Success : Theme.Border;
                button.FlatAppearance.CheckedBackColor = Theme.Success;
                button.FlatAppearance.MouseOverBackColor = button.Checked ? Theme.Success : Theme.AccentSoft;
                button.BackColor = Theme.InputBackground;
                button.ForeColor = button.Checked ? Color.White : Theme.TextPrimary;
                button.Cursor = Cursors.Hand;
            }
        }

        /// <summary>The letter of the checked "correct answer" RadioButton.</summary>
        private string GetCorrectLetter()
        {
            if (rbCorrectB.Checked)
            {
                return "B";
            }
            if (rbCorrectC.Checked)
            {
                return "C";
            }
            if (rbCorrectD.Checked)
            {
                return "D";
            }
            return "A";
        }

        /// <summary>Builds a Question object from the fields.</summary>
        private Question ReadFields()
        {
            Question question = new Question();
            question.Id = selectedId;
            Lesson lesson = cmbLesson.SelectedItem as Lesson;
            if (lesson != null)
            {
                question.LessonId = lesson.Id;
            }
            question.QuestionText = txtQuestion.Text.Trim();
            question.OptionA = txtOptionA.Text.Trim();
            question.OptionB = txtOptionB.Text.Trim();
            question.OptionC = txtOptionC.Text.Trim();
            question.OptionD = txtOptionD.Text.Trim();
            question.CorrectOption = GetCorrectLetter();
            return question;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtQuestion.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveQuestion();
        }

        /// <summary>INSERT when the question is new, otherwise UPDATE.</summary>
        private void SaveQuestion()
        {
            Question question = ReadFields();
            string error = question.Validate();   // POLYMORPHISM: Question's own Validate()
            if (error != "")
            {
                lblError.Text = "⚠ " + error;
                return;
            }

            try
            {
                if (question.Id == 0)
                {
                    questionRepository.Add(question);
                    ActivityLogger.Log(ActivityLogger.QuestionCreated, question.QuestionText);
                }
                else
                {
                    questionRepository.Update(question);
                    ActivityLogger.Log(ActivityLogger.QuestionUpdated, question.QuestionText);
                }
                ToastNotification.Show("Question saved", "The question was saved.", ToastType.Success);

                // Show the lesson the question belongs to (it may have been moved to another lesson)
                SelectLesson(cmbLessonFilter, question.LessonId);
                LoadQuestions();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Deletes the selected question after a confirmation.</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Delete the selected question?\n\n\"" + txtQuestion.Text.Trim() + "\"",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string text = txtQuestion.Text.Trim();
                questionRepository.Delete(selectedId);
                ActivityLogger.Log(ActivityLogger.QuestionDeleted, text);
                ToastNotification.Show("Question deleted", "The question was deleted.", ToastType.Success);
                LoadQuestions();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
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
