using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Admin page "Lessons &amp; Slides".
    /// Left: searchable grid of lessons. Right: an edit card with two "tabs":
    ///   - Lesson details: create / update / delete the lesson itself (CRUD).
    ///   - Slides: the slides of the selected lesson (CRUD), with Move up / Move down
    ///     and a LIVE PREVIEW that changes on every key press.
    /// Every save and delete is written to the activity log.
    /// </summary>
    public partial class ManageLessonsForm : AdminPageForm
    {
        private readonly LessonRepository lessonRepository = new LessonRepository();
        private readonly CategoryRepository categoryRepository = new CategoryRepository();
        private readonly LessonSlideRepository slideRepository = new LessonSlideRepository();

        private int selectedId;              // lesson in the edit card; 0 = new lesson
        private int lessonIdToSelect;        // lesson to select again after the grid reloads
        private List<LessonSlide> slides = new List<LessonSlide>();
        private int selectedSlideId;         // slide in the slide editor; 0 = new slide
        private int slideIdToSelect;         // slide to select again after the slide grid reloads
        private bool showingSlides;          // which "tab" is visible

        /// <summary>Creates the page.</summary>
        public ManageLessonsForm()
        {
            InitializeComponent();
            dgvLessons.AutoGenerateColumns = false;
            dgvSlides.AutoGenerateColumns = false;
        }

        /// <summary>Text from the shell's search box: the page starts already filtered.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText { get; set; }

        private void ManageLessonsForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            cmbDifficulty.Items.AddRange(Lesson.Difficulties);
            cmbSlideType.Items.AddRange(LessonSlide.SlideTypes);
            LoadCategories();

            if (!string.IsNullOrEmpty(SearchText))
            {
                txtSearch.Text = SearchText;   // fires TextChanged, which loads the grid
            }
            else
            {
                LoadLessons();
            }
            ShowTab(false);
        }

        /// <summary>Ctrl+S saves the lesson or the slide, depending on the visible tab.</summary>
        public override bool HandleShortcut(Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                if (showingSlides)
                {
                    SaveSlide();
                }
                else
                {
                    SaveLesson();
                }
                return true;
            }
            return false;
        }

        /// <summary>The preview card and the tab buttons need new colors after a theme change.</summary>
        public override void OnThemeChanged()
        {
            ShowTab(showingSlides);
            UpdatePreview();
        }

        // =====================================================================
        //  LESSONS
        // =====================================================================

        /// <summary>Fills the category ComboBox with Category objects (shown by ToString()).</summary>
        private void LoadCategories()
        {
            try
            {
                cmbCategory.Items.Clear();
                foreach (Category category in categoryRepository.GetAll())
                {
                    cmbCategory.Items.Add(category);
                }
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Selects the category with this Id in the ComboBox.</summary>
        private void SelectCategory(int categoryId)
        {
            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                Category category = (Category)cmbCategory.Items[i];
                if (category.Id == categoryId)
                {
                    cmbCategory.SelectedIndex = i;
                    return;
                }
            }
        }

        /// <summary>Loads the lessons (filtered by the search box) into the grid.</summary>
        private void LoadLessons()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                List<Lesson> lessons = search == "" ? lessonRepository.GetAll() : lessonRepository.Search(search);
                dgvLessons.DataSource = lessons;
                lblCount.Text = lessons.Count + " lesson(s)";
                dgvLessons.Visible = lessons.Count > 0;
                lblEmpty.Visible = lessons.Count == 0;
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
            ApplyLessonSelection();
        }

        /// <summary>
        /// When the grid is filled it selects the first row by itself. We undo that, and select
        /// only the lesson we want (for example the lesson that was just saved).
        /// </summary>
        private void dgvLessons_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ApplyLessonSelection();
        }

        /// <summary>Clears the edit card, then selects lessonIdToSelect if it is in the grid.</summary>
        private void ApplyLessonSelection()
        {
            dgvLessons.ClearSelection();
            ClearLessonFields();
            if (lessonIdToSelect <= 0)
            {
                return;
            }
            foreach (DataGridViewRow row in dgvLessons.Rows)
            {
                Lesson lesson = row.DataBoundItem as Lesson;
                if (lesson != null && lesson.Id == lessonIdToSelect)
                {
                    // Making a cell "current" also selects its row (FullRowSelect) and scrolls to it
                    dgvLessons.CurrentCell = row.Cells[colTitle.Index];   // raises SelectionChanged, which fills the fields
                    row.Selected = true;
                    break;
                }
            }
        }

        /// <summary>Empties the lesson fields and prepares them for a new lesson.</summary>
        private void ClearLessonFields()
        {
            selectedId = 0;
            txtTitle.Clear();
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
            if (cmbDifficulty.Items.Count > 0)
            {
                cmbDifficulty.SelectedIndex = 0;
            }
            numOrderNo.Value = 1;
            txtContent.Clear();
            txtCode.Clear();
            lblLessonError.Text = "";
            LoadSlides(0);
            UpdateLessonButtons();
        }

        /// <summary>Enables only the buttons that make sense right now.</summary>
        private void UpdateLessonButtons()
        {
            btnDelete.Enabled = selectedId > 0;
            btnTabSlides.Enabled = selectedId > 0;
            btnTabSlides.Text = selectedId > 0 ? "Slides (" + slides.Count + ")" : "Slides";
            if (selectedId > 0)
            {
                lblMode.Text = "Editing: " + txtTitle.Text;
                lblModeSub.Text = "Lesson #" + selectedId + "  ·  change the fields or open the slides.";
            }
            else
            {
                lblMode.Text = "New lesson";
                lblModeSub.Text = "Fill in the fields and click Save (Ctrl+S). Save first to add slides.";
                if (showingSlides)
                {
                    ShowTab(false);
                }
            }
        }

        /// <summary>When a row is selected, copy its lesson into the fields and load its slides.</summary>
        private void dgvLessons_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLessons.SelectedRows.Count == 0)
            {
                return;
            }
            // DataBoundItem is the Lesson object that the row shows
            Lesson lesson = dgvLessons.SelectedRows[0].DataBoundItem as Lesson;
            if (lesson == null)
            {
                return;
            }
            selectedId = lesson.Id;
            txtTitle.Text = lesson.Title;
            SelectCategory(lesson.CategoryId);
            cmbDifficulty.SelectedItem = lesson.Difficulty;
            numOrderNo.Value = Math.Max(numOrderNo.Minimum, Math.Min(numOrderNo.Maximum, lesson.OrderNo));
            txtContent.Text = lesson.Content;
            txtCode.Text = lesson.CodeExample;
            lblLessonError.Text = "";
            LoadSlides(0);
            UpdateLessonButtons();
        }

        /// <summary>The difficulty is drawn as a colored badge (green / amber / red).</summary>
        private void dgvLessons_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colDifficulty.Index || e.FormattedValue == null)
            {
                return;
            }
            string difficulty = e.FormattedValue.ToString();
            GridStyler.PaintBadgeCell(e, difficulty, Theme.DifficultyColor(difficulty));
        }

        /// <summary>Builds a Lesson object from the fields.</summary>
        private Lesson ReadLessonFields()
        {
            Lesson lesson = new Lesson();
            lesson.Id = selectedId;
            lesson.Title = txtTitle.Text.Trim();
            Category category = cmbCategory.SelectedItem as Category;
            if (category != null)
            {
                lesson.CategoryId = category.Id;
            }
            lesson.Difficulty = Convert.ToString(cmbDifficulty.SelectedItem);
            lesson.OrderNo = (int)numOrderNo.Value;
            lesson.Content = txtContent.Text.Trim();
            lesson.CodeExample = txtCode.Text;
            return lesson;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            lessonIdToSelect = 0;
            dgvLessons.ClearSelection();
            ClearLessonFields();
            ShowTab(false);
            txtTitle.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveLesson();
        }

        /// <summary>INSERT when the lesson is new (Id = 0), otherwise UPDATE.</summary>
        private void SaveLesson()
        {
            Lesson lesson = ReadLessonFields();
            string error = lesson.Validate();   // POLYMORPHISM: Lesson's own Validate()
            if (error != "")
            {
                lblLessonError.Text = "⚠ " + error;
                ShowTab(false);
                return;
            }

            try
            {
                if (lesson.Id == 0)
                {
                    lessonIdToSelect = lessonRepository.Add(lesson);
                    ActivityLogger.Log(ActivityLogger.LessonCreated, lesson.Title);
                    ToastNotification.Show("Lesson added", "\"" + lesson.Title + "\" was created. You can add slides now.", ToastType.Success);
                }
                else
                {
                    lessonRepository.Update(lesson);
                    lessonIdToSelect = lesson.Id;
                    ActivityLogger.Log(ActivityLogger.LessonUpdated, lesson.Title);
                    ToastNotification.Show("Lesson saved", "\"" + lesson.Title + "\" was updated.", ToastType.Success);
                }
                LoadLessons();   // the saved lesson is selected again
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Deletes the selected lesson after a confirmation (CASCADE removes its questions, slides and results).</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                return;
            }
            string title = txtTitle.Text.Trim();
            DialogResult answer = MessageBox.Show(
                "Delete the lesson \"" + title + "\"?\n\nIts questions, slides and quiz results will be deleted too.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                lessonRepository.Delete(selectedId);
                ActivityLogger.Log(ActivityLogger.LessonDeleted, title);
                ToastNotification.Show("Lesson deleted", "\"" + title + "\" was deleted.", ToastType.Success);
                lessonIdToSelect = 0;
                LoadLessons();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lessonIdToSelect = 0;
            dgvLessons.ClearSelection();
            ClearLessonFields();
        }

        /// <summary>Live filter: the grid changes while the admin types.</summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            lessonIdToSelect = 0;
            LoadLessons();
        }

        // =====================================================================
        //  TABS ("Lesson details" / "Slides")
        // =====================================================================

        private void btnTabLesson_Click(object sender, EventArgs e)
        {
            ShowTab(false);
        }

        private void btnTabSlides_Click(object sender, EventArgs e)
        {
            if (selectedId > 0)
            {
                ShowTab(true);
            }
        }

        /// <summary>Shows one of the two editors; the active tab button is the filled (Primary) one.</summary>
        private void ShowTab(bool slidesTab)
        {
            showingSlides = slidesTab && selectedId > 0;
            pnlLessonEditor.Visible = !showingSlides;
            pnlSlidesEditor.Visible = showingSlides;
            btnTabLesson.Variant = showingSlides ? ButtonVariant.Ghost : ButtonVariant.Primary;
            btnTabSlides.Variant = showingSlides ? ButtonVariant.Primary : ButtonVariant.Ghost;

            // The preview is a card inside a card, so it gets the page background color
            cardPreview.CardColor = Theme.Background;
            cardPreview.ApplyTheme();
            if (showingSlides)
            {
                UpdatePreview();
            }
        }

        // =====================================================================
        //  SLIDES of the selected lesson
        // =====================================================================

        /// <summary>Loads the slides of the selected lesson; selectSlideId is selected again (0 = none).</summary>
        private void LoadSlides(int selectSlideId)
        {
            slideIdToSelect = selectSlideId;
            try
            {
                slides = selectedId > 0 ? slideRepository.GetByLesson(selectedId) : new List<LessonSlide>();
            }
            catch (DatabaseException ex)
            {
                slides = new List<LessonSlide>();
                ShowDatabaseError(ex);
            }
            dgvSlides.DataSource = slides;
            btnTabSlides.Text = selectedId > 0 ? "Slides (" + slides.Count + ")" : "Slides";
            ApplySlideSelection();
        }

        private void dgvSlides_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ApplySlideSelection();
        }

        /// <summary>Clears the slide editor, then selects slideIdToSelect if it is in the grid.</summary>
        private void ApplySlideSelection()
        {
            dgvSlides.ClearSelection();
            ClearSlideFields();
            if (slideIdToSelect <= 0)
            {
                return;
            }
            foreach (DataGridViewRow row in dgvSlides.Rows)
            {
                LessonSlide slide = row.DataBoundItem as LessonSlide;
                if (slide != null && slide.Id == slideIdToSelect)
                {
                    dgvSlides.CurrentCell = row.Cells[colSlideTitle.Index];
                    row.Selected = true;
                    break;
                }
            }
        }

        /// <summary>Empties the slide editor for a new slide.</summary>
        private void ClearSlideFields()
        {
            selectedSlideId = 0;
            cmbSlideType.SelectedItem = "Concept";
            txtSlideTitle.Clear();
            txtSlideBody.Clear();
            txtSlideCode.Clear();
            txtCheckQuestion.Clear();
            txtCheckAnswer.Clear();
            lblSlideError.Text = "";
            UpdateSlideButtons();
            UpdatePreview();
        }

        /// <summary>Enables only the slide buttons that make sense right now.</summary>
        private void UpdateSlideButtons()
        {
            int index = GetSelectedSlideIndex();
            btnDeleteSlide.Enabled = selectedSlideId > 0;
            btnMoveUp.Enabled = index > 0;
            btnMoveDown.Enabled = index >= 0 && index < slides.Count - 1;
            lblSlideMode.Text = selectedSlideId > 0 ? "Editing slide " + (index + 1) + " of " + slides.Count : "New slide";

            // The check fields only make sense for a "Check" slide
            bool isCheck = Convert.ToString(cmbSlideType.SelectedItem) == "Check";
            txtCheckQuestion.Enabled = isCheck;
            txtCheckAnswer.Enabled = isCheck;
        }

        /// <summary>Position of the selected slide in the list, or -1.</summary>
        private int GetSelectedSlideIndex()
        {
            for (int i = 0; i < slides.Count; i++)
            {
                if (slides[i].Id == selectedSlideId)
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>Copies the selected slide into the slide editor.</summary>
        private void dgvSlides_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSlides.SelectedRows.Count == 0)
            {
                return;
            }
            LessonSlide slide = dgvSlides.SelectedRows[0].DataBoundItem as LessonSlide;
            if (slide == null)
            {
                return;
            }
            selectedSlideId = slide.Id;
            cmbSlideType.SelectedItem = slide.SlideType;
            txtSlideTitle.Text = slide.Title;
            txtSlideBody.Text = slide.Body;
            txtSlideCode.Text = slide.CodeExample;
            txtCheckQuestion.Text = slide.CheckQuestion;
            txtCheckAnswer.Text = slide.CheckAnswer;
            lblSlideError.Text = "";
            UpdateSlideButtons();
            UpdatePreview();
        }

        /// <summary>The slide type is drawn as a colored badge.</summary>
        private void dgvSlides_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colSlideType.Index || e.FormattedValue == null)
            {
                return;
            }
            string type = e.FormattedValue.ToString();
            GridStyler.PaintBadgeCell(e, type, GetSlideTypeColor(type));
        }

        /// <summary>Every slide type has its own color (the same colors as in the lesson player).</summary>
        private static Color GetSlideTypeColor(string slideType)
        {
            switch (slideType)
            {
                case "Intro": return Theme.Info;
                case "Code": return Theme.Accent2;
                case "Check": return Theme.Warning;
                case "Summary": return Theme.Success;
                default: return Theme.Accent;
            }
        }

        /// <summary>Builds a LessonSlide object from the slide editor.</summary>
        private LessonSlide ReadSlideFields()
        {
            LessonSlide slide = new LessonSlide();
            slide.Id = selectedSlideId;
            slide.LessonId = selectedId;
            slide.SlideType = Convert.ToString(cmbSlideType.SelectedItem);
            slide.Title = txtSlideTitle.Text.Trim();
            slide.Body = txtSlideBody.Text.Trim();
            slide.CodeExample = txtSlideCode.Text;
            bool isCheck = slide.SlideType == "Check";
            slide.CheckQuestion = isCheck ? txtCheckQuestion.Text.Trim() : "";
            slide.CheckAnswer = isCheck ? txtCheckAnswer.Text.Trim() : "";

            int index = GetSelectedSlideIndex();
            slide.OrderNo = index >= 0 ? slides[index].OrderNo : 1;
            return slide;
        }

        /// <summary>One handler for every slide field: refresh the buttons and the live preview.</summary>
        private void SlideField_Changed(object sender, EventArgs e)
        {
            UpdateSlideButtons();
            UpdatePreview();
        }

        private void btnNewSlide_Click(object sender, EventArgs e)
        {
            slideIdToSelect = 0;
            dgvSlides.ClearSelection();
            ClearSlideFields();
            txtSlideTitle.Focus();
        }

        private void btnSaveSlide_Click(object sender, EventArgs e)
        {
            SaveSlide();
        }

        /// <summary>INSERT a new slide at the end of the lesson, or UPDATE the selected slide.</summary>
        private void SaveSlide()
        {
            if (selectedId == 0)
            {
                return;
            }
            LessonSlide slide = ReadSlideFields();
            try
            {
                if (slide.Id == 0)
                {
                    slide.OrderNo = slideRepository.GetNextOrderNo(selectedId);   // new slides go to the end
                }
                string error = slide.Validate();   // POLYMORPHISM: LessonSlide's own Validate()
                if (error != "")
                {
                    lblSlideError.Text = "⚠ " + error;
                    return;
                }

                int savedId;
                if (slide.Id == 0)
                {
                    savedId = slideRepository.Add(slide);
                    ActivityLogger.Log(ActivityLogger.SlideCreated, txtTitle.Text.Trim() + " › " + slide.Title);
                }
                else
                {
                    slideRepository.Update(slide);
                    savedId = slide.Id;
                    ActivityLogger.Log(ActivityLogger.SlideUpdated, txtTitle.Text.Trim() + " › " + slide.Title);
                }
                ToastNotification.Show("Slide saved", "\"" + slide.Title + "\" was saved.", ToastType.Success);
                LoadSlides(savedId);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Deletes the selected slide after a confirmation.</summary>
        private void btnDeleteSlide_Click(object sender, EventArgs e)
        {
            if (selectedSlideId == 0)
            {
                return;
            }
            string title = txtSlideTitle.Text.Trim();
            DialogResult answer = MessageBox.Show("Delete the slide \"" + title + "\"?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                slideRepository.Delete(selectedSlideId);
                ActivityLogger.Log(ActivityLogger.SlideDeleted, txtTitle.Text.Trim() + " › " + title);
                ToastNotification.Show("Slide deleted", "\"" + title + "\" was deleted.", ToastType.Success);
                LoadSlides(0);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnMoveUp_Click(object sender, EventArgs e)
        {
            MoveSlide(-1);
        }

        private void btnMoveDown_Click(object sender, EventArgs e)
        {
            MoveSlide(1);
        }

        /// <summary>
        /// Swaps the selected slide with its neighbour (direction -1 = up, +1 = down).
        /// The repository swaps both order numbers inside ONE transaction.
        /// </summary>
        private void MoveSlide(int direction)
        {
            int index = GetSelectedSlideIndex();
            int otherIndex = index + direction;
            if (index < 0 || otherIndex < 0 || otherIndex >= slides.Count)
            {
                return;
            }
            try
            {
                int movedId = slides[index].Id;
                slideRepository.SwapOrder(slides[index], slides[otherIndex]);
                ActivityLogger.Log(ActivityLogger.SlideUpdated, txtTitle.Text.Trim() + " › moved \"" + slides[index].Title + "\"");
                LoadSlides(movedId);   // keep the moved slide selected
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // =====================================================================
        //  LIVE PREVIEW
        // =====================================================================

        /// <summary>Shows the slide the way the student will see it, while the admin types.</summary>
        private void UpdatePreview()
        {
            string type = Convert.ToString(cmbSlideType.SelectedItem);
            if (Array.IndexOf(LessonSlide.SlideTypes, type) < 0)
            {
                type = "Concept";
            }
            LessonSlide preview = new LessonSlide();
            preview.SlideType = type;
            preview.CheckAnswer = txtCheckAnswer.Text;

            Color typeColor = GetSlideTypeColor(type);
            pillPreviewType.Text = preview.Emoji + "  " + type;
            pillPreviewType.PillColor = typeColor;
            pillPreviewType.FitToText();
            cardPreview.AccentStripe = typeColor;

            lblPreviewTitle.Text = txtSlideTitle.Text.Trim() == "" ? "Slide title" : txtSlideTitle.Text.Trim();
            lblPreviewBody.Text = txtSlideBody.Text.Trim();

            string code = txtSlideCode.Text;
            codePreview.Visible = code.Trim() != "";
            if (codePreview.Code != code)
            {
                codePreview.Code = code;
            }

            bool isCheck = type == "Check";
            lblPreviewCheck.Visible = isCheck;
            if (isCheck)
            {
                string question = txtCheckQuestion.Text.Trim() == "" ? "(check question)" : txtCheckQuestion.Text.Trim();
                lblPreviewCheck.Text = "🤔 " + question + (preview.IsTrueFalse ? "\n[ True ]  [ False ]" : "\n[ type the answer ]") +
                                       "\nCorrect answer: " + txtCheckAnswer.Text.Trim();
            }
            FitPreviewLabels();
            cardPreview.Invalidate();
        }

        /// <summary>The preview labels are docked, so we give them the height their text needs.</summary>
        private void FitPreviewLabels()
        {
            FitLabelHeight(lblPreviewTitle);
            FitLabelHeight(lblPreviewBody);
            FitLabelHeight(lblPreviewCheck);
        }

        /// <summary>Measures a word-wrapped label and sets its height.</summary>
        private static void FitLabelHeight(Label label)
        {
            int width = Math.Max(20, label.Width - label.Padding.Horizontal);
            Size size = TextRenderer.MeasureText(label.Text == "" ? " " : label.Text, label.Font,
                new Size(width, int.MaxValue), TextFormatFlags.WordBreak);
            label.Height = size.Height + label.Padding.Vertical + 4;
        }

        private void cardPreview_Resize(object sender, EventArgs e)
        {
            FitPreviewLabels();
        }
    }
}
