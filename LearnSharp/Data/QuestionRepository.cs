using System;
using System.Collections.Generic;
using LearnSharp.Models;
using Microsoft.Data.Sqlite;

namespace LearnSharp.Data
{
    /// <summary>
    /// All SQL for the Questions table. Implements IRepository&lt;Question&gt;.
    /// </summary>
    public class QuestionRepository : IRepository<Question>
    {
        private const string SelectColumns =
            "SELECT Id, LessonId, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption FROM Questions";

        /// <summary>Returns all questions.</summary>
        public List<Question> GetAll()
        {
            return Query(SelectColumns + " ORDER BY LessonId, Id", 0, false);
        }

        /// <summary>Returns the questions of one lesson, in the order they were added.</summary>
        public List<Question> GetByLesson(int lessonId)
        {
            return Query(SelectColumns + " WHERE LessonId = @value ORDER BY Id", lessonId, true);
        }

        /// <summary>Returns one question by Id, or null.</summary>
        public Question GetById(int id)
        {
            List<Question> questions = Query(SelectColumns + " WHERE Id = @value", id, true);
            if (questions.Count == 0)
            {
                return null;
            }
            return questions[0];
        }

        /// <summary>Inserts a new question and returns its Id.</summary>
        public int Add(Question item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT INTO Questions (LessonId, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) " +
                        "VALUES (@lessonId, @text, @a, @b, @c, @d, @correct); SELECT last_insert_rowid();";
                    AddQuestionParameters(command, item);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not save the question."), ex);
            }
        }

        /// <summary>Updates an existing question.</summary>
        public bool Update(Question item)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "UPDATE Questions SET LessonId = @lessonId, QuestionText = @text, OptionA = @a, " +
                        "OptionB = @b, OptionC = @c, OptionD = @d, CorrectOption = @correct WHERE Id = @id";
                    AddQuestionParameters(command, item);
                    command.Parameters.AddWithValue("@id", item.Id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException(Database.GetFriendlyMessage(ex, "Could not update the question."), ex);
            }
        }

        /// <summary>Deletes a question by Id.</summary>
        public bool Delete(int id)
        {
            try
            {
                using (SqliteConnection connection = Database.GetConnection())
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM Questions WHERE Id = @id";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not delete the question.", ex);
            }
        }

        /// <summary>Adds the parameters shared by INSERT and UPDATE.</summary>
        private static void AddQuestionParameters(SqliteCommand command, Question item)
        {
            command.Parameters.AddWithValue("@lessonId", item.LessonId);
            command.Parameters.AddWithValue("@text", item.QuestionText.Trim());
            command.Parameters.AddWithValue("@a", item.OptionA.Trim());
            command.Parameters.AddWithValue("@b", item.OptionB.Trim());
            command.Parameters.AddWithValue("@c", item.OptionC.Trim());
            command.Parameters.AddWithValue("@d", item.OptionD.Trim());
            command.Parameters.AddWithValue("@correct", item.CorrectOption);
        }

        /// <summary>Runs a SELECT that returns questions, optionally with one @value parameter.</summary>
        private static List<Question> Query(string sql, int value, bool useParameter)
        {
            List<Question> questions = new List<Question>();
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
                            questions.Add(ReadQuestion(reader));
                        }
                    }
                }
            }
            catch (SqliteException ex)
            {
                throw new DatabaseException("Could not load the questions.", ex);
            }
            return questions;
        }

        /// <summary>Copies the current row of the reader into a new Question object.</summary>
        private static Question ReadQuestion(SqliteDataReader reader)
        {
            Question question = new Question();
            question.Id = reader.GetInt32(0);
            question.LessonId = reader.GetInt32(1);
            question.QuestionText = reader.GetString(2);
            question.OptionA = reader.GetString(3);
            question.OptionB = reader.GetString(4);
            question.OptionC = reader.GetString(5);
            question.OptionD = reader.GetString(6);
            question.CorrectOption = reader.GetString(7);
            return question;
        }
    }
}
