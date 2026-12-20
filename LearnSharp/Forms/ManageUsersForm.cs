using System;
using System.Collections.Generic;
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
    /// Admin page for user accounts: add a user (AddUserDialog), change the full name and role,
    /// activate / deactivate, unlock a locked account, reset the password or delete the account.
    ///
    /// SECURITY RULES (checked here in code, not only by disabling buttons):
    ///   1. An admin can not delete, deactivate or demote THEIR OWN account.
    ///   2. The LAST active admin can never be demoted, deactivated or deleted
    ///      (otherwise nobody could log in to the admin console any more).
    ///   3. Deleting a user needs the admin to TYPE the username in a ConfirmDialog.
    /// </summary>
    public partial class ManageUsersForm : AdminPageForm
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly AuthService authService = new AuthService();

        private List<User> allUsers = new List<User>();
        private User selectedUser;   // null = nothing selected

        /// <summary>Creates the page.</summary>
        public ManageUsersForm()
        {
            InitializeComponent();
            dgvUsers.AutoGenerateColumns = false;
        }

        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            if (IsInDesigner)
            {
                return;
            }
            cmbRole.Items.Add(User.RoleAdmin);
            cmbRole.Items.Add(User.RoleStudent);
            LoadUsers();
        }

        /// <summary>Ctrl+S saves (POLYMORPHISM: overrides PageForm.HandleShortcut).</summary>
        public override bool HandleShortcut(Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                SaveUser();
                return true;
            }
            return false;
        }

        /// <summary>Reads all users from the database.</summary>
        private void LoadUsers()
        {
            try
            {
                allUsers = userRepository.GetAll();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
            ShowFilteredList();
        }

        /// <summary>Live filter on the full name and the username.</summary>
        private void ShowFilteredList()
        {
            string search = txtSearch.Text.Trim().ToLower();
            List<User> visible = new List<User>();
            foreach (User user in allUsers)
            {
                if (search == "" || user.Username.ToLower().Contains(search) || user.FullName.ToLower().Contains(search))
                {
                    visible.Add(user);
                }
            }
            dgvUsers.DataSource = visible;
            lblCount.Text = visible.Count + " of " + allUsers.Count + " users";
            dgvUsers.Visible = visible.Count > 0;
            lblEmpty.Visible = visible.Count == 0;
            ClearFields();
        }

        /// <summary>Nothing selected: empty and disable the edit card.</summary>
        private void ClearFields()
        {
            selectedUser = null;
            dgvUsers.ClearSelection();
            lblUsernameValue.Text = "";
            lblInfo.Text = "";
            txtFullName.Clear();
            cmbRole.SelectedIndex = -1;
            tglActive.Checked = false;
            txtNewPassword.Clear();
            txtNewPassword.ClearError();
            ShowLockState();
            UpdateButtons();
        }

        /// <summary>True when the selected user is the admin who is logged in now.</summary>
        private bool IsSelf()
        {
            return UserRules.IsSelf(Session.CurrentUser, selectedUser);
        }

        /// <summary>True when this user is the only active admin left (rule 2, see UserRules).</summary>
        private bool IsLastActiveAdmin(User user)
        {
            return UserRules.IsLastActiveAdmin(user, GetActiveAdminCount());
        }

        /// <summary>
        /// Number of active admins. If the database cannot answer we return 0,
        /// so the rules treat every admin as "the last one": when in doubt, protect the account.
        /// </summary>
        private int GetActiveAdminCount()
        {
            try
            {
                return userRepository.CountActiveAdmins();
            }
            catch (DatabaseException)
            {
                return 0;
            }
        }

        /// <summary>Enables only what makes sense (and is allowed) for the current selection.</summary>
        private void UpdateButtons()
        {
            bool hasUser = selectedUser != null;
            bool isSelf = IsSelf();
            bool isLastAdmin = IsLastActiveAdmin(selectedUser);
            bool isProtected = isSelf || isLastAdmin;

            txtFullName.Enabled = hasUser;
            // The Role box stays enabled: Windows draws a DISABLED ComboBox white, which looks
            // broken in dark mode. The rules are still safe - SaveUser checks them (Rule 1 and 2).
            cmbRole.Enabled = true;
            tglActive.Enabled = hasUser && !isProtected;
            btnSave.Enabled = hasUser;
            btnDelete.Enabled = hasUser && !isProtected;
            txtNewPassword.Enabled = hasUser;
            btnResetPassword.Enabled = hasUser;

            if (!hasUser)
            {
                lblMode.Text = "Select a user";
                lblModeSub.Text = "Click a user in the list to edit the account.";
            }
            else if (isSelf)
            {
                lblMode.Text = "Your own account";
                lblModeSub.Text = "You can change your name and password, but not your role or status.";
            }
            else if (isLastAdmin)
            {
                lblMode.Text = "Editing user #" + selectedUser.Id;
                lblModeSub.Text = "This is the last active admin, so it is protected.";
            }
            else
            {
                lblMode.Text = "Editing user #" + selectedUser.Id;
                lblModeSub.Text = "Change the fields and click Save (Ctrl+S).";
            }
        }

        /// <summary>Shows the login security state (failed logins, lock) and the Unlock button.</summary>
        private void ShowLockState()
        {
            if (selectedUser == null)
            {
                SetLockLabel("", "muted");
                btnUnlock.Visible = false;
                return;
            }
            if (selectedUser.IsLocked)
            {
                SetLockLabel("🔒 Locked until " + selectedUser.LockedUntil.Value.ToString("HH:mm") +
                             " (" + selectedUser.FailedAttempts + " failed logins)", "danger");
            }
            else if (selectedUser.FailedAttempts > 0)
            {
                SetLockLabel("⚠ " + selectedUser.FailedAttempts + " failed login(s)", "warning");
            }
            else
            {
                SetLockLabel("✓ No failed logins", "muted");
            }
            btnUnlock.Visible = selectedUser.IsLocked || selectedUser.FailedAttempts > 0;
        }

        /// <summary>
        /// Sets the text and the color ROLE of the lock label. We change the Tag too,
        /// so the ThemeManager keeps the right color after a light/dark switch.
        /// </summary>
        private void SetLockLabel(string text, string role)
        {
            lblLockState.Text = text;
            lblLockState.Tag = role;
            if (role == "danger")
            {
                lblLockState.ForeColor = Theme.Danger;
            }
            else if (role == "warning")
            {
                lblLockState.ForeColor = Theme.Warning;
            }
            else
            {
                lblLockState.ForeColor = Theme.TextSecondary;
            }
        }

        /// <summary>
        /// When the grid is filled it selects the first row by itself.
        /// We undo that, so the edit card stays empty until the admin really clicks a row.
        /// </summary>
        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ClearFields();
        }

        /// <summary>Copies the selected user into the fields.</summary>
        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                return;
            }
            User user = dgvUsers.SelectedRows[0].DataBoundItem as User;
            if (user == null)
            {
                return;
            }
            selectedUser = user;
            lblUsernameValue.Text = "@" + user.Username;
            lblInfo.Text = "Member since " + user.CreatedAt.ToString("dd MMM yyyy") + "  ·  ⭐ " + user.Xp +
                           " XP  ·  Level " + GamificationService.GetLevel(user.Xp) + "  ·  🔥 " + user.StreakDays + " day streak";
            txtFullName.Text = user.FullName;
            cmbRole.SelectedItem = user.Role;
            tglActive.Checked = user.IsActive;
            txtNewPassword.Clear();
            txtNewPassword.ClearError();
            ShowLockState();
            UpdateButtons();
        }

        /// <summary>Role, status and login state are drawn as colored badges.</summary>
        private void dgvUsers_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            User user = dgvUsers.Rows[e.RowIndex].DataBoundItem as User;
            if (user == null)
            {
                return;
            }
            if (e.ColumnIndex == colRole.Index)
            {
                GridStyler.PaintBadgeCell(e, user.Role, user.IsAdmin ? Theme.Accent2 : Theme.Info);
            }
            else if (e.ColumnIndex == colActive.Index)
            {
                GridStyler.PaintBadgeCell(e, user.IsActive ? "Active" : "Inactive", user.IsActive ? Theme.Success : Theme.TextMuted);
            }
            else if (e.ColumnIndex == colLocked.Index)
            {
                if (user.IsLocked)
                {
                    GridStyler.PaintBadgeCell(e, "Locked", Theme.Danger);
                }
                else
                {
                    GridStyler.PaintBadgeCell(e, "OK", Theme.Success);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveUser();
        }

        /// <summary>Saves the full name, role and active flag (after checking the security rules).</summary>
        private void SaveUser()
        {
            if (selectedUser == null)
            {
                return;
            }
            string newRole = Convert.ToString(cmbRole.SelectedItem);
            bool newActive = tglActive.Checked;

            // Rule 1 (never yourself) and Rule 2 (never the last active admin), see UserRules
            string ruleError = UserRules.CheckRoleOrStatusChange(Session.CurrentUser, selectedUser,
                newRole, newActive, GetActiveAdminCount());
            if (ruleError != "")
            {
                MessageBox.Show(ruleError, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = new User();
            user.Id = selectedUser.Id;
            user.Username = selectedUser.Username;
            user.FullName = txtFullName.Text.Trim();
            user.Role = newRole;
            user.IsActive = newActive;

            string error = user.Validate();   // POLYMORPHISM: User's own Validate()
            if (error != "")
            {
                MessageBox.Show(error, "Please check the user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                userRepository.Update(user);
                ActivityLogger.Log(ActivityLogger.UserUpdated,
                    user.Username + ": " + user.Role + ", " + (user.IsActive ? "active" : "inactive"));

                if (IsSelf())
                {
                    // Show the new name in the top bar at once
                    Session.CurrentUser.FullName = user.FullName;
                    if (Shell != null)
                    {
                        Shell.RefreshUserInfo();
                    }
                }
                ToastNotification.Show("User saved", "\"" + user.Username + "\" was updated.", ToastType.Success);
                LoadUsers();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Removes the lock and the failed-login counter.</summary>
        private void btnUnlock_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                return;
            }
            try
            {
                userRepository.UpdateLoginState(selectedUser.Id, 0, null);
                ActivityLogger.Log(ActivityLogger.UserUpdated, selectedUser.Username + ": account unlocked");
                ToastNotification.Show("Account unlocked", "\"" + selectedUser.Username + "\" can log in again.", ToastType.Success);
                LoadUsers();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Gives the selected user a new password (hashed with a new salt) after a confirmation.</summary>
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                return;
            }
            if (!Validator.IsValidPassword(txtNewPassword.Text))
            {
                txtNewPassword.ErrorText = "At least 6 characters (admins: 8, with a letter and a digit).";
                txtNewPassword.Focus();
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Give \"" + selectedUser.Username + "\" a new password?\n\nThe old password will stop working.",
                "Confirm password reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string error = authService.ResetPassword(selectedUser.Id, txtNewPassword.Text);
                if (error != "")
                {
                    txtNewPassword.ErrorText = error;
                    return;
                }
                // A new password also removes the lock and the wrong-password counter: the admin
                // helped the user, so the user must be able to sign in with the new password at once.
                userRepository.UpdateLoginState(selectedUser.Id, 0, null);
                ActivityLogger.Log(ActivityLogger.PasswordReset, selectedUser.Username + " (account unlocked)");
                txtNewPassword.Clear();
                ToastNotification.Show("Password reset",
                    "\"" + selectedUser.Username + "\" has a new password. The account is unlocked and can sign in now.",
                    ToastType.Success);
                LoadUsers();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>
        /// Deletes the selected user. Never yourself, never the last admin, and only after
        /// the admin typed the username in the ConfirmDialog (rule 3).
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                return;
            }
            string ruleError = UserRules.CheckDelete(Session.CurrentUser, selectedUser, GetActiveAdminCount());
            if (ruleError != "")
            {
                MessageBox.Show(ruleError, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = selectedUser.Username;
            bool confirmed = ConfirmDialog.Ask(this, "Delete user \"" + username + "\"?",
                "The account, its quiz results and its badges will be deleted. This cannot be undone.", username);
            if (!confirmed)
            {
                return;
            }

            try
            {
                userRepository.Delete(selectedUser.Id);
                ActivityLogger.Log(ActivityLogger.UserDeleted, username);
                ToastNotification.Show("User deleted", "\"" + username + "\" was deleted.", ToastType.Success);
                LoadUsers();
            }
            catch (DatabaseException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        /// <summary>Opens the "Add user" dialog; after a new account was created the list is reloaded.</summary>
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (AddUserDialog dialog = new AddUserDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    ToastNotification.Show("User created", "\"" + dialog.CreatedUsername + "\" can sign in now.", ToastType.Success);
                    LoadUsers();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        /// <summary>Live filter: the grid changes while the admin types.</summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowFilteredList();
        }
    }
}
