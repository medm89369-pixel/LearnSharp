using System;
using LearnSharp.Services;

namespace LearnSharp.Models
{
    /// <summary>
    /// A multiple-choice question with four options (A, B, C, D) and one correct answer.
    /// </summary>
    public class Question : BaseEntity
    {
        // ENCAPSULATION: private field, the property only accepts "A", "B", "C" or "D".
        private string correctOption = "A";

        /// <summary>Foreign key to the Lessons table.</summary>
        public int LessonId { get; set; }

        /// <summary>The question itself.</summary>
        public string QuestionText { get; set; }

        /// <summary>Answer option A.</summary>
        public string OptionA { get; set; }

        /// <summary>Answer option B.</summary>
        public string OptionB { get; set; }

        /// <summary>Answer option C.</summary>
        public string OptionC { get; set; }

        /// <summary>Answer option D.</summary>
        public string OptionD { get; set; }

        /// <summary>The letter of the correct answer. Only A-D are accepted.</summary>
        public string CorrectOption
        {
            get { return correctOption; }
            set
            {
                string letter = (value ?? "").Trim().ToUpper();
                if (letter != "A" && letter != "B" && letter != "C" && letter != "D")
                {
                    throw new ArgumentException("Correct option must be A, B, C or D.");
                }
                correctOption = letter;
            }
        }

        /// <summary>Creates an empty question.</summary>
        public Question()
        {
            QuestionText = "";
            OptionA = "";
            OptionB = "";
            OptionC = "";
            OptionD = "";
        }

        /// <summary>Returns the text of an option by its letter (A, B, C or D).</summary>
        public string GetOptionText(string letter)
        {
            switch (letter)
            {
                case "A": return OptionA;
                case "B": return OptionB;
                case "C": return OptionC;
                case "D": return OptionD;
                default: return "";
            }
        }

        /// <summary>Checks the question data (POLYMORPHISM: overrides BaseEntity).</summary>
        public override string Validate()
        {
            if (LessonId <= 0)
            {
                return "Please choose a lesson.";
            }
            if (Validator.IsEmpty(QuestionText))
            {
                return "Question text is required.";
            }
            if (Validator.IsEmpty(OptionA) || Validator.IsEmpty(OptionB) ||
                Validator.IsEmpty(OptionC) || Validator.IsEmpty(OptionD))
            {
                return "All four options (A, B, C, D) are required.";
            }
            return "";
        }

        /// <summary>Shows the question text in lists.</summary>
        public override string ToString()
        {
            return QuestionText;
        }
    }
}
