using LearnSharp.Models;

namespace LearnSharp.Services
{
    /// <summary>
    /// The security rules for managing accounts, in ONE place (ManageUsersForm and the security
    /// tests both use them):
    ///   1. An admin can not delete, deactivate or demote THEIR OWN account.
    ///   2. The LAST active admin can never be demoted, deactivated or deleted
    ///      (otherwise nobody could ever log in to the admin console again).
    /// Every method returns "" when the action is allowed, otherwise the reason.
    /// The number of active admins is passed in, so this class needs no database and is easy to test.
    /// </summary>
    public static class UserRules
    {
        /// <summary>True when target is an active admin and no other active admin exists.</summary>
        public static bool IsLastActiveAdmin(User target, int activeAdminCount)
        {
            return target != null && target.IsAdmin && target.IsActive && activeAdminCount <= 1;
        }

        /// <summary>True when target is the account of the user who is doing the change.</summary>
        public static bool IsSelf(User currentUser, User target)
        {
            return currentUser != null && target != null && currentUser.Id == target.Id;
        }

        /// <summary>
        /// Checks a change of role and/or active flag. Only a change that REMOVES admin rights
        /// (new role Student, or deactivated) can break the rules.
        /// </summary>
        public static string CheckRoleOrStatusChange(User currentUser, User target, string newRole,
            bool newActive, int activeAdminCount)
        {
            bool losesAdminRights = newRole != User.RoleAdmin || !newActive;
            if (!losesAdminRights)
            {
                return "";
            }
            if (IsSelf(currentUser, target))
            {
                return "You cannot remove your own admin role or deactivate your own account.";
            }
            if (IsLastActiveAdmin(target, activeAdminCount))
            {
                return "This is the last active admin. Make another user admin first.";
            }
            return "";
        }

        /// <summary>Checks a delete: never yourself, never the last active admin.</summary>
        public static string CheckDelete(User currentUser, User target, int activeAdminCount)
        {
            if (IsSelf(currentUser, target))
            {
                return "You cannot delete your own account.";
            }
            if (IsLastActiveAdmin(target, activeAdminCount))
            {
                return "This is the last active admin and cannot be deleted.";
            }
            return "";
        }
    }
}
