using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// SQL for the UserBadges table: which user earned which badge, and when.
    /// The pair (UserId, BadgeCode) is UNIQUE, so a badge can never be earned twice.
    /// (Not an IRepository: a badge row has no fields to edit, it is only added or read.)
    /// </summary>
    public class UserBadgeRepository
    {
        /// <summary>Returns badge code -> date earned for one user.</summary>
        public Dictionary<string, DateTime> GetForUser(int userId)
        {
            Dictionary<string, DateTime> badges = new Dictionary<string, DateTime>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT BadgeCode, EarnedAt FROM UserBadges WHERE UserId = @userId";
                    command.Parameters.AddWithValue("@userId", userId);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            badges[reader.GetString(0)] = Database.FromDbDate(reader.GetString(1));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the badges.", ex);
            }
            return badges;
        }

        /// <summary>
        /// Gives a badge to a user. Returns true when it is NEW, false when they already had it.
        /// "INSERT OR IGNORE" skips the row quietly when the UNIQUE rule would be broken.
        /// </summary>
        public bool Award(int userId, string badgeCode, DateTime earnedAt)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT OR IGNORE INTO UserBadges (UserId, BadgeCode, EarnedAt) VALUES (@userId, @code, @earnedAt)";
                    command.Parameters.AddWithValue("@userId", userId);
                    command.Parameters.AddWithValue("@code", badgeCode);
                    command.Parameters.AddWithValue("@earnedAt", Database.ToDbDate(earnedAt));
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not save the badge.", ex);
            }
        }

        /// <summary>How many badges a user has.</summary>
        public int CountForUser(int userId)
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM UserBadges WHERE UserId = @userId", "@userId", userId);
        }
    }
}
