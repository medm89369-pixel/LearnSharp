using System;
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
    /// Admin dialog "Add user": full name, username, a temporary password and the role.
    /// Students can still register themselves on the login screen; this dialog is for the
    /// admin who wants to create an account for someone (for example a second admin).
    /// New ADMIN accounts must follow the strong password policy (8+ characters, a letter and a digit, not a well-known password).
    /// On success DialogResult = OK and CreatedUsername holds the new username.
    /// </summary>
    public partial class AddUserDialog : Form
    {
        private readonly AuthService authService = new AuthService();

        /// <summary>The username of the account that was created ("" until then).</summary>
        public string CreatedUsername { get; private set; }

        /// <summary>Creates the dialog.</summary>
        public AddUserDialog()
        {
            InitializeComponent();
            CreatedUsername = "";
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

        /// <summary>
        /// SECURITY (defense in depth, the same pattern as AdminPageForm): only the Manage users page
        /// opens this dialog, but the dialog checks the role again by itself. A non-admin gets
        /// "AccessDenied" in the activity log and the dialog closes before any field is shown.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            bool inDesigner = DesignMode ||
                System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
            if (!inDesigner && !AccessGuard.RequireAdmin("AddUserDialog"))
            {
                DialogResult = DialogResult.Cancel;
                // Close a moment later: closing a form in the middle of its own Load is not allowed.
                BeginInvoke(new MethodInvoker(this.Close));
                return;   // the Load event below is NOT raised
            }
            base.OnLoad(e);
        }

        private void AddUserDialog_Load(object sender, EventArgs e)
        {
            ThemeManager.Apply(this);
            BackColor = Theme.Surface;   // a dialog is a "card"
            lblIcon.Font = new Font(Theme.IconFontName, 20F);
            WindowEffects.RoundCorners(this);
            WindowEffects.MakeDraggable(this);

            cmbRole.Items.Add(User.RoleStudent);
            cmbRole.Items.Add(User.RoleAdmin);
            cmbRole.SelectedIndex = 0;   // the safe default: a student
            ActiveControl = txtFullName;
        }

        /// <summary>The password hint changes with the role, so the admin knows the rule before typing.</summary>
        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToString(cmbRole.SelectedItem) == User.RoleAdmin)
            {
                lblPolicy.Text = "Admins: 8+ characters, a letter and a digit, not admin123.";
            }
            else
            {
                lblPolicy.Text = "Students: at least 6 characters.";
            }
        }

        /// <summary>Validates with inline errors, then creates the account and logs "UserCreated".</summary>
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string role = Convert.ToString(cmbRole.SelectedItem);
            if (!ValidateFields(role))
            {
                return;
            }
            try
            {
                string username = txtUsername.Text.Trim();
                string error = authService.ValidateNewAccount(txtFullName.Text, username, txtPassword.Text, role);
                if (error != "")
                {
                    // The only problem the field checks cannot find: the username is taken
                    txtUsername.ErrorText = error;
                    return;
                }
                authService.CreateUser(txtFullName.Text.Trim(), username, txtPassword.Text, role);
                ActivityLogger.Log(ActivityLogger.UserCreated, username + " (" + role + ")");
                CreatedUsername = username;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Shows a red message under every wrong field. Returns true when all are fine.</summary>
        private bool ValidateFields(string role)
        {
            txtFullName.ClearError();
            txtUsername.ClearError();
            txtPassword.ClearError();
            bool valid = true;
            if (!Validator.MinLength(txtFullName.Text, 3))
            {
                txtFullName.ErrorText = "Full name must have at least 3 characters.";
                valid = false;
            }
            if (!Validator.IsValidUsername(txtUsername.Text.Trim()))
            {
                txtUsername.ErrorText = "3-20 characters: letters, digits or underscore.";
                valid = false;
            }
            if (role == User.RoleAdmin && !Validator.IsStrongAdminPassword(txtPassword.Text))
            {
                txtPassword.ErrorText = "Use " + Validator.AdminPasswordRule;
                valid = false;
            }
            else if (role != User.RoleAdmin && !Validator.IsValidPassword(txtPassword.Text))
            {
                txtPassword.ErrorText = "At least 6 characters.";
                valid = false;
            }
            return valid;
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
