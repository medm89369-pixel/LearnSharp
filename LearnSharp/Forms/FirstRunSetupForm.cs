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
    /// FIRST-RUN SETUP: shown by Program.Main only when the database has NO admin account,
    /// which means the app was just installed (or its data folder was reset).
    ///
    /// WHY THIS EXISTS: many products used to ship with the same default login on every
    /// installation (user "admin" + a fixed password). Those passwords are printed in manuals and on the internet,
    /// so attackers try them first, and many installations never change them. That is a
    /// well-known security hole. LearnSharp has NO default account: the first person who
    /// starts the app decides the administrator's username and a strong password here.
    ///
    /// On success DialogResult = OK and CreatedUsername holds the new admin's username,
    /// so the login screen can pre-fill it and show the "Setup complete" toast. (The toast is
    /// shown by the login window, not here: a toast opened while this modal dialog is closing
    /// would belong to a window that no longer exists.) Closing the window without creating an admin
    /// returns Cancel, and Program.Main then exits the app.
    /// </summary>
    public partial class FirstRunSetupForm : Form
    {
        private readonly AuthService authService = new AuthService();

        // 0 -> 1 in 250 ms: fade in when the window opens
        private readonly Animation fadeAnimation = new Animation();

        /// <summary>The username of the admin that was created ("" until then).</summary>
        public string CreatedUsername { get; private set; }

        /// <summary>Creates the form and wires the fade-in animation.</summary>
        public FirstRunSetupForm()
        {
            InitializeComponent();
            CreatedUsername = "";
            fadeAnimation.Tick += new EventHandler(this.FadeAnimation_Tick);
        }

        /// <summary>Asks Windows for a drop shadow around this borderless window (CS_DROPSHADOW).</summary>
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

        private void FirstRunSetupForm_Load(object sender, EventArgs e)
        {
            Theme.AdminMode = false;
            ThemeManager.Apply(this);
            WindowEffects.RoundCorners(this);
            // Borderless windows have no title bar, so these areas can be dragged instead
            WindowEffects.MakeDraggable(pnlBrand);
            WindowEffects.MakeDraggable(pnlWindowBar);
            WindowEffects.MakeDraggable(pnlForm);
            UpdatePasswordIndicators();
            ActiveControl = txtFullName;
            Opacity = 0;
        }

        private void FirstRunSetupForm_Shown(object sender, EventArgs e)
        {
            fadeAnimation.AnimateTo(1f, 250);
        }

        private void FadeAnimation_Tick(object sender, EventArgs e)
        {
            Opacity = fadeAnimation.Value;
        }

        /// <summary>
        /// Validates the fields (inline errors), creates the admin with AuthService.CreateUser,
        /// writes "SetupCompleted" to the activity log and closes with OK.
        /// </summary>
        private void btnCreateAdmin_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return;
            }
            try
            {
                string username = txtUsername.Text.Trim();
                // The same check the "Add user" dialog uses (role Admin = strong password policy)
                string error = authService.ValidateNewAccount(txtFullName.Text, username, txtPassword.Text, User.RoleAdmin);
                if (error != "")
                {
                    txtUsername.ErrorText = error;
                    return;
                }

                int adminId = authService.CreateUser(txtFullName.Text.Trim(), username, txtPassword.Text, User.RoleAdmin);
                ActivityLogger.Log(adminId, ActivityLogger.SetupCompleted, "Administrator \"" + username + "\" created");

                CreatedUsername = username;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Shows a red message under every wrong field. Returns true when all fields are fine.</summary>
        private bool ValidateFields()
        {
            txtFullName.ClearError();
            txtUsername.ClearError();
            txtPassword.ClearError();
            txtConfirmPassword.ClearError();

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
            if (!Validator.IsStrongAdminPassword(txtPassword.Text))
            {
                txtPassword.ErrorText = "Use " + Validator.AdminPasswordRule;
                valid = false;
            }
            if (txtConfirmPassword.Text.Length == 0 || txtConfirmPassword.Text != txtPassword.Text)
            {
                txtConfirmPassword.ErrorText = "The two passwords do not match.";
                valid = false;
            }
            return valid;
        }

        private void txtPasswords_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordIndicators();
        }

        /// <summary>Live password strength meter and "passwords match" indicator.</summary>
        private void UpdatePasswordIndicators()
        {
            int strength = Validator.GetPasswordStrength(txtPassword.Text);
            // A password that breaks the admin policy is never shown as better than "Weak"
            if (strength > 1 && !Validator.IsStrongAdminPassword(txtPassword.Text))
            {
                strength = 1;
            }
            string[] names = { "", "Weak", "Medium", "Strong" };
            Color[] colors = { Theme.TextMuted, Theme.Danger, Theme.Warning, Theme.Success };
            pbStrength.Value = strength;
            pbStrength.BarColor = colors[strength];
            lblStrength.Text = names[strength];
            lblStrength.ForeColor = colors[strength];

            if (txtConfirmPassword.Text.Length == 0)
            {
                lblMatch.Text = "";
            }
            else if (txtConfirmPassword.Text == txtPassword.Text)
            {
                lblMatch.Text = "✓  Passwords match";
                lblMatch.ForeColor = Theme.Success;
            }
            else
            {
                lblMatch.Text = "✗  Passwords do not match yet";
                lblMatch.ForeColor = Theme.Danger;
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        /// <summary>Frees the animation timer.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            fadeAnimation.Dispose();
            base.OnFormClosed(e);
        }
    }
}
