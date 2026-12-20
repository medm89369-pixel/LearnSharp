using System;
using System.Collections.Generic;
using System.Data;
using LearnSharp.Models;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// All SQL for the QuizAttempts table, plus the statistics used by the dashboard and reports.
    /// Implements IRepository&lt;QuizAttempt&gt;.
    /// </summary>
    public class QuizAttemptRepository : IRepository<QuizAttempt>
    {
        private const string SelectColumns =
            "SELECT a.Id, a.UserId, a.LessonId, l.Title, c.Name, a.Score, a.Total, a.AttemptDate " +
            "FROM QuizAttempts a " +
            "INNER JOIN Lessons l ON l.Id = a.LessonId " +
            "INNER JOIN Categories c ON c.Id = l.CategoryId";

        /// <summary>Returns all attempts, newest first.</summary>
        public List<QuizAttempt> GetAll()
        {
            return Query(SelectColumns + " ORDER BY a.AttemptDate DESC", null);
        }

        /// <summary>Returns one attempt by Id, or null.</summary>
        public QuizAttempt GetById(int id)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@id", id);
            List<QuizAttempt> attempts = Query(SelectColumns + " WHERE a.Id = @id", parameters);
            if (attempts.Count == 0)
            {
                return null;
            }
            return attempts[0];
        }

        /// <summary>
        /// Returns the attempts of one user between two dates (both days included).
        /// categoryId = 0 means "all categories".
        /// </summary>
        public List<QuizAttempt> GetByUser(int userId, DateTime fromDate, DateTime toDate, int categoryId)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@userId", userId);
            parameters.Add("@from", Database.ToDbDate(fromDate.Date));
            // "less than the next day" includes the whole last day
            parameters.Add("@to", Database.ToDbDate(toDate.Date.AddDays(1)));

            string sql = SelectColumns +
                " WHERE a.UserId = @userId AND a.AttemptDate >= @from AND a.AttemptDate < @to";
            if (categoryId > 0)
            {
                sql += " AND l.CategoryId = @categoryId";
                parameters.Add("@categoryId", categoryId);
            }
            sql += " ORDER BY a.AttemptDate DESC";
            return Query(sql, parameters);
        }

        /// <summary>Returns the newest attempt of a user, or null if they have none.</summary>
        public QuizAttempt GetLastForUser(int userId)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@userId", userId);
            List<QuizAttempt> attempts = Query(
                SelectColumns + " WHERE a.UserId = @userId ORDER BY a.AttemptDate DESC LIMIT 1", parameters);
            if (attempts.Count == 0)
            {
                return null;
            }
            return attempts[0];
        }

        /// <summary>Saves a new attempt and returns its Id.</summary>
        public int Add(QuizAttempt item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO QuizAttempts (UserId, LessonId, Score, Total, AttemptDate) " +
                        "VALUES (@userId, @lessonId, @score, @total, @date); SELECT last_insert_rowid();";
                    command.Parameters.AddWithValue("@userId", item.UserId);
                    command.Parameters.AddWithValue("@lessonId", item.LessonId);
                    command.Parameters.AddWithValue("@score", item.Score);
                    command.Parameters.AddWithValue("@total", item.Total);
                    command.Parameters.AddWithValue("@date", Database.ToDbDate(item.AttemptDate));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not save the quiz result."), ex);
            }
        }

        /// <summary>Updates the score of an attempt.</summary>
        public bool Update(QuizAttempt item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "UPDATE QuizAttempts SET Score = @score, Total = @total WHERE Id = @id";
                    command.Parameters.AddWithValue("@score", item.Score);
                    command.Parameters.AddWithValue("@total", item.Total);
                    command.Parameters.AddWithValue("@id", item.Id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not update the quiz result.", ex);
            }
        }

        /// <summary>Deletes an attempt by Id.</summary>
        public bool Delete(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM QuizAttempts WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not delete the quiz result.", ex);
            }
        }

        // ---------------- Statistics ----------------

        /// <summary>Total number of attempts by all users.</summary>
        public int Count()
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM QuizAttempts");
        }

        /// <summary>How many DIFFERENT lessons this user has taken a quiz for.</summary>
        public int CountCompletedLessons(int userId)
        {
            return Database.ExecuteCount(
                "SELECT COUNT(DISTINCT LessonId) FROM QuizAttempts WHERE UserId = @userId", "@userId", userId);
        }

        /// <summary>Average percentage of one user (0 when they have no attempts).</summary>
        public double GetAverageForUser(int userId)
        {
            return ExecuteAverage(
                "SELECT AVG(Score * 100.0 / Total) FROM QuizAttempts WHERE UserId = @userId", userId);
        }

        /// <summary>Average percentage of all attempts by everybody.</summary>
        public double GetOverallAverage()
        {
            return ExecuteAverage("SELECT AVG(Score * 100.0 / Total) FROM QuizAttempts", 0);
        }

        /// <summary>
        /// Average percentage per category, used by the bar chart.
        /// LEFT JOIN keeps categories that have no attempts yet (they show 0).
        /// </summary>
        public List<KeyValuePair<string, double>> GetAverageByCategory()
        {
            List<KeyValuePair<string, double>> result = new List<KeyValuePair<string, double>>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT c.Name, IFNULL(AVG(a.Score * 100.0 / a.Total), 0) " +
                        "FROM Categories c " +
                        "LEFT JOIN Lessons l ON l.CategoryId = c.Id " +
                        "LEFT JOIN QuizAttempts a ON a.LessonId = l.Id " +
                        "GROUP BY c.Id, c.Name ORDER BY c.Id";
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double average = Math.Round(reader.GetDouble(1), 1);
                            result.Add(new KeyValuePair<string, double>(reader.GetString(0), average));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the category averages.", ex);
            }
            return result;
        }

        /// <summary>
        /// Best students by average percentage. Returned as a DataTable so it can be
        /// given straight to a DataGridView (DataSource) and to the Excel export.
        /// </summary>
        public DataTable GetTopStudents(int count)
        {
            DataTable table = new DataTable();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT u.FullName AS Student, u.Username AS Username, " +
                        "COUNT(a.Id) AS Attempts, " +
                        "ROUND(AVG(a.Score * 100.0 / a.Total), 1) AS 'Average %' " +
                        "FROM Users u INNER JOIN QuizAttempts a ON a.UserId = u.Id " +
                        "WHERE u.Role = 'Student' " +
                        "GROUP BY u.Id, u.FullName, u.Username " +
                        "ORDER BY 4 DESC, 3 DESC LIMIT @count";
                    command.Parameters.AddWithValue("@count", count);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        // DataTable.Load reads all rows and creates the columns for us
                        table.Load(reader);
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the top students.", ex);
            }
            return table;
        }

        // ---------------- Statistics with a date range (dashboards and reports) ----------------

        /// <summary>Adds the @from / @to parameters (both days included).</summary>
        private static Dictionary<string, object> DateParameters(DateTime fromDate, DateTime toDate)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@from", Database.ToDbDate(fromDate.Date));
            parameters.Add("@to", Database.ToDbDate(toDate.Date.AddDays(1)));
            return parameters;
        }

        /// <summary>
        /// Average percentage per category inside the date range.
        /// The date check is inside the LEFT JOIN, so categories without attempts still appear (with 0).
        /// </summary>
        public List<KeyValuePair<string, double>> GetAverageByCategory(DateTime fromDate, DateTime toDate)
        {
            return QueryPairs(
                "SELECT c.Name, IFNULL(AVG(a.Score * 100.0 / a.Total), 0) FROM Categories c " +
                "LEFT JOIN Lessons l ON l.CategoryId = c.Id " +
                "LEFT JOIN QuizAttempts a ON a.LessonId = l.Id AND a.AttemptDate >= @from AND a.AttemptDate < @to " +
                "GROUP BY c.Id, c.Name ORDER BY c.Id", DateParameters(fromDate, toDate));
        }

        /// <summary>Number of attempts on every day of the range (days without attempts get 0).</summary>
        public List<KeyValuePair<string, double>> GetAttemptsPerDay(DateTime fromDate, DateTime toDate)
        {
            // 1) Ask the database for the days that HAVE attempts. substr(...,1,10) is the "yyyy-MM-dd" part.
            List<KeyValuePair<string, double>> rows = QueryPairs(
                "SELECT substr(AttemptDate, 1, 10), COUNT(*) FROM QuizAttempts " +
                "WHERE AttemptDate >= @from AND AttemptDate < @to GROUP BY substr(AttemptDate, 1, 10)",
                DateParameters(fromDate, toDate));
            Dictionary<string, double> countByDay = new Dictionary<string, double>();
            foreach (KeyValuePair<string, double> row in rows)
            {
                countByDay[row.Key] = row.Value;
            }

            // 2) Walk through every day of the range, so the chart has no gaps.
            List<KeyValuePair<string, double>> result = new List<KeyValuePair<string, double>>();
            for (DateTime day = fromDate.Date; day <= toDate.Date; day = day.AddDays(1))
            {
                string key = day.ToString("yyyy-MM-dd");
                double count = countByDay.ContainsKey(key) ? countByDay[key] : 0;
                result.Add(new KeyValuePair<string, double>(day.ToString("dd MMM"), count));
            }
            return result;
        }

        /// <summary>Passed (50 % or more) and failed attempts in the range, for the donut chart.</summary>
        public List<KeyValuePair<string, double>> GetPassFail(DateTime fromDate, DateTime toDate)
        {
            Dictionary<string, object> parameters = DateParameters(fromDate, toDate);
            double passed = ExecuteNumber(
                "SELECT COUNT(*) FROM QuizAttempts WHERE AttemptDate >= @from AND AttemptDate < @to AND Score * 100.0 / Total >= 50",
                parameters);
            double failed = ExecuteNumber(
                "SELECT COUNT(*) FROM QuizAttempts WHERE AttemptDate >= @from AND AttemptDate < @to AND Score * 100.0 / Total < 50",
                parameters);
            List<KeyValuePair<string, double>> result = new List<KeyValuePair<string, double>>();
            result.Add(new KeyValuePair<string, double>("Passed", passed));
            result.Add(new KeyValuePair<string, double>("Failed", failed));
            return result;
        }

        /// <summary>Number of attempts in the range.</summary>
        public int CountInRange(DateTime fromDate, DateTime toDate)
        {
            return (int)ExecuteNumber("SELECT COUNT(*) FROM QuizAttempts WHERE AttemptDate >= @from AND AttemptDate < @to",
                DateParameters(fromDate, toDate));
        }

        /// <summary>Average percentage of all attempts in the range (0 when there are none).</summary>
        public double GetAverageInRange(DateTime fromDate, DateTime toDate)
        {
            return Math.Round(ExecuteNumber(
                "SELECT AVG(Score * 100.0 / Total) FROM QuizAttempts WHERE AttemptDate >= @from AND AttemptDate < @to",
                DateParameters(fromDate, toDate)), 1);
        }

        /// <summary>Best students in the range, with a Rank column. Returned as a DataTable for the grid and Excel.</summary>
        public DataTable GetTopStudents(int count, DateTime fromDate, DateTime toDate)
        {
            Dictionary<string, object> parameters = DateParameters(fromDate, toDate);
            parameters.Add("@count", count);
            DataTable table = QueryTable(
                "SELECT u.FullName AS Student, u.Username AS Username, COUNT(a.Id) AS Attempts, " +
                "ROUND(AVG(a.Score * 100.0 / a.Total), 1) AS 'Average %' " +
                "FROM Users u INNER JOIN QuizAttempts a ON a.UserId = u.Id " +
                "WHERE u.Role = 'Student' AND a.AttemptDate >= @from AND a.AttemptDate < @to " +
                "GROUP BY u.Id, u.FullName, u.Username ORDER BY 4 DESC, 3 DESC LIMIT @count", parameters);

            // Add the rank (1, 2, 3...) as the first column
            DataColumn rank = table.Columns.Add("Rank", typeof(int));
            rank.SetOrdinal(0);
            for (int i = 0; i < table.Rows.Count; i++)
            {
                table.Rows[i]["Rank"] = i + 1;
            }
            table.TableName = "Top Students";
            return table;
        }

        /// <summary>The lessons with the LOWEST average score in the range (the hardest ones).</summary>
        public DataTable GetHardestLessons(int count, DateTime fromDate, DateTime toDate)
        {
            Dictionary<string, object> parameters = DateParameters(fromDate, toDate);
            parameters.Add("@count", count);
            DataTable table = QueryTable(
                "SELECT l.Title AS Lesson, c.Name AS Category, COUNT(a.Id) AS Attempts, " +
                "ROUND(AVG(a.Score * 100.0 / a.Total), 1) AS 'Average %' " +
                "FROM QuizAttempts a INNER JOIN Lessons l ON l.Id = a.LessonId INNER JOIN Categories c ON c.Id = l.CategoryId " +
                "WHERE a.AttemptDate >= @from AND a.AttemptDate < @to " +
                "GROUP BY l.Id, l.Title, c.Name ORDER BY 4 ASC LIMIT @count", parameters);
            table.TableName = "Hardest Lessons";
            return table;
        }

        // ---------------- Statistics for ONE student ----------------

        /// <summary>Number of quizzes this user took.</summary>
        public int CountForUser(int userId)
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @userId", "@userId", userId);
        }

        /// <summary>The best percentage of the user for every lesson they tried: lessonId -> best %.</summary>
        public Dictionary<int, double> GetBestScoresForUser(int userId)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@userId", userId);
            List<KeyValuePair<string, double>> rows = QueryPairs(
                "SELECT CAST(LessonId AS TEXT), MAX(Score * 100.0 / Total) FROM QuizAttempts WHERE UserId = @userId GROUP BY LessonId",
                parameters);
            Dictionary<int, double> best = new Dictionary<int, double>();
            foreach (KeyValuePair<string, double> row in rows)
            {
                best[int.Parse(row.Key)] = row.Value;
            }
            return best;
        }

        /// <summary>The user's average per category (only categories they tried).</summary>
        public List<KeyValuePair<string, double>> GetAverageByCategoryForUser(int userId)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@userId", userId);
            return QueryPairs(
                "SELECT c.Name, AVG(a.Score * 100.0 / a.Total) FROM QuizAttempts a " +
                "INNER JOIN Lessons l ON l.Id = a.LessonId INNER JOIN Categories c ON c.Id = l.CategoryId " +
                "WHERE a.UserId = @userId GROUP BY c.Id, c.Name ORDER BY c.Id", parameters);
        }

        /// <summary>How many different categories the user took a quiz in.</summary>
        public int CountCategoriesForUser(int userId)
        {
            return Database.ExecuteCount(
                "SELECT COUNT(DISTINCT l.CategoryId) FROM QuizAttempts a INNER JOIN Lessons l ON l.Id = a.LessonId WHERE a.UserId = @userId",
                "@userId", userId);
        }

        // ---------------- Small query helpers ----------------

        /// <summary>Runs a query whose rows are (text, number) and returns them as a list of pairs.</summary>
        private static List<KeyValuePair<string, double>> QueryPairs(string sql, Dictionary<string, object> parameters)
        {
            List<KeyValuePair<string, double>> result = new List<KeyValuePair<string, double>>();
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
                            double value = reader.IsDBNull(1) ? 0 : Math.Round(reader.GetDouble(1), 1);
                            result.Add(new KeyValuePair<string, double>(reader.GetString(0), value));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the statistics.", ex);
            }
            return result;
        }

        /// <summary>Runs a query and loads all rows into a DataTable.</summary>
        private static DataTable QueryTable(string sql, Dictionary<string, object> parameters)
        {
            DataTable table = new DataTable();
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
                        table.Load(reader);
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the report.", ex);
            }
            return table;
        }

        /// <summary>Runs a query that returns one number; NULL becomes 0.</summary>
        private static double ExecuteNumber(string sql, Dictionary<string, object> parameters)
        {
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
                    object value = command.ExecuteScalar();
                    if (value == null || value == DBNull.Value)
                    {
                        return 0;
                    }
                    return Convert.ToDouble(value);
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not calculate the statistics.", ex);
            }
        }

        /// <summary>Runs an AVG query with an optional @userId parameter; NULL becomes 0.</summary>
        private static double ExecuteAverage(string sql, int userId)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@userId", userId);
                    object value = command.ExecuteScalar();
                    // AVG returns NULL when there are no rows
                    if (value == null || value == DBNull.Value)
                    {
                        return 0;
                    }
                    return Math.Round(Convert.ToDouble(value), 1);
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not calculate the average score.", ex);
            }
        }

        /// <summary>Runs a SELECT that returns attempts with any number of parameters.</summary>
        private static List<QuizAttempt> Query(string sql, Dictionary<string, object> parameters)
        {
            List<QuizAttempt> attempts = new List<QuizAttempt>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parameters != null)
                    {
                        foreach (KeyValuePair<string, object> parameter in parameters)
                        {
                            command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                        }
                    }
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            attempts.Add(ReadAttempt(reader));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the quiz results.", ex);
            }
            return attempts;
        }

        /// <summary>Copies the current row of the reader into a new QuizAttempt object.</summary>
        private static QuizAttempt ReadAttempt(SqliteDataReader reader)
        {
            QuizAttempt attempt = new QuizAttempt();
            attempt.Id = reader.GetInt32(0);
            attempt.UserId = reader.GetInt32(1);
            attempt.LessonId = reader.GetInt32(2);
            attempt.LessonTitle = reader.GetString(3);
            attempt.CategoryName = reader.GetString(4);
            attempt.Score = reader.GetInt32(5);
            attempt.Total = reader.GetInt32(6);
            attempt.AttemptDate = Database.FromDbDate(reader.GetString(7));
            return attempt;
        }
    }
}
