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
    /// The sign-in window: borderless, rounded, draggable, with a brand panel on the left
    /// and the form on the right. "Create an account" slides the Register panel in,
    /// in the SAME window. On success DialogResult = OK and Session holds the user.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly AuthService authService = new AuthService();

        // 0 = login panel visible, 1 = register panel visible. Animated in 300 ms.
        private readonly Animation slideAnimation = new Animation();
        // 0 -> 1 in 400 ms: the "shake" after a wrong password
        private readonly Animation shakeAnimation = new Animation();
        // 0 -> 1 in 250 ms: fade in when the window opens
        private readonly Animation fadeAnimation = new Animation();

        private bool showingRegister;

        /// <summary>
        /// A username to fill in when the window opens (set by Program after the first-run setup).
        /// Empty = use the "Remember me" username instead.
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string PrefilledUsername { get; set; }

        /// <summary>Creates the form and wires the animations.</summary>
        public LoginForm()
        {
            InitializeComponent();
            slideAnimation.Tick += new EventHandler(this.SlideAnimation_Tick);
            slideAnimation.Finished += new EventHandler(this.SlideAnimation_Finished);
            shakeAnimation.Tick += new EventHandler(this.ShakeAnimation_Tick);
            fadeAnimation.Tick += new EventHandler(this.FadeAnimation_Tick);
        }

        /// <summary>
        /// Asks Windows for a drop shadow around this borderless window (CS_DROPSHADOW).
        /// </summary>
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

        private void LoginForm_Load(object sender, EventArgs e)
        {
            Theme.AdminMode = false;
            ThemeManager.Apply(this);
            WindowEffects.RoundCorners(this);
            // Borderless windows have no title bar, so we let the user drag these areas instead
            WindowEffects.MakeDraggable(pnlBrand);
            WindowEffects.MakeDraggable(pnlWindowBar);
            WindowEffects.MakeDraggable(pnlLogin);
            WindowEffects.MakeDraggable(pnlRegister);

            PositionPanels(0f);
            pnlRegister.Visible = true;
            pnlRegister.Enabled = false;   // not reachable with Tab while hidden

            // "Remember me" remembers ONLY the username, never the password
            if (!string.IsNullOrEmpty(PrefilledUsername))
            {
                txtUsername.Text = PrefilledUsername;
                ActiveControl = txtPassword;
            }
            else if (!string.IsNullOrEmpty(AppSettings.RememberedUsername))
            {
                txtUsername.Text = AppSettings.RememberedUsername;
                chkRemember.Checked = true;
                ActiveControl = txtPassword;
            }
            else
            {
                ActiveControl = txtUsername;
            }
            Opacity = 0;
        }

        /// <summary>Fade in when the window appears.</summary>
        private void LoginForm_Shown(object sender, EventArgs e)
        {
            fadeAnimation.AnimateTo(1f, 250);
            // Right after the first-run setup: confirm that the administrator account exists
            if (!string.IsNullOrEmpty(PrefilledUsername))
            {
                ToastNotification.Show("Setup complete",
                    "The administrator account \"" + PrefilledUsername + "\" is ready. Please sign in.", ToastType.Success);
            }
        }

        private void FadeAnimation_Tick(object sender, EventArgs e)
        {
            Opacity = fadeAnimation.Value;
        }

        // ---------------- Sign in ----------------

        /// <summary>Validates the fields, then asks AuthService to check the password.</summary>
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            txtUsername.ClearError();
            txtPassword.ClearError();
            bool valid = true;
            if (Validator.IsEmpty(txtUsername.Text))
            {
                txtUsername.ErrorText = "Please enter your username.";
                valid = false;
            }
            if (Validator.IsEmpty(txtPassword.Text))
            {
                txtPassword.ErrorText = "Please enter your password.";
                valid = false;
            }
            if (!valid)
            {
                Shake();
                return;
            }

            btnSignIn.IsLoading = true;   // spinner while we check
            try
            {
                string errorMessage;
                User user = authService.Login(txtUsername.Text, txtPassword.Text, out errorMessage);
                if (user == null)
                {
                    txtPassword.ErrorText = errorMessage;
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    Shake();
                    return;
                }

                AppSettings.RememberedUsername = chkRemember.Checked ? user.Username : "";
                AppSettings.Save();
                Session.Start(user);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSignIn.IsLoading = false;
            }
        }

        /// <summary>Caps Lock warning: shown as a hint under the password box.</summary>
        private void txtPassword_KeyUp(object sender, KeyEventArgs e)
        {
            UpdateCapsLockHint();
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            UpdateCapsLockHint();
        }

        private void UpdateCapsLockHint()
        {
            txtPassword.HintText = Control.IsKeyLocked(Keys.CapsLock) ? "⚠  Caps Lock is on" : "";
        }

        // ---------------- Register ----------------

        /// <summary>Checks every field, shows errors under the fields, then creates a Student account.</summary>
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (!ValidateRegisterFields())
            {
                Shake();
                return;
            }
            try
            {
                string error = authService.Register(txtFullName.Text, txtNewUsername.Text,
                    txtNewPassword.Text, txtConfirmPassword.Text);
                if (error != "")
                {
                    // The only error the fields cannot catch is "username already taken"
                    txtNewUsername.ErrorText = error;
                    Shake();
                    return;
                }
                ToastNotification.Show("Account created", "Welcome, " + txtFullName.Text.Trim() + "! You can sign in now.", ToastType.Success);
                txtUsername.Text = txtNewUsername.Text.Trim();
                txtPassword.Clear();
                ClearRegisterFields();
                ShowLoginPanel();
                txtPassword.Focus();
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Inline validation of the register fields. Returns true when all are fine.</summary>
        private bool ValidateRegisterFields()
        {
            bool valid = true;
            if (!Validator.MinLength(txtFullName.Text, 3))
            {
                txtFullName.ErrorText = "Full name must have at least 3 characters.";
                valid = false;
            }
            if (!Validator.IsValidUsername(txtNewUsername.Text.Trim()))
            {
                txtNewUsername.ErrorText = "3-20 characters: letters, digits or underscore.";
                valid = false;
            }
            if (!Validator.IsValidPassword(txtNewPassword.Text))
            {
                txtNewPassword.ErrorText = "Password must have at least 6 characters.";
                valid = false;
            }
            if (txtConfirmPassword.Text != txtNewPassword.Text || txtConfirmPassword.Text.Length == 0)
            {
                txtConfirmPassword.ErrorText = "The two passwords do not match.";
                valid = false;
            }
            return valid;
        }

        /// <summary>Live password strength meter and "passwords match" indicator.</summary>
        private void txtRegisterPasswords_TextChanged(object sender, EventArgs e)
        {
            int strength = Validator.GetPasswordStrength(txtNewPassword.Text);
            pbStrength.Value = strength;
            string[] names = { "", "Weak", "Medium", "Strong" };
            Color[] colors = { Theme.TextMuted, Theme.Danger, Theme.Warning, Theme.Success };
            lblStrength.Text = names[strength];
            lblStrength.ForeColor = colors[strength];
            pbStrength.BarColor = colors[strength];

            if (txtConfirmPassword.Text.Length == 0)
            {
                lblMatch.Text = "";
            }
            else if (txtConfirmPassword.Text == txtNewPassword.Text)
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

        private void ClearRegisterFields()
        {
            txtFullName.Clear();
            txtNewUsername.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
            txtFullName.ClearError();
            txtNewUsername.ClearError();
            txtNewPassword.ClearError();
            txtConfirmPassword.ClearError();
            lblMatch.Text = "";
        }

        // ---------------- Slide between Login and Register ----------------

        private void lnkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            showingRegister = true;
            AcceptButton = btnCreateAccount;
            slideAnimation.AnimateTo(1f, 300);
            txtFullName.Focus();
        }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLoginPanel();
        }

        private void ShowLoginPanel()
        {
            showingRegister = false;
            AcceptButton = btnSignIn;
            slideAnimation.AnimateTo(0f, 300);
        }

        /// <summary>
        /// progress 0 = login in view; 1 = register in view.
        /// Both panels move together to the left, like pages of a carousel.
        /// </summary>
        private void PositionPanels(float progress)
        {
            int width = pnlHost.ClientSize.Width;
            int offset = (int)(width * progress);
            pnlLogin.SetBounds(-offset, 0, width, pnlHost.ClientSize.Height);
            pnlRegister.SetBounds(width - offset, 0, width, pnlHost.ClientSize.Height);
        }

        private void SlideAnimation_Tick(object sender, EventArgs e)
        {
            PositionPanels(slideAnimation.Value);
        }

        /// <summary>When the slide is finished, the hidden panel must not take the Tab focus.</summary>
        private void SlideAnimation_Finished(object sender, EventArgs e)
        {
            pnlLogin.Enabled = !showingRegister;
            pnlRegister.Enabled = showingRegister;
        }

        // ---------------- Shake ----------------

        /// <summary>Shakes the visible panel left and right (a wrong password "no").</summary>
        private void Shake()
        {
            shakeAnimation.SetValue(0f);
            shakeAnimation.AnimateTo(1f, 400);
        }

        /// <summary>
        /// The offset is a sine wave (left, right, left...) that gets smaller over time:
        /// sin(progress * 6 * PI) gives 3 swings, (1 - progress) makes them fade out.
        /// </summary>
        private void ShakeAnimation_Tick(object sender, EventArgs e)
        {
            float progress = shakeAnimation.Value;
            int offset = (int)(Math.Sin(progress * Math.PI * 6) * DrawingHelper.Scale(this, 12) * (1 - progress));
            PositionPanels(slideAnimation.Value);
            Panel visible = showingRegister ? pnlRegister : pnlLogin;
            visible.Left += offset;
        }

        // ---------------- Window buttons ----------------

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        /// <summary>Frees the animation timers.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            slideAnimation.Dispose();
            shakeAnimation.Dispose();
            fadeAnimation.Dispose();
            base.OnFormClosed(e);
        }
    }
}
