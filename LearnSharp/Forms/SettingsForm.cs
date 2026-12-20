using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using LearnSharp.Controls;
using LearnSharp.Data;
using LearnSharp.Models;
using LearnSharp.Services;
using LearnSharp.Theming;

namespace LearnSharp.Forms
{
    /// <summary>
    /// Settings page (students AND admins): light/dark theme, compact sidebar,
    /// account information, "change my password", the data folder (with "Open folder")
    /// and the About card (name, version, technology). The choices are saved in settings.ini.
    /// </summary>
    public partial class SettingsForm : PageForm
    {
        private readonly AuthService authService = new AuthService();

        // True while we fill the toggles in Load, so their CheckedChanged events do nothing.
        private bool loading;

        /// <summary>Creates the page.</summary>
        public SettingsForm()
        {
            InitializeComponent();
        }

        /// <summary>Settings is used by both shells, so the breadcrumb follows the role.</summary>
        public override string Breadcrumb
        {
            get { return (Session.IsAdmin ? "Admin console" : "LearnSharp") + "  ›  Settings"; }
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            loading = true;
            tglDarkMode.Checked = Theme.IsDark;
            tglCollapse.Checked = AppSettings.SidebarCollapsed;
            loading = false;
            ShowAccount();
            ShowAbout();
            if (Session.IsAdmin)
            {
                txtNewPassword.PlaceholderText = "New password (8+ characters, a letter and a digit)";
            }
        }

        /// <summary>Fills the "Data & storage" and "About" cards.</summary>
        private void ShowAbout()
        {
            lblDataPath.Text = AppPaths.DataFolder;
            // The version comes from <Version> in LearnSharp.csproj (1.0.0), so it is never typed twice
            Version version = Assembly.GetExecutingAssembly().GetName().Version;
            lblVersion.Text = "Version " + version.Major + "." + version.Minor + "." + version.Build;
        }

        /// <summary>Opens the data folder in Windows Explorer.</summary>
        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo("explorer.exe", "\"" + AppPaths.DataFolder + "\"");
                startInfo.UseShellExecute = true;
                Process.Start(startInfo);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                MessageBox.Show("The folder could not be opened:\n" + AppPaths.DataFolder, "Open folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>Fills the "My account" card.</summary>
        private void ShowAccount()
        {
            User user = Session.CurrentUser;
            avatar.FullName = user.FullName;
            lblFullName.Text = user.FullName;
            lblUsername.Text = "@" + user.Username;
            pillRole.Text = user.Role;
            pillRole.PillColor = user.IsAdmin ? Theme.Accent : Theme.Success;
            pillRole.FitToText();
            string text = "Member since " + user.CreatedAt.ToString("dd MMMM yyyy");
            if (!user.IsAdmin)
            {
                text += "   ·   Level " + GamificationService.GetLevel(user.Xp) + "   ·   " + user.Xp + " XP";
            }
            lblMemberSince.Text = text;
        }

        private void tglDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            if (!loading && Shell != null)
            {
                Shell.SetDarkMode(tglDarkMode.Checked);
            }
        }

        private void tglCollapse_CheckedChanged(object sender, EventArgs e)
        {
            if (!loading && Shell != null)
            {
                Shell.SetSidebarCollapsed(tglCollapse.Checked);
            }
        }

        /// <summary>
        /// Checks the three boxes, then lets AuthService verify the old password
        /// and store the new salted hash.
        /// </summary>
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            txtOldPassword.ClearError();
            txtNewPassword.ClearError();
            txtConfirmPassword.ClearError();

            if (Validator.IsEmpty(txtOldPassword.Text))
            {
                txtOldPassword.ErrorText = "Please enter your current password.";
                return;
            }
            // Admins follow the stronger password policy (8+ characters, a letter and a digit, not a well-known password)
            if (Session.IsAdmin && !Validator.IsStrongAdminPassword(txtNewPassword.Text))
            {
                txtNewPassword.ErrorText = "Use " + Validator.AdminPasswordRule;
                return;
            }
            if (!Validator.IsValidPassword(txtNewPassword.Text))
            {
                txtNewPassword.ErrorText = "The new password needs at least 6 characters.";
                return;
            }
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                txtConfirmPassword.ErrorText = "The two passwords do not match.";
                return;
            }

            try
            {
                string error = authService.ChangePassword(Session.CurrentUser, txtOldPassword.Text,
                                                          txtNewPassword.Text, txtConfirmPassword.Text);
                if (error != "")
                {
                    txtOldPassword.ErrorText = error;
                    return;
                }
                txtOldPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
                ToastNotification.Show("Password changed", "Use the new password next time you sign in.", ToastType.Success);
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Keeps the toggle in sync when the theme is changed from the top bar.</summary>
        public override void OnThemeChanged()
        {
            loading = true;
            tglDarkMode.Checked = Theme.IsDark;
            tglCollapse.Checked = AppSettings.SidebarCollapsed;
            loading = false;
            ShowAccount();
        }
    }
}
