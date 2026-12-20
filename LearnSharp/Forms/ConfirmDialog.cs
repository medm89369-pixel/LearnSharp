using System;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// A themed confirmation dialog for DESTRUCTIVE actions (for example deleting a user).
    /// When a "required text" is given, the user must type it exactly (for example the
    /// username) before the red button is enabled. This protects against deleting
    /// the wrong account by a quick mis-click.
    /// Esc (CancelButton) closes the dialog without doing anything.
    /// </summary>
    public partial class ConfirmDialog : Form
    {
        private readonly string requiredText = "";

        /// <summary>Creates an empty dialog (used by the Visual Studio Designer).</summary>
        public ConfirmDialog()
        {
            InitializeComponent();
        }

        /// <summary>Creates the dialog with its title, message and the text that must be typed ("" = none).</summary>
        public ConfirmDialog(string title, string message, string requiredText, string confirmButtonText) : this()
        {
            this.requiredText = requiredText ?? "";
            lblTitle.Text = title;
            lblMessage.Text = message;
            Text = title;
            btnConfirm.Text = confirmButtonText;
        }

        /// <summary>
        /// Shows the dialog and returns true only when the user clicked the confirm button.
        /// requiredText = "" means the user only has to click; otherwise they must type it first.
        /// </summary>
        public static bool Ask(IWin32Window owner, string title, string message, string requiredText)
        {
            using (ConfirmDialog dialog = new ConfirmDialog(title, message, requiredText, "Delete"))
            {
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }

        /// <summary>Adds the Windows drop shadow to the borderless window.</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x20000;
                CreateParams parameters = base.CreateParams;
                parameters.ClassStyle |= CS_DROPSHADOW;
                return parameters;
            }
        }

        private void ConfirmDialog_Load(object sender, EventArgs e)
        {
            ThemeManager.Apply(this);
            // A dialog is a "card", so it uses the surface color instead of the page background
            BackColor = Theme.Surface;
            lblIcon.Font = new Font(Theme.IconFontName, 20F);
            WindowEffects.RoundCorners(this);

            if (requiredText == "")
            {
                // Nothing to type: hide the text box and move the buttons up
                lblTypeHint.Visible = false;
                txtConfirm.Visible = false;
                int buttonsTop = lblMessage.Bottom + DrawingHelper.Scale(this, 16);
                btnCancel.Top = buttonsTop;
                btnConfirm.Top = buttonsTop;
                ClientSize = new Size(ClientSize.Width, btnConfirm.Bottom + DrawingHelper.Scale(this, 24));
                btnConfirm.Enabled = true;
                ActiveControl = btnCancel;   // safer default: Enter on a fresh dialog cancels nothing destructive
            }
            else
            {
                lblTypeHint.Text = "Type \"" + requiredText + "\" to confirm:";
                btnConfirm.Enabled = false;
                ActiveControl = txtConfirm;
            }
        }

        /// <summary>The red button is enabled only when the typed text matches exactly (case-sensitive).</summary>
        private void txtConfirm_TextChanged(object sender, EventArgs e)
        {
            btnConfirm.Enabled = txtConfirm.Text == requiredText;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Double check (Enter could reach the AcceptButton): never confirm without the text
            if (requiredText != "" && txtConfirm.Text != requiredText)
            {
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>Draws a thin border around the borderless window.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(Theme.Border))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }
    }
}
