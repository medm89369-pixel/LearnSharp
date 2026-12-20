using System;
using System.Collections.Generic;

namespace LearnSharp.Models
{
    /// <summary>
    /// An achievement a student can earn (gamification).
    /// The list of badges is fixed in code (All); the database table UserBadges
    /// only stores WHICH user earned WHICH badge code and when.
    /// </summary>
    public class Badge
    {
        /// <summary>Unique code stored in the database, for example "PERFECT_QUIZ".</summary>
        public string Code { get; private set; }

        /// <summary>Name shown to the student.</summary>
        public string Name { get; private set; }

        /// <summary>How to earn it.</summary>
        public string Description { get; private set; }

        /// <summary>An emoji used as the badge picture.</summary>
        public string Emoji { get; private set; }

        /// <summary>When the current user earned it (null = still locked). Filled by the page.</summary>
        public DateTime? EarnedAt { get; set; }

        /// <summary>True when the badge was earned.</summary>
        public bool IsUnlocked
        {
            get { return EarnedAt.HasValue; }
        }

        /// <summary>Creates a badge definition.</summary>
        public Badge(string code, string name, string description, string emoji)
        {
            Code = code;
            Name = name;
            Description = description;
            Emoji = emoji;
        }

        // The codes, as constants, so a typo is a compile error instead of a silent bug.
        public const string FirstLesson = "FIRST_LESSON";
        public const string FirstQuiz = "FIRST_QUIZ";
        public const string PerfectQuiz = "PERFECT_QUIZ";
        public const string Streak3 = "STREAK_3";
        public const string Streak5 = "STREAK_5";
        public const string OopMaster = "OOP_MASTER";
        public const string Explorer = "EXPLORER";
        public const string Xp500 = "XP_500";

        /// <summary>All badges that exist, in the order they are shown.</summary>
        public static List<Badge> All()
        {
            List<Badge> badges = new List<Badge>();
            badges.Add(new Badge(FirstLesson, "First Steps", "Finish the slides of your first lesson.", "🎒"));
            badges.Add(new Badge(FirstQuiz, "Quiz Taker", "Complete your first quiz.", "📝"));
            badges.Add(new Badge(PerfectQuiz, "Perfect Score", "Answer every question of a quiz correctly.", "🎯"));
            badges.Add(new Badge(Streak3, "On Fire", "Learn 3 days in a row.", "🔥"));
            badges.Add(new Badge(Streak5, "5-day Streak", "Learn 5 days in a row.", "⚡"));
            badges.Add(new Badge(OopMaster, "OOP Master", "Score 75% or more in both OOP lessons.", "🧩"));
            badges.Add(new Badge(Explorer, "Explorer", "Take a quiz in every category.", "🧭"));
            badges.Add(new Badge(Xp500, "Rising Star", "Collect 500 XP.", "⭐"));
            return badges;
        }

        /// <summary>Finds a badge definition by its code, or null.</summary>
        public static Badge Find(string code)
        {
            foreach (Badge badge in All())
            {
                if (badge.Code == code)
                {
                    return badge;
                }
            }
            return null;
        }
    }
}
