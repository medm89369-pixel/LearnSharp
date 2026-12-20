using System;
using System.Collections.Generic;
using LearnSharp.Data;
using LearnSharp.Models;

namespace LearnSharp.Services
{
    /// <summary>
    /// The motivation rules: XP points, levels, the daily streak and badges.
    ///   - finishing the slides of a lesson: +5 XP per slide (only the FIRST time)
    ///   - passing a quiz (50 % or more): +50 XP
    ///   - a perfect quiz (100 %): +100 XP (instead of 50)
    ///   - every 200 XP is one level
    /// All rules live here, so the forms only call AwardSlides / AwardQuiz.
    /// </summary>
    public class GamificationService
    {
        public const int XpPerSlide = 5;
        public const int XpQuizPassed = 50;
        public const int XpQuizPerfect = 100;
        public const int XpPerLevel = 200;
        public const double PassPercentage = 50;

        private readonly UserRepository userRepository = new UserRepository();
        private readonly UserBadgeRepository badgeRepository = new UserBadgeRepository();
        private readonly QuizAttemptRepository attemptRepository = new QuizAttemptRepository();
        private readonly ActivityLogRepository logRepository = new ActivityLogRepository();
        private readonly LessonRepository lessonRepository = new LessonRepository();
        private readonly CategoryRepository categoryRepository = new CategoryRepository();

        // ---------------- Levels (static: pure math, no database) ----------------

        /// <summary>The level for an XP amount: 0-199 XP is level 1, 200-399 level 2...</summary>
        public static int GetLevel(int xp)
        {
            return 1 + Math.Max(0, xp) / XpPerLevel;
        }

        /// <summary>XP collected inside the current level (0..199), for the level progress bar.</summary>
        public static int GetXpInLevel(int xp)
        {
            return Math.Max(0, xp) % XpPerLevel;
        }

        /// <summary>XP a quiz gives: 100 for perfect, 50 for passed, 0 for failed.</summary>
        public static int GetQuizXp(int score, int total)
        {
            if (total <= 0)
            {
                return 0;
            }
            if (score == total)
            {
                return XpQuizPerfect;
            }
            if (score * 100.0 / total >= PassPercentage)
            {
                return XpQuizPassed;
            }
            return 0;
        }

        /// <summary>True when a quiz result counts as passed (lesson completed).</summary>
        public static bool IsPassed(double percentage)
        {
            return percentage >= PassPercentage;
        }

        // ---------------- Streak ----------------

        /// <summary>
        /// Called at login. Active yesterday = the streak grows by 1; active today already = no change;
        /// a longer pause = the streak starts again at 1. The user object is updated too.
        /// </summary>
        public void RegisterDailyActivity(User user)
        {
            DateTime today = DateTime.Today;
            if (user.LastActiveDate.HasValue && user.LastActiveDate.Value.Date == today)
            {
                return;
            }
            if (user.LastActiveDate.HasValue && user.LastActiveDate.Value.Date == today.AddDays(-1))
            {
                user.StreakDays = user.StreakDays + 1;
            }
            else
            {
                user.StreakDays = 1;
            }
            user.LastActiveDate = today;
            userRepository.UpdateProgress(user.Id, user.Xp, user.StreakDays, user.LastActiveDate);
        }

        // ---------------- Awards ----------------

        /// <summary>
        /// The student finished all slides of a lesson. XP is given only the first time;
        /// we use the activity log to remember that (no extra table needed).
        /// Returns the XP gained (0 if already done before).
        /// </summary>
        public int AwardSlidesCompleted(User user, Lesson lesson, int slideCount)
        {
            string details = "Lesson #" + lesson.Id + ": " + lesson.Title;
            if (logRepository.Exists(user.Id, ActivityLogger.SlidesCompleted, details))
            {
                return 0;
            }
            ActivityLogger.Log(user.Id, ActivityLogger.SlidesCompleted, details);
            int xp = slideCount * XpPerSlide;
            AddXp(user, xp);
            return xp;
        }

        /// <summary>Gives the XP for a finished quiz. Returns the XP gained.</summary>
        public int AwardQuiz(User user, QuizAttempt attempt)
        {
            int xp = GetQuizXp(attempt.Score, attempt.Total);
            if (xp > 0)
            {
                AddXp(user, xp);
            }
            return xp;
        }

        /// <summary>Adds XP to the user (in memory AND in the database).</summary>
        public void AddXp(User user, int xp)
        {
            user.Xp = user.Xp + xp;
            userRepository.UpdateProgress(user.Id, user.Xp, user.StreakDays, user.LastActiveDate);
        }

        /// <summary>
        /// Checks every badge rule and awards the badges the user deserves now.
        /// Returns only the NEW badges, so the form can show a toast for each one.
        /// </summary>
        public List<Badge> CheckBadges(User user)
        {
            List<Badge> newBadges = new List<Badge>();
            Dictionary<int, double> bestScores = attemptRepository.GetBestScoresForUser(user.Id);

            TryAward(user, Badge.FirstLesson, HasCompletedSlides(user.Id), newBadges);
            TryAward(user, Badge.FirstQuiz, bestScores.Count > 0, newBadges);
            TryAward(user, Badge.PerfectQuiz, HasPerfectScore(bestScores), newBadges);
            TryAward(user, Badge.Streak3, user.StreakDays >= 3, newBadges);
            TryAward(user, Badge.Streak5, user.StreakDays >= 5, newBadges);
            TryAward(user, Badge.OopMaster, IsOopMaster(bestScores), newBadges);
            TryAward(user, Badge.Explorer, IsExplorer(user.Id), newBadges);
            TryAward(user, Badge.Xp500, user.Xp >= 500, newBadges);
            return newBadges;
        }

        /// <summary>Awards one badge when the condition is true and it is new.</summary>
        private void TryAward(User user, string code, bool condition, List<Badge> newBadges)
        {
            if (!condition)
            {
                return;
            }
            if (badgeRepository.Award(user.Id, code, DateTime.Now))
            {
                Badge badge = Badge.Find(code);
                newBadges.Add(badge);
                ActivityLogger.Log(user.Id, ActivityLogger.BadgeEarned, badge.Name);
            }
        }

        private bool HasCompletedSlides(int userId)
        {
            return logRepository.CountForUser(userId, ActivityLogger.SlidesCompleted) > 0;
        }

        private static bool HasPerfectScore(Dictionary<int, double> bestScores)
        {
            foreach (double score in bestScores.Values)
            {
                if (score >= 100)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>75 % or more in EVERY lesson of the OOP category.</summary>
        private bool IsOopMaster(Dictionary<int, double> bestScores)
        {
            int oopLessons = 0;
            foreach (Lesson lesson in lessonRepository.GetAll())
            {
                if (lesson.CategoryName != "Object-Oriented Programming")
                {
                    continue;
                }
                oopLessons++;
                if (!bestScores.ContainsKey(lesson.Id) || bestScores[lesson.Id] < 75)
                {
                    return false;
                }
            }
            return oopLessons > 0;
        }

        /// <summary>A quiz taken in every category.</summary>
        private bool IsExplorer(int userId)
        {
            int categories = categoryRepository.GetAll().Count;
            return categories > 0 && attemptRepository.CountCategoriesForUser(userId) >= categories;
        }
    }
}
