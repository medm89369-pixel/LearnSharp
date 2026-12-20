using System;

namespace LearnSharp.Models
{
    /// <summary>
    /// The result of one quiz: who took it, for which lesson, the score and the date.
    /// </summary>
    public class QuizAttempt : BaseEntity
    {
        /// <summary>Foreign key to the Users table.</summary>
        public int UserId { get; set; }

        /// <summary>Foreign key to the Lessons table.</summary>
        public int LessonId { get; set; }

        /// <summary>Lesson title (filled by a JOIN, only for display).</summary>
        public string LessonTitle { get; set; }

        /// <summary>Category name (filled by a JOIN, only for display).</summary>
        public string CategoryName { get; set; }

        /// <summary>Number of correct answers.</summary>
        public int Score { get; set; }

        /// <summary>Number of questions in the quiz.</summary>
        public int Total { get; set; }

        /// <summary>When the quiz was finished.</summary>
        public DateTime AttemptDate { get; set; }

        /// <summary>Score as a percentage (0-100). Read-only: it is calculated, not stored.</summary>
        public double Percentage
        {
            get
            {
                if (Total == 0)
                {
                    return 0;
                }
                return Math.Round(Score * 100.0 / Total, 1);
            }
        }

        /// <summary>Creates an attempt dated now.</summary>
        public QuizAttempt()
        {
            LessonTitle = "";
            CategoryName = "";
            AttemptDate = DateTime.Now;
        }

        /// <summary>Checks the attempt data (POLYMORPHISM: overrides BaseEntity).</summary>
        public override string Validate()
        {
            if (UserId <= 0 || LessonId <= 0)
            {
                return "The attempt must have a user and a lesson.";
            }
            if (Total <= 0)
            {
                return "A quiz must have at least one question.";
            }
            if (Score < 0 || Score > Total)
            {
                return "Score must be between 0 and the number of questions.";
            }
            return "";
        }

        /// <summary>Short text such as "Loops: 3/4".</summary>
        public override string ToString()
        {
            return LessonTitle + ": " + Score + "/" + Total;
        }
    }
}
