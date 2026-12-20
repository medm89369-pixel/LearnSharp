namespace LearnSharp.Forms
{
    partial class StudentShellForm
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
            this.btnNavHome = new LearnSharp.Controls.SidebarButton();
            this.btnNavLearn = new LearnSharp.Controls.SidebarButton();
            this.btnNavProgress = new LearnSharp.Controls.SidebarButton();
            this.btnNavAchievements = new LearnSharp.Controls.SidebarButton();
            this.pnlNav.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNav
            // 
            this.pnlNav.Controls.Add(this.btnNavHome);
            this.pnlNav.Controls.Add(this.btnNavLearn);
            this.pnlNav.Controls.Add(this.btnNavProgress);
            this.pnlNav.Controls.Add(this.btnNavAchievements);
            // 
            // btnNavHome
            // 
            this.btnNavHome.IconGlyph = "\uE80F";
            this.btnNavHome.Location = new System.Drawing.Point(0, 8);
            this.btnNavHome.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavHome.Name = "btnNavHome";
            this.btnNavHome.PageKey = "home";
            this.btnNavHome.Size = new System.Drawing.Size(240, 44);
            this.btnNavHome.TabIndex = 0;
            this.btnNavHome.Text = "Home";
            this.btnNavHome.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavLearn
            // 
            this.btnNavLearn.IconGlyph = "\uE82D";
            this.btnNavLearn.Location = new System.Drawing.Point(0, 54);
            this.btnNavLearn.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavLearn.Name = "btnNavLearn";
            this.btnNavLearn.PageKey = "learn";
            this.btnNavLearn.Size = new System.Drawing.Size(240, 44);
            this.btnNavLearn.TabIndex = 1;
            this.btnNavLearn.Text = "Learn";
            this.btnNavLearn.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavProgress
            // 
            this.btnNavProgress.IconGlyph = "\uE9D2";
            this.btnNavProgress.Location = new System.Drawing.Point(0, 100);
            this.btnNavProgress.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavProgress.Name = "btnNavProgress";
            this.btnNavProgress.PageKey = "progress";
            this.btnNavProgress.Size = new System.Drawing.Size(240, 44);
            this.btnNavProgress.TabIndex = 2;
            this.btnNavProgress.Text = "My Progress";
            this.btnNavProgress.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavAchievements
            // 
            this.btnNavAchievements.IconGlyph = "\uE7C1";
            this.btnNavAchievements.Location = new System.Drawing.Point(0, 146);
            this.btnNavAchievements.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavAchievements.Name = "btnNavAchievements";
            this.btnNavAchievements.PageKey = "achievements";
            this.btnNavAchievements.Size = new System.Drawing.Size(240, 44);
            this.btnNavAchievements.TabIndex = 3;
            this.btnNavAchievements.Text = "Achievements";
            this.btnNavAchievements.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // pillShell
            // 
            this.pillShell.Text = "STUDENT";
            // 
            // StudentShellForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Name = "StudentShellForm";
            this.Text = "LearnSharp";
            this.Load += new System.EventHandler(this.StudentShellForm_Load);
            this.pnlNav.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private LearnSharp.Controls.SidebarButton btnNavHome;
        private LearnSharp.Controls.SidebarButton btnNavLearn;
        private LearnSharp.Controls.SidebarButton btnNavProgress;
        private LearnSharp.Controls.SidebarButton btnNavAchievements;
    }
}
