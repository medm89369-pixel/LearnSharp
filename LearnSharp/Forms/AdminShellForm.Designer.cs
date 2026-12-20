namespace LearnSharp.Forms
{
    partial class AdminShellForm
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
            this.btnNavOverview = new LearnSharp.Controls.SidebarButton();
            this.btnNavLessons = new LearnSharp.Controls.SidebarButton();
            this.btnNavQuestions = new LearnSharp.Controls.SidebarButton();
            this.btnNavCategories = new LearnSharp.Controls.SidebarButton();
            this.btnNavUsers = new LearnSharp.Controls.SidebarButton();
            this.btnNavReports = new LearnSharp.Controls.SidebarButton();
            this.btnNavActivity = new LearnSharp.Controls.SidebarButton();
            this.pnlNav.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNav
            // 
            this.pnlNav.Controls.Add(this.btnNavOverview);
            this.pnlNav.Controls.Add(this.btnNavLessons);
            this.pnlNav.Controls.Add(this.btnNavQuestions);
            this.pnlNav.Controls.Add(this.btnNavCategories);
            this.pnlNav.Controls.Add(this.btnNavUsers);
            this.pnlNav.Controls.Add(this.btnNavReports);
            this.pnlNav.Controls.Add(this.btnNavActivity);
            // 
            // btnNavOverview
            // 
            this.btnNavOverview.IconGlyph = "\uE80F";
            this.btnNavOverview.Location = new System.Drawing.Point(0, 8);
            this.btnNavOverview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavOverview.Name = "btnNavOverview";
            this.btnNavOverview.PageKey = "overview";
            this.btnNavOverview.Size = new System.Drawing.Size(240, 44);
            this.btnNavOverview.TabIndex = 0;
            this.btnNavOverview.Text = "Overview";
            this.btnNavOverview.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavLessons
            // 
            this.btnNavLessons.IconGlyph = "\uE8A1";
            this.btnNavLessons.Location = new System.Drawing.Point(0, 54);
            this.btnNavLessons.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavLessons.Name = "btnNavLessons";
            this.btnNavLessons.PageKey = "lessons";
            this.btnNavLessons.Size = new System.Drawing.Size(240, 44);
            this.btnNavLessons.TabIndex = 1;
            this.btnNavLessons.Text = "Lessons & Slides";
            this.btnNavLessons.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavQuestions
            // 
            this.btnNavQuestions.IconGlyph = "\uE897";
            this.btnNavQuestions.Location = new System.Drawing.Point(0, 100);
            this.btnNavQuestions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavQuestions.Name = "btnNavQuestions";
            this.btnNavQuestions.PageKey = "questions";
            this.btnNavQuestions.Size = new System.Drawing.Size(240, 44);
            this.btnNavQuestions.TabIndex = 2;
            this.btnNavQuestions.Text = "Questions";
            this.btnNavQuestions.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavCategories
            // 
            this.btnNavCategories.IconGlyph = "\uE8B7";
            this.btnNavCategories.Location = new System.Drawing.Point(0, 146);
            this.btnNavCategories.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavCategories.Name = "btnNavCategories";
            this.btnNavCategories.PageKey = "categories";
            this.btnNavCategories.Size = new System.Drawing.Size(240, 44);
            this.btnNavCategories.TabIndex = 3;
            this.btnNavCategories.Text = "Categories";
            this.btnNavCategories.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.IconGlyph = "\uE716";
            this.btnNavUsers.Location = new System.Drawing.Point(0, 192);
            this.btnNavUsers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.PageKey = "users";
            this.btnNavUsers.Size = new System.Drawing.Size(240, 44);
            this.btnNavUsers.TabIndex = 4;
            this.btnNavUsers.Text = "Users";
            this.btnNavUsers.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavReports
            // 
            this.btnNavReports.IconGlyph = "\uE9D2";
            this.btnNavReports.Location = new System.Drawing.Point(0, 238);
            this.btnNavReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.PageKey = "reports";
            this.btnNavReports.Size = new System.Drawing.Size(240, 44);
            this.btnNavReports.TabIndex = 5;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavActivity
            // 
            this.btnNavActivity.IconGlyph = "\uE8FD";
            this.btnNavActivity.Location = new System.Drawing.Point(0, 284);
            this.btnNavActivity.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNavActivity.Name = "btnNavActivity";
            this.btnNavActivity.PageKey = "activity";
            this.btnNavActivity.Size = new System.Drawing.Size(240, 44);
            this.btnNavActivity.TabIndex = 6;
            this.btnNavActivity.Text = "Activity Log";
            this.btnNavActivity.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // pillShell
            // 
            this.pillShell.Size = new System.Drawing.Size(110, 20);
            this.pillShell.Solid = true;
            this.pillShell.Text = "ADMIN CONSOLE";
            // 
            // AdminShellForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Name = "AdminShellForm";
            this.Text = "LearnSharp — Admin Console";
            this.Load += new System.EventHandler(this.AdminShellForm_Load);
            this.pnlNav.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private LearnSharp.Controls.SidebarButton btnNavOverview;
        private LearnSharp.Controls.SidebarButton btnNavLessons;
        private LearnSharp.Controls.SidebarButton btnNavQuestions;
        private LearnSharp.Controls.SidebarButton btnNavCategories;
        private LearnSharp.Controls.SidebarButton btnNavUsers;
        private LearnSharp.Controls.SidebarButton btnNavReports;
        private LearnSharp.Controls.SidebarButton btnNavActivity;
    }
}
