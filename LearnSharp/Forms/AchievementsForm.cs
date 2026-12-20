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
    /// The student's Achievements page: level, XP, level progress bar, daily streak
    /// and one card for every badge (colored when unlocked, grey with a lock when not yet).
    /// The badge cards are created in code because their number comes from Badge.All().
    /// </summary>
    public partial class AchievementsForm : PageForm
    {
        private readonly UserBadgeRepository badgeRepository = new UserBadgeRepository();

        /// <summary>Creates the page.</summary>
        public AchievementsForm()
        {
            InitializeComponent();
        }

        private void AchievementsForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            ShowLevel();
            LoadBadges();
        }

        /// <summary>Level, XP, progress to the next level and streak (pure math in GamificationService).</summary>
        private void ShowLevel()
        {
            User user = Session.CurrentUser;
            int level = GamificationService.GetLevel(user.Xp);
            int xpInLevel = GamificationService.GetXpInLevel(user.Xp);

            lblLevel.Text = "⭐ Level " + level;
            lblXp.Text = user.Xp + " XP in total";
            pbLevel.Maximum = GamificationService.XpPerLevel;
            pbLevel.Value = xpInLevel;
            lblNextLevel.Text = (GamificationService.XpPerLevel - xpInLevel) + " XP to level " + (level + 1);
            lblStreak.Text = "🔥  " + user.StreakDays + "-day streak";
        }

        /// <summary>Reads which badges the user earned and builds one card per badge.</summary>
        private void LoadBadges()
        {
            Dictionary<string, DateTime> earned;
            try
            {
                earned = badgeRepository.GetForUser(Session.CurrentUser.Id);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
                return;
            }

            List<Badge> badges = Badge.All();
            int unlocked = 0;

            // SuspendLayout: add all cards first, then arrange them once (faster, no flicker)
            flpBadges.SuspendLayout();
            foreach (Control oldCard in flpBadges.Controls)
            {
                oldCard.Dispose();
            }
            flpBadges.Controls.Clear();

            foreach (Badge badge in badges)
            {
                if (earned.ContainsKey(badge.Code))
                {
                    badge.EarnedAt = earned[badge.Code];
                    unlocked++;
                }
                flpBadges.Controls.Add(CreateBadgeCard(badge));
            }
            flpBadges.ResumeLayout(true);

            lblBadgeCount.Text = "🏅  " + unlocked + " of " + badges.Count + " badges unlocked";

            // The new cards were created after the page was themed, so theme them now
            ThemeManager.Apply(flpBadges);
            ColorLockedCards();
        }

        /// <summary>Builds the card for one badge: big emoji, name, description and the date it was earned.</summary>
        private CardPanel CreateBadgeCard(Badge badge)
        {
            CardPanel card = new CardPanel();
            card.Size = new Size(DrawingHelper.Scale(this, 232), DrawingHelper.Scale(this, 190));
            card.Margin = new Padding(DrawingHelper.Scale(this, 6));
            card.ShadowDepth = badge.IsUnlocked ? 6 : 2;
            card.Tag = badge;   // remembered for ColorLockedCards
            if (badge.IsUnlocked)
            {
                card.AccentStripe = Theme.Accent;
            }

            Label lblEarned = new Label();
            lblEarned.Dock = DockStyle.Bottom;
            lblEarned.Height = DrawingHelper.Scale(this, 24);
            lblEarned.Text = badge.IsUnlocked ? "✔  Earned " + badge.EarnedAt.Value.ToString("dd MMM yyyy") : "🔒  Not earned yet";
            lblEarned.Tag = badge.IsUnlocked ? "success" : "caption";

            Label lblDescription = new Label();
            lblDescription.Dock = DockStyle.Top;
            lblDescription.Height = DrawingHelper.Scale(this, 52);
            lblDescription.Text = badge.Description;
            lblDescription.Tag = badge.IsUnlocked ? "muted" : "caption";

            Label lblName = new Label();
            lblName.Dock = DockStyle.Top;
            lblName.Height = DrawingHelper.Scale(this, 28);
            lblName.Text = badge.Name;
            lblName.Tag = badge.IsUnlocked ? "h3" : "muted";

            Label lblEmoji = new Label();
            lblEmoji.Dock = DockStyle.Top;
            lblEmoji.Height = DrawingHelper.Scale(this, 52);
            lblEmoji.Font = new Font("Segoe UI Emoji", 24F);
            lblEmoji.Text = badge.IsUnlocked ? badge.Emoji : "🔒";
            lblEmoji.TextAlign = ContentAlignment.MiddleLeft;

            // Docking: the control added LAST is placed at the very top
            card.Controls.Add(lblEarned);
            card.Controls.Add(lblDescription);
            card.Controls.Add(lblName);
            card.Controls.Add(lblEmoji);
            return card;
        }

        /// <summary>Locked cards get the dimmer "alternate surface" color of the current theme.</summary>
        private void ColorLockedCards()
        {
            foreach (Control control in flpBadges.Controls)
            {
                CardPanel card = control as CardPanel;
                Badge badge = control.Tag as Badge;
                if (card != null && badge != null)
                {
                    card.CardColor = badge.IsUnlocked ? Color.Empty : Theme.SurfaceAlt;
                    card.AccentStripe = badge.IsUnlocked ? Theme.Accent : Color.Empty;
                }
            }
        }

        /// <summary>After a theme change the locked cards need the new SurfaceAlt color.</summary>
        public override void OnThemeChanged()
        {
            ColorLockedCards();
        }
    }
}
