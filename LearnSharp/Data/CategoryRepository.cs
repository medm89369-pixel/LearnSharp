using System;
using System.Collections.Generic;
using LearnSharp.Models;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// All SQL for the Categories table. Implements IRepository&lt;Category&gt;.
    /// </summary>
    public class CategoryRepository : IRepository<Category>
    {
        /// <summary>Returns all categories ordered by Id (the order they were created).</summary>
        public List<Category> GetAll()
        {
            List<Category> categories = new List<Category>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT Id, Name, Description FROM Categories ORDER BY Id";
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(ReadCategory(reader));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the categories.", ex);
            }
            return categories;
        }

        /// <summary>Returns one category by Id, or null.</summary>
        public Category GetById(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT Id, Name, Description FROM Categories WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return ReadCategory(reader);
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the category.", ex);
            }
            return null;
        }

        /// <summary>Inserts a new category and returns its Id.</summary>
        public int Add(Category item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO Categories (Name, Description) VALUES (@name, @description); " +
                        "SELECT last_insert_rowid();";
                    command.Parameters.AddWithValue("@name", item.Name.Trim());
                    command.Parameters.AddWithValue("@description", item.Description ?? "");
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not save the category."), ex);
            }
        }

        /// <summary>Updates the name and description of a category.</summary>
        public bool Update(Category item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "UPDATE Categories SET Name = @name, Description = @description WHERE Id = @id";
                    command.Parameters.AddWithValue("@name", item.Name.Trim());
                    command.Parameters.AddWithValue("@description", item.Description ?? "");
                    command.Parameters.AddWithValue("@id", item.Id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not update the category."), ex);
            }
        }

        /// <summary>
        /// Deletes a category. If lessons still use it, the FOREIGN KEY stops the delete
        /// and SQLite throws an error, which we turn into a friendly message.
        /// </summary>
        public bool Delete(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM Categories WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                if (Database.IsForeignKeyError(ex))
                {
                    throw new DatabaseException(
                        "This category still has lessons. Move or delete its lessons first.", ex);
                }
                throw new DatabaseException("Could not delete the category.", ex);
            }
        }

        /// <summary>
        /// How many lessons each category has: key = category Id, value = number of lessons.
        /// Categories without lessons are included with 0 (LEFT JOIN).
        /// </summary>
        public Dictionary<int, int> GetLessonCounts()
        {
            Dictionary<int, int> counts = new Dictionary<int, int>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT c.Id, COUNT(l.Id) FROM Categories c " +
                        "LEFT JOIN Lessons l ON l.CategoryId = c.Id GROUP BY c.Id";
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            counts[reader.GetInt32(0)] = reader.GetInt32(1);
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not count the lessons per category.", ex);
            }
            return counts;
        }

        /// <summary>Copies the current row of the reader into a new Category object.</summary>
        private static Category ReadCategory(SqliteDataReader reader)
        {
            Category category = new Category();
            category.Id = reader.GetInt32(0);
            category.Name = reader.GetString(1);
            category.Description = reader.GetString(2);
            return category;
        }
    }
}
