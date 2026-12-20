using System;
using System.Collections.Generic;
using LearnSharp.Models;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// All SQL for the LessonSlides table. Implements IRepository&lt;LessonSlide&gt;.
    /// Slides are deleted automatically with their lesson (ON DELETE CASCADE).
    /// </summary>
    public class LessonSlideRepository : IRepository<LessonSlide>
    {
        private const string SelectColumns =
            "SELECT Id, LessonId, OrderNo, SlideType, Title, Body, CodeExample, CheckQuestion, CheckAnswer FROM LessonSlides";

        /// <summary>Returns every slide, grouped by lesson and in order.</summary>
        public List<LessonSlide> GetAll()
        {
            return Query(SelectColumns + " ORDER BY LessonId, OrderNo, Id", 0, false);
        }

        /// <summary>Returns the slides of one lesson in their order.</summary>
        public List<LessonSlide> GetByLesson(int lessonId)
        {
            return Query(SelectColumns + " WHERE LessonId = @value ORDER BY OrderNo, Id", lessonId, true);
        }

        /// <summary>Returns one slide by Id, or null.</summary>
        public LessonSlide GetById(int id)
        {
            List<LessonSlide> slides = Query(SelectColumns + " WHERE Id = @value", id, true);
            if (slides.Count == 0)
            {
                return null;
            }
            return slides[0];
        }

        /// <summary>Inserts a new slide and returns its Id.</summary>
        public int Add(LessonSlide item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO LessonSlides (LessonId, OrderNo, SlideType, Title, Body, CodeExample, CheckQuestion, CheckAnswer) " +
                        "VALUES (@lessonId, @orderNo, @type, @title, @body, @code, @question, @answer); SELECT last_insert_rowid();";
                    AddSlideParameters(command, item);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not save the slide."), ex);
            }
        }

        /// <summary>Updates an existing slide.</summary>
        public bool Update(LessonSlide item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "UPDATE LessonSlides SET LessonId = @lessonId, OrderNo = @orderNo, SlideType = @type, Title = @title, " +
                        "Body = @body, CodeExample = @code, CheckQuestion = @question, CheckAnswer = @answer WHERE Id = @id";
                    AddSlideParameters(command, item);
                    command.Parameters.AddWithValue("@id", item.Id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not update the slide."), ex);
            }
        }

        /// <summary>Deletes a slide by Id.</summary>
        public bool Delete(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM LessonSlides WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not delete the slide.", ex);
            }
        }

        /// <summary>
        /// Swaps the order numbers of two slides (used by "Move up" / "Move down").
        /// Both updates run in ONE TRANSACTION: either both are saved or none,
        /// so the order can never end up half-changed.
        /// </summary>
        public void SwapOrder(LessonSlide first, LessonSlide second)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    UpdateOrder(connection, transaction, first.Id, second.OrderNo);
                    UpdateOrder(connection, transaction, second.Id, first.OrderNo);
                    transaction.Commit();
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not change the slide order.", ex);
            }
        }

        /// <summary>Returns the next free order number of a lesson (last + 1).</summary>
        public int GetNextOrderNo(int lessonId)
        {
            return Database.ExecuteCount("SELECT IFNULL(MAX(OrderNo), 0) + 1 FROM LessonSlides WHERE LessonId = @id", "@id", lessonId);
        }

        /// <summary>How many slides exist in total.</summary>
        public int Count()
        {
            return Database.ExecuteCount("SELECT COUNT(*) FROM LessonSlides");
        }

        /// <summary>Changes the order number of one slide inside a transaction.</summary>
        private static void UpdateOrder(SqliteConnection connection, SqliteTransaction transaction, int slideId, int orderNo)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "UPDATE LessonSlides SET OrderNo = @orderNo WHERE Id = @id";
                command.Parameters.AddWithValue("@orderNo", orderNo);
                command.Parameters.AddWithValue("@id", slideId);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Parameters shared by INSERT and UPDATE.</summary>
        private static void AddSlideParameters(SqliteCommand command, LessonSlide item)
        {
            command.Parameters.AddWithValue("@lessonId", item.LessonId);
            command.Parameters.AddWithValue("@orderNo", item.OrderNo);
            command.Parameters.AddWithValue("@type", item.SlideType);
            command.Parameters.AddWithValue("@title", (item.Title ?? "").Trim());
            command.Parameters.AddWithValue("@body", item.Body ?? "");
            command.Parameters.AddWithValue("@code", item.CodeExample ?? "");
            command.Parameters.AddWithValue("@question", item.CheckQuestion ?? "");
            command.Parameters.AddWithValue("@answer", (item.CheckAnswer ?? "").Trim());
        }

        /// <summary>Runs a SELECT that returns slides, optionally with one @value parameter.</summary>
        private static List<LessonSlide> Query(string sql, int value, bool useParameter)
        {
            List<LessonSlide> slides = new List<LessonSlide>();
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (useParameter)
                    {
                        command.Parameters.AddWithValue("@value", value);
                    }
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LessonSlide slide = new LessonSlide();
                            slide.Id = reader.GetInt32(0);
                            slide.LessonId = reader.GetInt32(1);
                            slide.OrderNo = reader.GetInt32(2);
                            slide.SlideType = reader.GetString(3);
                            slide.Title = reader.GetString(4);
                            slide.Body = reader.GetString(5);
                            slide.CodeExample = reader.GetString(6);
                            slide.CheckQuestion = reader.GetString(7);
                            slide.CheckAnswer = reader.GetString(8);
                            slides.Add(slide);
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the slides.", ex);
            }
            return slides;
        }
    }
}
