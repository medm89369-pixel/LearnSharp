using System;
using System.Collections.Generic;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Models;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// The STUDENT app: friendly and bright. INHERITS ShellForm (layout and behavior)
    /// and only adds its own pages: Home, Learn, My Progress, Achievements (+ Settings from the base).
    /// SECURITY: there is no admin button in this window at all - a student cannot even see the way.
    /// </summary>
    public partial class StudentShellForm : ShellForm
    {
        private readonly GamificationService gamificationService = new GamificationService();

        /// <summary>Creates the student shell.</summary>
        public StudentShellForm()
        {
            InitializeComponent();
        }

        private void StudentShellForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || !Session.IsLoggedIn)
            {
                return;
            }
            pnlLevel.Visible = true;   // the XP level bar exists only for students
            try
            {
                // Daily streak: being here today counts as a learning day
                gamificationService.RegisterDailyActivity(Session.CurrentUser);
                List<Badge> newBadges = gamificationService.CheckBadges(Session.CurrentUser);
                ShowNewBadges(newBadges);
            }
            catch (DatabaseException ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message, "Database error");
            }
            RefreshUserInfo();
            ShowHomePage();
        }

        /// <summary>POLYMORPHISM: the student version of "which page belongs to this key".</summary>
        protected override PageForm CreatePage(string pageKey)
        {
            switch (pageKey)
            {
                case "home": return new StudentDashboardForm();
                case "learn": return new LessonsForm();
                case "progress": return new ResultsForm();
                case "achievements": return new AchievementsForm();
                default: return base.CreatePage(pageKey);
            }
        }

        /// <summary>The first page is the student dashboard.</summary>
        public override void ShowHomePage()
        {
            OpenPage("home");
        }

        /// <summary>The search box opens the Learn page filtered by the text.</summary>
        protected override void Search(string text)
        {
            LessonsForm page = new LessonsForm();
            page.SearchText = text;
            ShowPage(page);
        }

        /// <summary>Also shows the level, the XP bar and the streak in the top bar.</summary>
        public override void RefreshUserInfo()
        {
            base.RefreshUserInfo();
            User user = Session.CurrentUser;
            if (user == null)
            {
                return;
            }
            lblLevel.Text = "⭐ Level " + GamificationService.GetLevel(user.Xp);
            lblStreak.Text = "🔥 " + user.StreakDays;
            pbLevel.Maximum = GamificationService.XpPerLevel;
            pbLevel.Value = GamificationService.GetXpInLevel(user.Xp);
            toolTip.SetToolTip(lblLevel, user.Xp + " XP in total - " +
                (GamificationService.XpPerLevel - GamificationService.GetXpInLevel(user.Xp)) + " XP to the next level");
            toolTip.SetToolTip(lblStreak, user.StreakDays + " day(s) in a row");
        }

        /// <summary>A toast for every new badge (used by the pages after XP was earned).</summary>
        public void ShowNewBadges(List<Badge> badges)
        {
            foreach (Badge badge in badges)
            {
                ToastNotification.Show(badge.Emoji + "  Badge unlocked: " + badge.Name, badge.Description, ToastType.Warning);
            }
        }
    }
}
