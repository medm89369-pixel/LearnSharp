namespace LearnSharp.Forms
{
    partial class ConfirmDialog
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
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblTypeHint = new System.Windows.Forms.Label();
            this.txtConfirm = new LearnSharp.Controls.ModernTextBox();
            this.btnCancel = new LearnSharp.Controls.RoundedButton();
            this.btnConfirm = new LearnSharp.Controls.RoundedButton();
            this.SuspendLayout();
            // 
            // lblIcon
            // 
            this.lblIcon.Location = new System.Drawing.Point(24, 24);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(40, 40);
            this.lblIcon.TabIndex = 0;
            this.lblIcon.Tag = "danger";
            this.lblIcon.Text = "\uE7BA";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.Location = new System.Drawing.Point(76, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Size = new System.Drawing.Size(360, 28);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Tag = "h3";
            this.lblTitle.Text = "Are you sure?";
            // 
            // lblMessage
            // 
            this.lblMessage.Location = new System.Drawing.Point(76, 56);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.UseMnemonic = false;
            this.lblMessage.Size = new System.Drawing.Size(360, 60);
            this.lblMessage.TabIndex = 2;
            this.lblMessage.Tag = "muted";
            this.lblMessage.Text = "This action cannot be undone.";
            // 
            // lblTypeHint
            // 
            this.lblTypeHint.Location = new System.Drawing.Point(24, 124);
            this.lblTypeHint.Name = "lblTypeHint";
            this.lblTypeHint.UseMnemonic = false;
            this.lblTypeHint.Size = new System.Drawing.Size(412, 22);
            this.lblTypeHint.TabIndex = 3;
            this.lblTypeHint.Text = "Type the name to confirm:";
            // 
            // txtConfirm
            // 
            this.txtConfirm.IconGlyph = "\uE70F";
            this.txtConfirm.Location = new System.Drawing.Point(24, 150);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.PlaceholderText = "Type here";
            this.txtConfirm.Size = new System.Drawing.Size(412, 40);
            this.txtConfirm.TabIndex = 0;
            this.txtConfirm.TextChanged += new System.EventHandler(this.txtConfirm_TextChanged);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(222, 208);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = LearnSharp.Controls.ButtonVariant.Secondary;
            // 
            // btnConfirm
            // 
            this.btnConfirm.IconGlyph = "\uE74D";
            this.btnConfirm.Location = new System.Drawing.Point(330, 208);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(106, 40);
            this.btnConfirm.TabIndex = 1;
            this.btnConfirm.Text = "Delete";
            this.btnConfirm.Variant = LearnSharp.Controls.ButtonVariant.Danger;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // ConfirmDialog
            // 
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(460, 272);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblTypeHint);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblIcon);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfirmDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Confirm";
            this.Load += new System.EventHandler(this.ConfirmDialog_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblTypeHint;
        private LearnSharp.Controls.ModernTextBox txtConfirm;
        private LearnSharp.Controls.RoundedButton btnCancel;
        private LearnSharp.Controls.RoundedButton btnConfirm;
    }
}
