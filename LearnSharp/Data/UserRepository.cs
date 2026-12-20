using System;
using System.Collections.Generic;
using LearnSharp.Models;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// All SQL for the Users table. Implements IRepository&lt;User&gt; (INHERITANCE of an interface).
    /// Every query uses parameters (@name) so user input can never change the SQL (no SQL injection).
    /// </summary>
    public class UserRepository : IRepository<User>
    {
        private const string SelectColumns =
            "SELECT Id, Username, PasswordHash, Salt, FullName, Role, IsActive, CreatedAt, " +
            "Xp, StreakDays, LastActiveDate, FailedAttempts, LockedUntil FROM Users";

        /// <summary>Returns all users ordered by username.</summary>
        public List<User> GetAll()
        {
            List<User> users = new List<User>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = SelectColumns + " ORDER BY Username";
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(ReadUser(reader));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the users.", ex);
            }
            return users;
        }

        /// <summary>Returns one user by Id, or null.</summary>
        public User GetById(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = SelectColumns + " WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return ReadUser(reader);
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the user.", ex);
            }
            return null;
        }

        /// <summary>Returns the user with this username (case-insensitive), or null.</summary>
        public User GetByUsername(string username)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = SelectColumns + " WHERE Username = @username COLLATE NOCASE";
                    command.Parameters.AddWithValue("@username", username);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return ReadUser(reader);
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the user.", ex);
            }
            return null;
        }

        /// <summary>True when a user with this username already exists.</summary>
        public bool UsernameExists(string username)
        {
            return GetByUsername(username) != null;
        }

        /// <summary>Inserts a new user and returns the new Id.</summary>
        public int Add(User item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO Users (Username, PasswordHash, Salt, FullName, Role, IsActive, CreatedAt) " +
                        "VALUES (@username, @hash, @salt, @fullName, @role, @isActive, @createdAt); " +
                        "SELECT last_insert_rowid();";
                    command.Parameters.AddWithValue("@username", item.Username);
                    command.Parameters.AddWithValue("@hash", item.PasswordHash);
                    command.Parameters.AddWithValue("@salt", item.Salt);
                    command.Parameters.AddWithValue("@fullName", item.FullName);
                    command.Parameters.AddWithValue("@role", item.Role);
                    command.Parameters.AddWithValue("@isActive", item.IsActive ? 1 : 0);
                    command.Parameters.AddWithValue("@createdAt", Database.ToDbDate(item.CreatedAt));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not save the user."), ex);
            }
        }

        /// <summary>Updates name, role and active flag (the password has its own method).</summary>
        public bool Update(User item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "UPDATE Users SET FullName = @fullName, Role = @role, IsActive = @isActive WHERE Id = @id";
                    command.Parameters.AddWithValue("@fullName", item.FullName);
                    command.Parameters.AddWithValue("@role", item.Role);
                    command.Parameters.AddWithValue("@isActive", item.IsActive ? 1 : 0);
                    command.Parameters.AddWithValue("@id", item.Id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not update the user.", ex);
            }
        }

        /// <summary>Stores a new password hash and salt for a user.</summary>
        public bool UpdatePassword(int userId, string passwordHash, string salt)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "UPDATE Users SET PasswordHash = @hash, Salt = @salt WHERE Id = @id";
                    command.Parameters.AddWithValue("@hash", passwordHash);
                    command.Parameters.AddWithValue("@salt", salt);
                    command.Parameters.AddWithValue("@id", userId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not change the password.", ex);
            }
        }

        /// <summary>Deletes a user. Their quiz attempts are removed too (ON DELETE CASCADE).</summary>
        public bool Delete(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM Users WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not delete the user.", ex);
            }
        }

        /// <summary>Returns how many users exist.</summary>
        public int Count()
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM Users");
        }

        /// <summary>How many ACTIVE admins exist. Used so the last admin can never be removed.</summary>
        public int CountActiveAdmins()
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM Users WHERE Role = 'Admin' AND IsActive = 1");
        }

        /// <summary>
        /// Number of admin accounts (active or not). Program.Main uses it: 0 means the app was just
        /// installed, so the first-run setup must create the administrator.
        /// </summary>
        public int CountAdmins()
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM Users WHERE Role = 'Admin'");
        }

        /// <summary>Number of users per role, for the "users by role" donut chart.</summary>
        public List<KeyValuePair<string, double>> CountByRole()
        {
            List<KeyValuePair<string, double>> result = new List<KeyValuePair<string, double>>();
            result.Add(new KeyValuePair<string, double>("Students",
                Database.ExecuteCount("SELECT COUNT(*) FROM Users WHERE Role = 'Student'")));
            result.Add(new KeyValuePair<string, double>("Admins",
                Database.ExecuteCount("SELECT COUNT(*) FROM Users WHERE Role = 'Admin'")));
            return result;
        }

        /// <summary>
        /// Saves the login security state: wrong password counter and lock time.
        /// lockedUntil = null removes the lock.
        /// </summary>
        public void UpdateLoginState(int userId, int failedAttempts, DateTime? lockedUntil)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "UPDATE Users SET FailedAttempts = @failed, LockedUntil = @locked WHERE Id = @id";
                    command.Parameters.AddWithValue("@failed", failedAttempts);
                    command.Parameters.AddWithValue("@locked", ToDbValue(lockedUntil));
                    command.Parameters.AddWithValue("@id", userId);
                    command.ExecuteNonQuery();
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not update the login state.", ex);
            }
        }

        /// <summary>Saves the gamification values: XP, streak and last active day.</summary>
        public void UpdateProgress(int userId, int xp, int streakDays, DateTime? lastActiveDate)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "UPDATE Users SET Xp = @xp, StreakDays = @streak, LastActiveDate = @last WHERE Id = @id";
                    command.Parameters.AddWithValue("@xp", xp);
                    command.Parameters.AddWithValue("@streak", streakDays);
                    command.Parameters.AddWithValue("@last", ToDbValue(lastActiveDate));
                    command.Parameters.AddWithValue("@id", userId);
                    command.ExecuteNonQuery();
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not save the learning progress.", ex);
            }
        }

        /// <summary>A nullable date becomes text, or DBNull (SQL NULL) when it has no value.</summary>
        private static object ToDbValue(DateTime? date)
        {
            if (date.HasValue)
            {
                return Database.ToDbDate(date.Value);
            }
            return DBNull.Value;
        }

        /// <summary>Reads a nullable date column.</summary>
        private static DateTime? ReadNullableDate(SqliteDataReader reader, int index)
        {
            if (reader.IsDBNull(index))
            {
                return null;
            }
            return Database.FromDbDate(reader.GetString(index));
        }

        /// <summary>Copies the current row of the reader into a new User object.</summary>
        private static User ReadUser(SqliteDataReader reader)
        {
            User user = new User();
            user.Id = reader.GetInt32(0);
            user.Username = reader.GetString(1);
            user.PasswordHash = reader.GetString(2);
            user.Salt = reader.GetString(3);
            user.FullName = reader.GetString(4);
            user.Role = reader.GetString(5);
            user.IsActive = reader.GetInt32(6) == 1;
            user.CreatedAt = Database.FromDbDate(reader.GetString(7));
            user.Xp = reader.GetInt32(8);
            user.StreakDays = reader.GetInt32(9);
            user.LastActiveDate = ReadNullableDate(reader, 10);
            user.FailedAttempts = reader.GetInt32(11);
            user.LockedUntil = ReadNullableDate(reader, 12);
            return user;
        }
    }
}
