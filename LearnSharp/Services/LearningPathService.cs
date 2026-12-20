using System.Collections.Generic;
using LearnSharp.Data;
using LearnSharp.Models;

namespace LearnSharp.Services
{
    /// <summary>The three states of a lesson on the course map.</summary>
    public enum LessonState
    {
        /// <summary>🔒 The previous lesson of the category is not passed yet.</summary>
        Locked,
        /// <summary>The student can start it now.</summary>
        Available,
        /// <summary>✓ The quiz was passed (50 % or more).</summary>
        Completed
    }

    /// <summary>One lesson together with the student's progress in it.</summary>
    public class LessonProgress
    {
        /// <summary>The lesson.</summary>
        public Lesson Lesson { get; set; }

        /// <summary>Locked, available or completed.</summary>
        public LessonState State { get; set; }

        /// <summary>Best quiz score in percent, or -1 when the quiz was never taken.</summary>
        public double BestScore { get; set; }

        /// <summary>True for the ONE lesson we suggest next ("Continue learning").</summary>
        public bool IsNext { get; set; }
    }

    /// <summary>
    /// Works out the learning path of a student:
    ///   - a lesson is COMPLETED when its best quiz score is at least 50 %,
    ///   - the FIRST lesson of every category is always open,
    ///   - every next lesson of a category opens when the one before it is completed.
    /// The "next" lesson is the first available, not completed lesson in course order.
    /// </summary>
    public class LearningPathService
    {
        private readonly LessonRepository lessonRepository = new LessonRepository();
        private readonly QuizAttemptRepository attemptRepository = new QuizAttemptRepository();

        /// <summary>All lessons (in course order) with their state for this user.</summary>
        public List<LessonProgress> GetPath(int userId)
        {
            List<Lesson> lessons = lessonRepository.GetAll();   // ordered by category, then OrderNo
            Dictionary<int, double> bestScores = attemptRepository.GetBestScoresForUser(userId);
            List<LessonProgress> path = new List<LessonProgress>();

            int previousCategoryId = -1;
            bool previousCompleted = true;
            bool nextFound = false;

            foreach (Lesson lesson in lessons)
            {
                LessonProgress item = new LessonProgress();
                item.Lesson = lesson;
                item.BestScore = bestScores.ContainsKey(lesson.Id) ? bestScores[lesson.Id] : -1;

                bool firstInCategory = lesson.CategoryId != previousCategoryId;
                if (GamificationService.IsPassed(item.BestScore))
                {
                    item.State = LessonState.Completed;
                }
                else if (firstInCategory || previousCompleted)
                {
                    item.State = LessonState.Available;
                }
                else
                {
                    item.State = LessonState.Locked;
                }

                if (item.State == LessonState.Available && !nextFound)
                {
                    item.IsNext = true;
                    nextFound = true;
                }

                previousCategoryId = lesson.CategoryId;
                previousCompleted = item.State == LessonState.Completed;
                path.Add(item);
            }
            return path;
        }

        /// <summary>The suggested next lesson, or null when everything is completed.</summary>
        public LessonProgress GetNextLesson(int userId)
        {
            foreach (LessonProgress item in GetPath(userId))
            {
                if (item.IsNext)
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>How many lessons are completed.</summary>
        public static int CountCompleted(List<LessonProgress> path)
        {
            int count = 0;
            foreach (LessonProgress item in path)
            {
                if (item.State == LessonState.Completed)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
