using System;
using System.Collections.Generic;
using LearnSharp.Models;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// All SQL for the Lessons table. Implements IRepository&lt;Lesson&gt;.
    /// The SELECT joins Categories so every lesson also knows its category name.
    /// </summary>
    public class LessonRepository : IRepository<Lesson>
    {
        private const string SelectColumns =
            "SELECT l.Id, l.CategoryId, c.Name, l.Title, l.Content, l.CodeExample, l.Difficulty, l.OrderNo " +
            "FROM Lessons l INNER JOIN Categories c ON c.Id = l.CategoryId";

        private const string OrderBy = " ORDER BY c.Id, l.OrderNo, l.Title";

        /// <summary>Returns all lessons, grouped by category and sorted by OrderNo.</summary>
        public List<Lesson> GetAll()
        {
            return Query(SelectColumns + OrderBy, null, null);
        }

        /// <summary>Returns the lessons of one category.</summary>
        public List<Lesson> GetByCategory(int categoryId)
        {
            return Query(SelectColumns + " WHERE l.CategoryId = @value" + OrderBy, "@value", categoryId);
        }

        /// <summary>Returns the lessons whose title or category contains the search text.</summary>
        public List<Lesson> Search(string text)
        {
            // The % signs are added to the VALUE, not to the SQL, so it is still a safe parameter.
            // ESCAPE '\' + EscapeLike: a % or _ that the USER typed is searched as a normal character,
            // so typing "%" does not suddenly list every lesson (a "wildcard injection").
            return Query(SelectColumns + " WHERE l.Title LIKE @value ESCAPE '\\' OR c.Name LIKE @value ESCAPE '\\'" + OrderBy,
                "@value", "%" + EscapeLike(text.Trim()) + "%");
        }

        /// <summary>Puts a \ before \, % and _ so LIKE treats them as normal characters.</summary>
        private static string EscapeLike(string text)
        {
            return text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        }

        /// <summary>Returns one lesson by Id, or null.</summary>
        public Lesson GetById(int id)
        {
            List<Lesson> lessons = Query(SelectColumns + " WHERE l.Id = @value", "@value", id);
            if (lessons.Count == 0)
            {
                return null;
            }
            return lessons[0];
        }

        /// <summary>Inserts a new lesson and returns its Id.</summary>
        public int Add(Lesson item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO Lessons (CategoryId, Title, Content, CodeExample, Difficulty, OrderNo) " +
                        "VALUES (@categoryId, @title, @content, @code, @difficulty, @orderNo); " +
                        "SELECT last_insert_rowid();";
                    AddLessonParameters(command, item);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not save the lesson."), ex);
            }
        }

        /// <summary>Updates an existing lesson.</summary>
        public bool Update(Lesson item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "UPDATE Lessons SET CategoryId = @categoryId, Title = @title, Content = @content, " +
                        "CodeExample = @code, Difficulty = @difficulty, OrderNo = @orderNo WHERE Id = @id";
                    AddLessonParameters(command, item);
                    command.Parameters.AddWithValue("@id", item.Id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not update the lesson."), ex);
            }
        }

        /// <summary>
        /// Deletes a lesson. Its questions and quiz attempts are deleted automatically
        /// by the database because of ON DELETE CASCADE.
        /// </summary>
        public bool Delete(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM Lessons WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not delete the lesson.", ex);
            }
        }

        /// <summary>Returns how many lessons exist.</summary>
        public int Count()
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM Lessons");
        }

        /// <summary>Adds the parameters shared by INSERT and UPDATE (avoids duplicated code).</summary>
        private static void AddLessonParameters(SqliteCommand command, Lesson item)
        {
            command.Parameters.AddWithValue("@categoryId", item.CategoryId);
            command.Parameters.AddWithValue("@title", item.Title.Trim());
            command.Parameters.AddWithValue("@content", item.Content ?? "");
            command.Parameters.AddWithValue("@code", item.CodeExample ?? "");
            command.Parameters.AddWithValue("@difficulty", item.Difficulty);
            command.Parameters.AddWithValue("@orderNo", item.OrderNo);
        }

        /// <summary>
        /// Runs a SELECT that returns lessons. parameterName/value are optional (null = no parameter).
        /// </summary>
        private static List<Lesson> Query(string sql, string parameterName, object value)
        {
            List<Lesson> lessons = new List<Lesson>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parameterName != null)
                    {
                        command.Parameters.AddWithValue(parameterName, value);
                    }
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lessons.Add(ReadLesson(reader));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the lessons.", ex);
            }
            return lessons;
        }

        /// <summary>Copies the current row of the reader into a new Lesson object.</summary>
        private static Lesson ReadLesson(SqliteDataReader reader)
        {
            Lesson lesson = new Lesson();
            lesson.Id = reader.GetInt32(0);
            lesson.CategoryId = reader.GetInt32(1);
            lesson.CategoryName = reader.GetString(2);
            lesson.Title = reader.GetString(3);
            lesson.Content = reader.GetString(4);
            lesson.CodeExample = reader.GetString(5);
            lesson.Difficulty = reader.GetString(6);
            lesson.OrderNo = reader.GetInt32(7);
            return lesson;
        }
    }
}
