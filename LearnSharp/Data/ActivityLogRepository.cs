using System;
using System.Collections.Generic;
using LearnSharp.Models;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// All SQL for the ActivityLog table (the audit / security log).
    /// It implements IRepository&lt;ActivityLogEntry&gt; like the others, but in practice
    /// log rows are only ADDED and read: changing history would defeat the purpose of a log,
    /// so Update always returns false.
    /// </summary>
    public class ActivityLogRepository : IRepository<ActivityLogEntry>
    {
        private const string SelectColumns =
            "SELECT a.Id, IFNULL(a.UserId, 0), IFNULL(u.Username, '(unknown)'), a.Action, a.Details, a.CreatedAt " +
            "FROM ActivityLog a LEFT JOIN Users u ON u.Id = a.UserId";

        /// <summary>Returns all log rows, newest first.</summary>
        public List<ActivityLogEntry> GetAll()
        {
            return Query(SelectColumns + " ORDER BY a.CreatedAt DESC, a.Id DESC", new Dictionary<string, object>());
        }

        /// <summary>Returns one row by Id, or null.</summary>
        public ActivityLogEntry GetById(int id)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@id", id);
            List<ActivityLogEntry> entries = Query(SelectColumns + " WHERE a.Id = @id", parameters);
            return entries.Count > 0 ? entries[0] : null;
        }

        /// <summary>The newest rows, for the dashboard.</summary>
        public List<ActivityLogEntry> GetRecent(int count)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@count", count);
            return Query(SelectColumns + " ORDER BY a.CreatedAt DESC, a.Id DESC LIMIT @count", parameters);
        }

        /// <summary>
        /// Filtered search for the Activity Log page. userId = 0 means all users,
        /// action = "" means all actions. Both dates are included.
        /// The SQL is built from FIXED pieces; the values are always parameters.
        /// </summary>
        public List<ActivityLogEntry> Search(int userId, string action, DateTime fromDate, DateTime toDate)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@from", Database.ToDbDate(fromDate.Date));
            parameters.Add("@to", Database.ToDbDate(toDate.Date.AddDays(1)));
            string sql = SelectColumns + " WHERE a.CreatedAt >= @from AND a.CreatedAt < @to";
            if (userId > 0)
            {
                sql += " AND a.UserId = @userId";
                parameters.Add("@userId", userId);
            }
            if (!string.IsNullOrEmpty(action))
            {
                sql += " AND a.Action = @action";
                parameters.Add("@action", action);
            }
            sql += " ORDER BY a.CreatedAt DESC, a.Id DESC";
            return Query(sql, parameters);
        }

        /// <summary>All different action names that exist in the log (for the filter ComboBox).</summary>
        public List<string> GetActionNames()
        {
            List<string> names = new List<string>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT DISTINCT Action FROM ActivityLog ORDER BY Action";
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            names.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the log actions.", ex);
            }
            return names;
        }

        /// <summary>How many rows with this action a user has (for example how many lessons they finished).</summary>
        public int CountForUser(int userId, string action)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT COUNT(*) FROM ActivityLog WHERE UserId = @userId AND Action = @action";
                    command.Parameters.AddWithValue("@userId", userId);
                    command.Parameters.AddWithValue("@action", action);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not read the activity log.", ex);
            }
        }

        /// <summary>True when this user already has a row with exactly this action and details.</summary>
        public bool Exists(int userId, string action, string details)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT COUNT(*) FROM ActivityLog WHERE UserId = @userId AND Action = @action AND Details = @details";
                    command.Parameters.AddWithValue("@userId", userId);
                    command.Parameters.AddWithValue("@action", action);
                    command.Parameters.AddWithValue("@details", details);
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not read the activity log.", ex);
            }
        }

        /// <summary>Adds a log row. UserId 0 is stored as NULL (unknown user).</summary>
        public int Add(ActivityLogEntry item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO ActivityLog (UserId, Action, Details, CreatedAt) VALUES (@userId, @action, @details, @createdAt); " +
                        "SELECT last_insert_rowid();";
                    if (item.UserId > 0)
                    {
                        command.Parameters.AddWithValue("@userId", item.UserId);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@userId", DBNull.Value);
                    }
                    command.Parameters.AddWithValue("@action", item.Action);
                    command.Parameters.AddWithValue("@details", item.Details ?? "");
                    command.Parameters.AddWithValue("@createdAt", Database.ToDbDate(item.CreatedAt));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not write to the activity log.", ex);
            }
        }

        /// <summary>Log rows are history and are never changed.</summary>
        public bool Update(ActivityLogEntry item)
        {
            return false;
        }

        /// <summary>Deletes one log row (not used by the screens, part of the interface).</summary>
        public bool Delete(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM ActivityLog WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not delete the log row.", ex);
            }
        }

        /// <summary>Runs a SELECT with any number of parameters.</summary>
        private static List<ActivityLogEntry> Query(string sql, Dictionary<string, object> parameters)
        {
            List<ActivityLogEntry> entries = new List<ActivityLogEntry>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    foreach (KeyValuePair<string, object> parameter in parameters)
                    {
                        command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                    }
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ActivityLogEntry entry = new ActivityLogEntry();
                            entry.Id = reader.GetInt32(0);
                            entry.UserId = reader.GetInt32(1);
                            entry.Username = reader.GetString(2);
                            entry.Action = reader.GetString(3);
                            entry.Details = reader.GetString(4);
                            entry.CreatedAt = Database.FromDbDate(reader.GetString(5));
                            entries.Add(entry);
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the activity log.", ex);
            }
            return entries;
        }
    }
}
