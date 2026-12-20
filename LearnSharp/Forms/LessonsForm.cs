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
    /// The "Learn" page: a COURSE MAP.
    ///   - Top: one colorful card per category with a progress ring (how many lessons are passed).
    ///   - Below: the lessons of the selected category as a vertical PATH. Each lesson is
    ///     locked (🔒), available or completed (✓); the suggested next lesson is highlighted.
    ///   - When the shell's search box was used, the path shows the search results instead.
    /// The fixed layout is in the Designer; the cards and rows are created here in code,
    /// because their number depends on the data in the database.
    /// </summary>
    public partial class LessonsForm : PageForm
    {
        private readonly CategoryRepository categoryRepository = new CategoryRepository();
        private readonly LessonRepository lessonRepository = new LessonRepository();
        private readonly LessonSlideRepository slideRepository = new LessonSlideRepository();
        private readonly LearningPathService learningPathService = new LearningPathService();

        private List<Category> categories = new List<Category>();
        private List<LessonProgress> path = new List<LessonProgress>();
        private Dictionary<int, int> slideCounts = new Dictionary<int, int>();
        private int selectedCategoryId;
        private string searchText = "";
        private bool isLoaded;
        private bool builtInDarkMode;

        /// <summary>
        /// Helper data for one circle of the path: the lesson, and whether it is the first or the
        /// last step (the connecting line is only drawn between steps).
        /// </summary>
        private class PathStep
        {
            public LessonProgress Progress;
            public int Number;
            public bool IsFirst;
            public bool IsLast;
        }

        /// <summary>Creates the page.</summary>
        public LessonsForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Text typed in the shell's search box. When it is not empty the page shows the
        /// matching lessons instead of the category path.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText
        {
            get { return searchText; }
            set
            {
                searchText = (value ?? "").Trim();
                if (isLoaded)
                {
                    BuildPage();
                }
            }
        }

        private void LessonsForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            LoadData();
            selectedCategoryId = ChooseStartCategory();
            BuildPage();
            isLoaded = true;
        }

        /// <summary>A size in pixels for the current screen scaling (96 dpi = 100 %).</summary>
        private int S(int pixels)
        {
            return DrawingHelper.Scale(this, pixels);
        }

        // ------------------------------------------------------------------ data

        /// <summary>Reads categories, the learning path and the number of slides per lesson.</summary>
        private void LoadData()
        {
            try
            {
                categories = categoryRepository.GetAll();
                path = learningPathService.GetPath(Session.CurrentUser.Id);
                slideCounts = new Dictionary<int, int>();
                foreach (LessonSlide slide in slideRepository.GetAll())
                {
                    if (slideCounts.ContainsKey(slide.LessonId))
                    {
                        slideCounts[slide.LessonId]++;
                    }
                    else
                    {
                        slideCounts[slide.LessonId] = 1;
                    }
                }
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Start with the category of the suggested next lesson (or the first category).</summary>
        private int ChooseStartCategory()
        {
            foreach (LessonProgress item in path)
            {
                if (item.IsNext)
                {
                    return item.Lesson.CategoryId;
                }
            }
            return categories.Count > 0 ? categories[0].Id : 0;
        }

        /// <summary>All path items of one category, in course order.</summary>
        private List<LessonProgress> GetLessonsOfCategory(int categoryId)
        {
            List<LessonProgress> result = new List<LessonProgress>();
            foreach (LessonProgress item in path)
            {
                if (item.Lesson.CategoryId == categoryId)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        // ------------------------------------------------------------------ building the page

        /// <summary>(Re)creates the category cards and the lesson path.</summary>
        private void BuildPage()
        {
            builtInDarkMode = Theme.IsDark;
            pnlScroll.SuspendLayout();
            BuildCategoryCards();
            if (searchText.Length > 0)
            {
                BuildSearchResults();
            }
            else
            {
                BuildCategoryPath();
            }
            pnlScroll.ResumeLayout();
        }

        /// <summary>Removes (and frees) all dynamic controls of a panel.</summary>
        private static void ClearPanel(Panel panel)
        {
            while (panel.Controls.Count > 0)
            {
                panel.Controls[0].Dispose();   // Dispose also removes the control from the panel
            }
        }

        /// <summary>One card per category.</summary>
        private void BuildCategoryCards()
        {
            ClearPanel(pnlCategories);
            for (int i = 0; i < categories.Count; i++)
            {
                pnlCategories.Controls.Add(CreateCategoryCard(categories[i], i));
            }
            ThemeManager.Apply(pnlCategories);
            LayoutCategoryCards();
        }

        /// <summary>Creates the card of one category: progress ring, name and "x of y passed".</summary>
        private CardPanel CreateCategoryCard(Category category, int index)
        {
            List<LessonProgress> lessons = GetLessonsOfCategory(category.Id);
            int completed = LearningPathService.CountCompleted(lessons);
            int percent = lessons.Count > 0 ? completed * 100 / lessons.Count : 0;
            Color color = Theme.GetChartColor(index);
            bool selected = searchText.Length == 0 && category.Id == selectedCategoryId;

            CardPanel card = new CardPanel();
            card.Size = new Size(S(200), S(132));
            card.Tag = category;                 // so the click handler knows which category it is
            card.Cursor = Cursors.Hand;
            card.AccentStripe = color;
            if (selected)
            {
                // The selected card is tinted with its own color
                card.CardColor = Theme.Blend(Theme.Surface, color, Theme.IsDark ? 0.25f : 0.12f);
            }
            card.Click += new EventHandler(this.CategoryCard_Click);

            CircularProgress ring = new CircularProgress();
            ring.Size = new Size(S(52), S(52));
            ring.Location = new Point(S(22), S(16));
            ring.Thickness = S(5);
            ring.ProgressColor = color;
            ring.CenterText = percent + "%";
            ring.Value = percent;
            ring.Cursor = Cursors.Hand;
            ring.Click += new EventHandler(this.CategoryCard_Click);
            card.Controls.Add(ring);

            Label lblCount = new Label();
            lblCount.AutoSize = false;
            lblCount.Location = new Point(S(84), S(32));
            lblCount.Size = new Size(card.Width - S(96), S(22));
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCount.Tag = "muted";
            lblCount.Text = lessons.Count == 0 ? "No lessons yet" : completed + " of " + lessons.Count + " passed";
            lblCount.Click += new EventHandler(this.CategoryCard_Click);
            card.Controls.Add(lblCount);

            Label lblName = new Label();
            lblName.AutoSize = false;
            lblName.UseMnemonic = false;
            lblName.Location = new Point(S(20), S(74));
            lblName.Size = new Size(card.Width - S(34), S(44));
            lblName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblName.Font = Theme.H3;
            lblName.Tag = "h3";
            lblName.Text = category.Name;
            lblName.Click += new EventHandler(this.CategoryCard_Click);
            card.Controls.Add(lblName);

            toolTip.SetToolTip(card, category.Description);
            return card;
        }

        /// <summary>
        /// Places the category cards in rows: as many as fit next to each other (at least 170 px
        /// wide each), all with the same width so the row is filled exactly.
        /// </summary>
        private void LayoutCategoryCards()
        {
            int count = pnlCategories.Controls.Count;
            if (count == 0)
            {
                pnlCategories.Height = 0;
                return;
            }
            int gap = S(12);
            int available = pnlCategories.ClientSize.Width;
            int perRow = Math.Max(1, Math.Min(count, (available + gap) / (S(170) + gap)));
            int width = (available - gap * (perRow - 1)) / perRow;
            int height = S(132);

            for (int i = 0; i < count; i++)
            {
                int column = i % perRow;
                int row = i / perRow;
                pnlCategories.Controls[i].Bounds = new Rectangle(column * (width + gap), row * (height + gap), width, height);
            }
            int rows = (count + perRow - 1) / perRow;
            pnlCategories.Height = rows * (height + gap);
        }

        /// <summary>The selected category: its title, description and the lesson path.</summary>
        private void BuildCategoryPath()
        {
            btnClearSearch.Visible = false;
            Category category = null;
            foreach (Category item in categories)
            {
                if (item.Id == selectedCategoryId)
                {
                    category = item;
                }
            }

            List<LessonProgress> lessons = GetLessonsOfCategory(selectedCategoryId);
            if (category == null)
            {
                lblPathTitle.Text = "No categories yet";
                lblPathInfo.Text = "An administrator has to add categories and lessons first.";
            }
            else
            {
                lblPathTitle.Text = category.Name;
                lblPathInfo.Text = LearningPathService.CountCompleted(lessons) + " of " + lessons.Count +
                    " lessons passed  ·  " + category.Description;
            }
            BuildRows(lessons, "This category has no lessons yet.");
        }

        /// <summary>The lessons that match the search text (title or content).</summary>
        private void BuildSearchResults()
        {
            btnClearSearch.Visible = true;
            List<LessonProgress> matches = new List<LessonProgress>();
            try
            {
                List<Lesson> found = lessonRepository.Search(searchText);
                foreach (Lesson lesson in found)
                {
                    // Look the lesson up in the path, so we also know its state (locked / completed)
                    foreach (LessonProgress item in path)
                    {
                        if (item.Lesson.Id == lesson.Id)
                        {
                            matches.Add(item);
                        }
                    }
                }
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
            lblPathTitle.Text = "Search results for \u201C" + searchText + "\u201D";
            lblPathInfo.Text = matches.Count == 1 ? "1 lesson found" : matches.Count + " lessons found";
            BuildRows(matches, "No lesson matches your search. Try another word, for example \"loop\".");
        }

        /// <summary>Creates one path row per lesson (or a friendly text when the list is empty).</summary>
        private void BuildRows(List<LessonProgress> lessons, string emptyText)
        {
            ClearPanel(pnlPath);
            if (lessons.Count == 0)
            {
                Label lblEmpty = new Label();
                lblEmpty.AutoSize = false;
                lblEmpty.Size = new Size(pnlPath.ClientSize.Width, S(60));
                lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
                lblEmpty.Tag = "muted";
                lblEmpty.Text = emptyText;
                pnlPath.Controls.Add(lblEmpty);
            }
            for (int i = 0; i < lessons.Count; i++)
            {
                PathStep step = new PathStep();
                step.Progress = lessons[i];
                step.Number = i + 1;
                step.IsFirst = i == 0;
                step.IsLast = i == lessons.Count - 1;
                pnlPath.Controls.Add(CreateLessonRow(step));
            }
            ThemeManager.Apply(pnlPath);
            LayoutPath();
        }

        /// <summary>
        /// One step of the path: a circle on the left (painted in LessonNode_Paint) and a card
        /// with the title, the difficulty badge, info text and the buttons.
        /// </summary>
        private Panel CreateLessonRow(PathStep step)
        {
            LessonProgress item = step.Progress;
            bool locked = item.State == LessonState.Locked;

            Panel row = new Panel();
            row.Size = new Size(pnlPath.ClientSize.Width, S(100));
            row.Tag = item;

            // The card is added FIRST: docking works from the last added control to the first,
            // so the node (Left) is placed first and the card (Fill) gets the rest.
            CardPanel card = new CardPanel();
            card.Dock = DockStyle.Fill;
            card.Tag = item;
            row.Controls.Add(card);

            Panel node = new Panel();
            node.Dock = DockStyle.Left;
            node.Width = S(64);
            node.Tag = step;
            node.Paint += new PaintEventHandler(this.LessonNode_Paint);
            row.Controls.Add(node);

            if (locked)
            {
                card.CardColor = Theme.SurfaceAlt;
                toolTip.SetToolTip(card, "Pass the previous lesson first");
            }
            else
            {
                card.Cursor = Cursors.Hand;
                card.Click += new EventHandler(this.LessonCard_Click);
            }
            if (item.IsNext)
            {
                card.AccentStripe = Theme.Accent;
            }

            Label lblLessonTitle = new Label();
            lblLessonTitle.AutoSize = false;
            lblLessonTitle.AutoEllipsis = true;
            lblLessonTitle.UseMnemonic = false;   // show "&" as it is (for example "List<T> & Dictionary")
            lblLessonTitle.Location = new Point(S(22), S(14));
            lblLessonTitle.Size = new Size(card.Width - S(300), S(28));
            lblLessonTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLessonTitle.Font = Theme.H3;
            lblLessonTitle.Tag = locked ? "muted" : "h3";
            lblLessonTitle.Text = item.Lesson.Title;
            card.Controls.Add(lblLessonTitle);

            PillLabel pillDifficulty = new PillLabel();
            pillDifficulty.Text = item.Lesson.Difficulty;
            pillDifficulty.PillColor = Theme.DifficultyColor(item.Lesson.Difficulty);
            pillDifficulty.Height = S(22);
            pillDifficulty.Location = new Point(S(22), S(48));
            pillDifficulty.FitToText();
            card.Controls.Add(pillDifficulty);

            int infoLeft = pillDifficulty.Right + S(8);
            if (item.IsNext)
            {
                PillLabel pillNext = new PillLabel();
                pillNext.Text = "Next up";
                pillNext.Solid = true;
                pillNext.Height = S(22);
                pillNext.Location = new Point(infoLeft, S(48));
                pillNext.FitToText();
                card.Controls.Add(pillNext);
                infoLeft = pillNext.Right + S(8);
            }

            Label lblInfo = new Label();
            lblInfo.AutoSize = false;
            lblInfo.AutoEllipsis = true;
            lblInfo.UseMnemonic = false;
            lblInfo.Location = new Point(infoLeft, S(49));
            lblInfo.Size = new Size(Math.Max(S(60), card.Width - infoLeft - S(270)), S(22));
            lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblInfo.Tag = "muted";
            lblInfo.Text = GetLessonInfo(item);
            card.Controls.Add(lblInfo);

            // Labels pass their click to the card, so the whole card is clickable
            if (!locked)
            {
                lblLessonTitle.Cursor = Cursors.Hand;
                lblInfo.Cursor = Cursors.Hand;
                lblLessonTitle.Click += new EventHandler(this.LessonCard_Click);
                lblInfo.Click += new EventHandler(this.LessonCard_Click);
                AddRowButtons(card, item);
            }
            return row;
        }

        /// <summary>"6 slides · best score 75 %" or the reason why the lesson is locked.</summary>
        private string GetLessonInfo(LessonProgress item)
        {
            if (item.State == LessonState.Locked)
            {
                return "🔒  Pass the previous lesson first";
            }
            int slides = slideCounts.ContainsKey(item.Lesson.Id) ? slideCounts[item.Lesson.Id] : 0;
            string text = slides + " slides  ·  " + item.Lesson.CategoryName;
            if (item.BestScore >= 0)
            {
                text = text + "  ·  best score " + item.BestScore.ToString("0") + " %";
            }
            return text;
        }

        /// <summary>The "Start / Review" and "Quiz" buttons on the right side of a lesson card.</summary>
        private void AddRowButtons(CardPanel card, LessonProgress item)
        {
            int top = S(24);
            int height = S(38);

            RoundedButton btnOpen = new RoundedButton();
            btnOpen.Size = new Size(S(124), height);
            btnOpen.Location = new Point(card.Width - S(22) - btnOpen.Width, top);
            btnOpen.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpen.IconGlyph = Theme.IconPlay;
            btnOpen.Text = item.State == LessonState.Completed ? "Review" : "Start";
            btnOpen.Variant = item.IsNext ? ButtonVariant.Primary : ButtonVariant.Secondary;
            btnOpen.Tag = item;
            btnOpen.Click += new EventHandler(this.LessonCard_Click);
            card.Controls.Add(btnOpen);

            RoundedButton btnQuiz = new RoundedButton();
            btnQuiz.Size = new Size(S(96), height);
            btnQuiz.Location = new Point(btnOpen.Left - S(8) - btnQuiz.Width, top);
            btnQuiz.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnQuiz.IconGlyph = Theme.IconQuestion;
            btnQuiz.Text = "Quiz";
            btnQuiz.Variant = ButtonVariant.Ghost;
            btnQuiz.Tag = item;
            btnQuiz.Click += new EventHandler(this.LessonQuiz_Click);
            card.Controls.Add(btnQuiz);
            toolTip.SetToolTip(btnQuiz, "Go straight to the quiz of this lesson");
        }

        /// <summary>Stacks the path rows from top to bottom and makes the panel as tall as they are.</summary>
        private void LayoutPath()
        {
            int y = 0;
            int width = pnlPath.ClientSize.Width;
            foreach (Control row in pnlPath.Controls)
            {
                row.Bounds = new Rectangle(0, y, width, row.Height);
                y = y + row.Height;
            }
            pnlPath.Height = y + S(8);
        }

        // ------------------------------------------------------------------ painting

        /// <summary>
        /// Draws one circle of the path and the vertical line that connects it with the
        /// previous and the next lesson: ✓ completed (green), lock (grey), number (available).
        /// </summary>
        private void LessonNode_Paint(object sender, PaintEventArgs e)
        {
            Panel node = (Panel)sender;
            PathStep step = (PathStep)node.Tag;
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(node));
            DrawingHelper.SetHighQuality(g);

            int size = S(34);
            int centerX = node.Width / 2;
            int centerY = node.Height / 2 - S(3);   // the card body sits a little above the middle (shadow)

            using (Pen line = new Pen(Theme.Border, S(3)))
            {
                int top = step.IsFirst ? centerY : 0;
                int bottom = step.IsLast ? centerY : node.Height;
                if (bottom > top)
                {
                    g.DrawLine(line, centerX, top, centerX, bottom);
                }
            }

            Rectangle circle = new Rectangle(centerX - size / 2, centerY - size / 2, size, size);
            LessonProgress item = step.Progress;
            Color fill;
            Color outline;
            Color textColor;
            if (item.State == LessonState.Completed)
            {
                fill = Theme.Success;
                outline = Theme.Success;
                textColor = Color.White;
            }
            else if (item.State == LessonState.Locked)
            {
                fill = Theme.SurfaceAlt;
                outline = Theme.Border;
                textColor = Theme.TextMuted;
            }
            else if (item.IsNext)
            {
                fill = Theme.Accent;
                outline = Theme.Accent;
                textColor = Color.White;
            }
            else
            {
                fill = Theme.Surface;
                outline = Theme.Accent;
                textColor = Theme.Accent;
            }

            if (item.IsNext)
            {
                // A soft "glow" ring around the suggested lesson
                Rectangle glow = circle;
                glow.Inflate(S(5), S(5));
                using (SolidBrush brush = new SolidBrush(Theme.WithAlpha(Theme.Accent, 50)))
                {
                    g.FillEllipse(brush, glow);
                }
            }
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillEllipse(brush, circle);
            }
            using (Pen pen = new Pen(outline, 2f))
            {
                g.DrawEllipse(pen, circle);
            }

            if (item.State == LessonState.Completed)
            {
                DrawingHelper.DrawIcon(g, Theme.IconCheck, Theme.IconSmall, textColor, circle);
            }
            else if (item.State == LessonState.Locked)
            {
                DrawingHelper.DrawIcon(g, Theme.IconLock, Theme.IconSmall, textColor, circle);
            }
            else
            {
                DrawingHelper.DrawText(g, step.Number.ToString(), Theme.BodyBold, textColor, circle,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // ------------------------------------------------------------------ events

        /// <summary>Walks up from the clicked control to the control whose Tag holds the data.</summary>
        private static object FindTagData(object sender, Type dataType)
        {
            Control control = sender as Control;
            while (control != null)
            {
                if (control.Tag != null && dataType.IsInstanceOfType(control.Tag))
                {
                    return control.Tag;
                }
                control = control.Parent;
            }
            return null;
        }

        /// <summary>A category card was clicked: show its path (and leave the search mode).</summary>
        private void CategoryCard_Click(object sender, EventArgs e)
        {
            Category category = (Category)FindTagData(sender, typeof(Category));
            if (category == null)
            {
                return;
            }
            selectedCategoryId = category.Id;
            searchText = "";
            BuildPage();
        }

        /// <summary>An open lesson was clicked: start the slide player.</summary>
        private void LessonCard_Click(object sender, EventArgs e)
        {
            LessonProgress item = (LessonProgress)FindTagData(sender, typeof(LessonProgress));
            if (item == null || item.State == LessonState.Locked)
            {
                return;
            }
            Shell.ShowPage(new LessonPlayerForm(item.Lesson));
        }

        /// <summary>The "Quiz" button: go straight to the quiz.</summary>
        private void LessonQuiz_Click(object sender, EventArgs e)
        {
            LessonProgress item = (LessonProgress)FindTagData(sender, typeof(LessonProgress));
            if (item == null || item.State == LessonState.Locked)
            {
                return;
            }
            Shell.ShowPage(new QuizForm(item.Lesson));
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            searchText = "";
            BuildPage();
        }

        /// <summary>The cards and rows are placed by code, so place them again when the size changes.</summary>
        private void pnlScroll_Resize(object sender, EventArgs e)
        {
            if (!isLoaded)
            {
                return;
            }
            LayoutCategoryCards();
            LayoutPath();
        }

        /// <summary>
        /// The tinted cards use colors calculated from the theme, so after a theme change we
        /// simply build the cards again (no database access needed).
        /// </summary>
        public override void OnThemeChanged()
        {
            if (isLoaded && builtInDarkMode != Theme.IsDark)
            {
                BuildPage();
            }
        }
    }
}
