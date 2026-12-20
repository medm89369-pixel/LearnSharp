namespace LearnSharp.Forms
{
    partial class AchievementsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.flpBadges = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBadgesTitle = new System.Windows.Forms.Label();
            this.tlpTop = new System.Windows.Forms.TableLayoutPanel();
            this.cardLevel = new LearnSharp.Controls.CardPanel();
            this.lblBadgeCount = new System.Windows.Forms.Label();
            this.lblStreak = new System.Windows.Forms.Label();
            this.lblNextLevel = new System.Windows.Forms.Label();
            this.pbLevel = new LearnSharp.Controls.LinearProgress();
            this.lblXp = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.cardHowTo = new LearnSharp.Controls.CardPanel();
            this.lblHowTo = new System.Windows.Forms.Label();
            this.lblHowToTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlScroll.SuspendLayout();
            this.tlpTop.SuspendLayout();
            this.cardLevel.SuspendLayout();
            this.cardHowTo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlScroll
            //
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Controls.Add(this.flpBadges);
            this.pnlScroll.Controls.Add(this.lblBadgesTitle);
            this.pnlScroll.Controls.Add(this.tlpTop);
            this.pnlScroll.Controls.Add(this.pnlHeader);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlScroll.Size = new System.Drawing.Size(1040, 690);
            this.pnlScroll.TabIndex = 0;
            //
            // flpBadges
            //
            this.flpBadges.AutoSize = true;
            this.flpBadges.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBadges.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpBadges.Location = new System.Drawing.Point(20, 324);
            this.flpBadges.MinimumSize = new System.Drawing.Size(0, 40);
            this.flpBadges.Name = "flpBadges";
            this.flpBadges.Size = new System.Drawing.Size(1000, 40);
            this.flpBadges.TabIndex = 3;
            //
            // lblBadgesTitle
            //
            this.lblBadgesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBadgesTitle.Location = new System.Drawing.Point(20, 284);
            this.lblBadgesTitle.Name = "lblBadgesTitle";
            this.lblBadgesTitle.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.lblBadgesTitle.Size = new System.Drawing.Size(1000, 40);
            this.lblBadgesTitle.TabIndex = 2;
            this.lblBadgesTitle.Tag = "h2";
            this.lblBadgesTitle.Text = "Badges";
            //
            // tlpTop
            //
            this.tlpTop.ColumnCount = 2;
            this.tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpTop.Controls.Add(this.cardLevel, 0, 0);
            this.tlpTop.Controls.Add(this.cardHowTo, 1, 0);
            this.tlpTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTop.Location = new System.Drawing.Point(20, 88);
            this.tlpTop.Name = "tlpTop";
            this.tlpTop.RowCount = 1;
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.Size = new System.Drawing.Size(1000, 196);
            this.tlpTop.TabIndex = 1;
            //
            // cardLevel
            //
            this.cardLevel.Controls.Add(this.lblBadgeCount);
            this.cardLevel.Controls.Add(this.lblStreak);
            this.cardLevel.Controls.Add(this.lblNextLevel);
            this.cardLevel.Controls.Add(this.pbLevel);
            this.cardLevel.Controls.Add(this.lblXp);
            this.cardLevel.Controls.Add(this.lblLevel);
            this.cardLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLevel.Location = new System.Drawing.Point(3, 3);
            this.cardLevel.Name = "cardLevel";
            this.cardLevel.Size = new System.Drawing.Size(594, 190);
            this.cardLevel.TabIndex = 0;
            //
            // lblBadgeCount
            //
            this.lblBadgeCount.AutoSize = true;
            this.lblBadgeCount.Location = new System.Drawing.Point(250, 140);
            this.lblBadgeCount.Name = "lblBadgeCount";
            this.lblBadgeCount.Size = new System.Drawing.Size(160, 19);
            this.lblBadgeCount.TabIndex = 5;
            this.lblBadgeCount.Text = "🏅  0 of 8 badges unlocked";
            //
            // lblStreak
            //
            this.lblStreak.AutoSize = true;
            this.lblStreak.Location = new System.Drawing.Point(26, 140);
            this.lblStreak.Name = "lblStreak";
            this.lblStreak.Size = new System.Drawing.Size(120, 19);
            this.lblStreak.TabIndex = 4;
            this.lblStreak.Tag = "warning";
            this.lblStreak.Text = "🔥  0-day streak";
            //
            // lblNextLevel
            //
            this.lblNextLevel.AutoSize = true;
            this.lblNextLevel.Location = new System.Drawing.Point(26, 106);
            this.lblNextLevel.Name = "lblNextLevel";
            this.lblNextLevel.Size = new System.Drawing.Size(150, 19);
            this.lblNextLevel.TabIndex = 3;
            this.lblNextLevel.Tag = "caption";
            this.lblNextLevel.Text = "200 XP to the next level";
            //
            // pbLevel
            //
            this.pbLevel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbLevel.Location = new System.Drawing.Point(28, 90);
            this.pbLevel.Maximum = 200;
            this.pbLevel.Name = "pbLevel";
            this.pbLevel.Size = new System.Drawing.Size(536, 10);
            this.pbLevel.TabIndex = 2;
            //
            // lblXp
            //
            this.lblXp.AutoSize = true;
            this.lblXp.Location = new System.Drawing.Point(26, 58);
            this.lblXp.Name = "lblXp";
            this.lblXp.Size = new System.Drawing.Size(100, 19);
            this.lblXp.TabIndex = 1;
            this.lblXp.Tag = "muted";
            this.lblXp.Text = "0 XP in total";
            //
            // lblLevel
            //
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(24, 20);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(100, 32);
            this.lblLevel.TabIndex = 0;
            this.lblLevel.Tag = "h1";
            this.lblLevel.Text = "⭐ Level 1";
            //
            // cardHowTo
            //
            this.cardHowTo.Controls.Add(this.lblHowTo);
            this.cardHowTo.Controls.Add(this.lblHowToTitle);
            this.cardHowTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardHowTo.Location = new System.Drawing.Point(603, 3);
            this.cardHowTo.Name = "cardHowTo";
            this.cardHowTo.Size = new System.Drawing.Size(394, 190);
            this.cardHowTo.TabIndex = 1;
            //
            // lblHowTo
            //
            this.lblHowTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHowTo.Location = new System.Drawing.Point(22, 47);
            this.lblHowTo.Name = "lblHowTo";
            this.lblHowTo.Size = new System.Drawing.Size(350, 121);
            this.lblHowTo.TabIndex = 1;
            this.lblHowTo.Tag = "muted";
            this.lblHowTo.Text = "📖  Finish a slide  →  +5 XP\r\n✅  Pass a quiz (50 % or more)  →  +50 XP\r\n🎯  Perfect quiz (all correct)  →  +100 XP\r\n⭐  Every 200 XP  →  one new level";
            //
            // lblHowToTitle
            //
            this.lblHowToTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHowToTitle.Location = new System.Drawing.Point(22, 19);
            this.lblHowToTitle.Name = "lblHowToTitle";
            this.lblHowToTitle.Size = new System.Drawing.Size(350, 28);
            this.lblHowToTitle.TabIndex = 0;
            this.lblHowToTitle.Tag = "h3";
            this.lblHowToTitle.Text = "How to earn XP";
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(20, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 76);
            this.pnlHeader.TabIndex = 0;
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(8, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(330, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Collect XP, climb levels and unlock all 8 badges.";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(4, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "h1";
            this.lblTitle.Text = "Achievements";
            //
            // AchievementsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlScroll);
            this.Name = "AchievementsForm";
            this.PageKey = "achievements";
            this.Text = "Achievements";
            this.Load += new System.EventHandler(this.AchievementsForm_Load);
            this.pnlScroll.ResumeLayout(false);
            this.pnlScroll.PerformLayout();
            this.tlpTop.ResumeLayout(false);
            this.cardLevel.ResumeLayout(false);
            this.cardLevel.PerformLayout();
            this.cardHowTo.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpTop;
        private LearnSharp.Controls.CardPanel cardLevel;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblXp;
        private LearnSharp.Controls.LinearProgress pbLevel;
        private System.Windows.Forms.Label lblNextLevel;
        private System.Windows.Forms.Label lblStreak;
        private System.Windows.Forms.Label lblBadgeCount;
        private LearnSharp.Controls.CardPanel cardHowTo;
        private System.Windows.Forms.Label lblHowToTitle;
        private System.Windows.Forms.Label lblHowTo;
        private System.Windows.Forms.Label lblBadgesTitle;
        private System.Windows.Forms.FlowLayoutPanel flpBadges;
    }
}
