namespace LearnSharp.Forms
{
    partial class LessonsForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.pnlPath = new System.Windows.Forms.Panel();
            this.pnlPathHeader = new System.Windows.Forms.Panel();
            this.btnClearSearch = new LearnSharp.Controls.RoundedButton();
            this.lblPathInfo = new System.Windows.Forms.Label();
            this.lblPathTitle = new System.Windows.Forms.Label();
            this.pnlCategories = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlScroll.SuspendLayout();
            this.pnlPathHeader.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScroll
            // 
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Controls.Add(this.pnlPath);
            this.pnlScroll.Controls.Add(this.pnlPathHeader);
            this.pnlScroll.Controls.Add(this.pnlCategories);
            this.pnlScroll.Controls.Add(this.pnlHeader);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Padding = new System.Windows.Forms.Padding(20, 12, 20, 20);
            this.pnlScroll.Size = new System.Drawing.Size(1040, 690);
            this.pnlScroll.TabIndex = 0;
            this.pnlScroll.Resize += new System.EventHandler(this.pnlScroll_Resize);
            // 
            // pnlPath
            // 
            this.pnlPath.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPath.Location = new System.Drawing.Point(20, 302);
            this.pnlPath.Name = "pnlPath";
            this.pnlPath.Size = new System.Drawing.Size(1000, 300);
            this.pnlPath.TabIndex = 3;
            // 
            // pnlPathHeader
            // 
            this.pnlPathHeader.Controls.Add(this.btnClearSearch);
            this.pnlPathHeader.Controls.Add(this.lblPathInfo);
            this.pnlPathHeader.Controls.Add(this.lblPathTitle);
            this.pnlPathHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPathHeader.Location = new System.Drawing.Point(20, 232);
            this.pnlPathHeader.Name = "pnlPathHeader";
            this.pnlPathHeader.Size = new System.Drawing.Size(1000, 70);
            this.pnlPathHeader.TabIndex = 2;
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearSearch.IconGlyph = "\uE711";
            this.btnClearSearch.Location = new System.Drawing.Point(840, 16);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(156, 38);
            this.btnClearSearch.TabIndex = 0;
            this.btnClearSearch.Text = "Clear search";
            this.btnClearSearch.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            this.btnClearSearch.Visible = false;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // lblPathInfo
            // 
            this.lblPathInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPathInfo.AutoEllipsis = true;
            this.lblPathInfo.Location = new System.Drawing.Point(6, 44);
            this.lblPathInfo.Name = "lblPathInfo";
            this.lblPathInfo.Size = new System.Drawing.Size(820, 22);
            this.lblPathInfo.TabIndex = 2;
            this.lblPathInfo.Tag = "muted";
            this.lblPathInfo.Text = "Follow the path from top to bottom.";
            this.lblPathInfo.UseMnemonic = false;
            // 
            // lblPathTitle
            // 
            this.lblPathTitle.AutoSize = true;
            this.lblPathTitle.Location = new System.Drawing.Point(4, 12);
            this.lblPathTitle.Name = "lblPathTitle";
            this.lblPathTitle.Size = new System.Drawing.Size(80, 25);
            this.lblPathTitle.TabIndex = 1;
            this.lblPathTitle.Tag = "h2";
            this.lblPathTitle.Text = "Category";
            this.lblPathTitle.UseMnemonic = false;
            // 
            // pnlCategories
            // 
            this.pnlCategories.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCategories.Location = new System.Drawing.Point(20, 88);
            this.pnlCategories.Name = "pnlCategories";
            this.pnlCategories.Size = new System.Drawing.Size(1000, 144);
            this.pnlCategories.TabIndex = 1;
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
            this.lblSubtitle.Location = new System.Drawing.Point(6, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(420, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Pick a category, then follow its lessons from top to bottom.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(4, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "h1";
            this.lblTitle.Text = "Your learning path";
            // 
            // LessonsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.pnlScroll);
            this.Name = "LessonsForm";
            this.PageKey = "learn";
            this.Text = "Learn";
            this.Load += new System.EventHandler(this.LessonsForm_Load);
            this.pnlScroll.ResumeLayout(false);
            this.pnlPathHeader.ResumeLayout(false);
            this.pnlPathHeader.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlCategories;
        private System.Windows.Forms.Panel pnlPathHeader;
        private System.Windows.Forms.Label lblPathTitle;
        private System.Windows.Forms.Label lblPathInfo;
        private LearnSharp.Controls.RoundedButton btnClearSearch;
        private System.Windows.Forms.Panel pnlPath;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
