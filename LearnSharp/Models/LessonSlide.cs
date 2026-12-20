using System;
using LearnSharp.Services;

namespace LearnSharp.Models
{
    /// <summary>
    /// One slide of a lesson. A lesson is split into 5-7 short slides, each with ONE idea.
    /// The SlideType decides how the slide player shows it:
    ///   Intro   - the start of the lesson, with a real-life analogy
    ///   Concept - an explanation
    ///   Code    - a code example in a dark, colored code card
    ///   Check   - a small interactive question (true/false or type the answer)
    ///   Summary - the last slide, with the "Take the quiz" button
    /// </summary>
    public class LessonSlide : BaseEntity
    {
        /// <summary>All allowed slide types (also used to fill ComboBoxes).</summary>
        public static readonly string[] SlideTypes = { "Intro", "Concept", "Code", "Check", "Summary" };

        // ENCAPSULATION: only the known slide types are accepted.
        private string slideType = "Concept";

        /// <summary>Foreign key to the Lessons table.</summary>
        public int LessonId { get; set; }

        /// <summary>Position of the slide inside the lesson (1, 2, 3...).</summary>
        public int OrderNo { get; set; }

        /// <summary>Intro, Concept, Code, Check or Summary.</summary>
        public string SlideType
        {
            get { return slideType; }
            set
            {
                if (Array.IndexOf(SlideTypes, value) < 0)
                {
                    throw new ArgumentException("Slide type must be Intro, Concept, Code, Check or Summary.");
                }
                slideType = value;
            }
        }

        /// <summary>Slide title.</summary>
        public string Title { get; set; }

        /// <summary>The main text (for Check slides: the explanation shown after answering).</summary>
        public string Body { get; set; }

        /// <summary>Optional code shown in the code card.</summary>
        public string CodeExample { get; set; }

        /// <summary>Only for Check slides: the question.</summary>
        public string CheckQuestion { get; set; }

        /// <summary>
        /// Only for Check slides: the correct answer. "True" / "False" shows two buttons,
        /// any other text means the student types the answer.
        /// </summary>
        public string CheckAnswer { get; set; }

        /// <summary>Creates an empty concept slide.</summary>
        public LessonSlide()
        {
            Title = "";
            Body = "";
            CodeExample = "";
            CheckQuestion = "";
            CheckAnswer = "";
            OrderNo = 1;
        }

        /// <summary>True when the check answer is True or False (so we show two buttons).</summary>
        public bool IsTrueFalse
        {
            get
            {
                string answer = (CheckAnswer ?? "").Trim();
                return answer.Equals("True", StringComparison.OrdinalIgnoreCase) ||
                       answer.Equals("False", StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Compares the student's answer with the correct one, ignoring upper/lower case
        /// and spaces, so " Int " and "int" both count as correct.
        /// </summary>
        public bool IsCorrectAnswer(string answer)
        {
            string expected = Normalize(CheckAnswer);
            string given = Normalize(answer);
            return expected.Length > 0 && expected == given;
        }

        /// <summary>Lower case without any spaces.</summary>
        private static string Normalize(string text)
        {
            return (text ?? "").Replace(" ", "").Trim().ToLowerInvariant();
        }

        /// <summary>An emoji per slide type, shown on the slide.</summary>
        public string Emoji
        {
            get
            {
                switch (slideType)
                {
                    case "Intro": return "👋";
                    case "Code": return "💻";
                    case "Check": return "🤔";
                    case "Summary": return "🏁";
                    default: return "💡";
                }
            }
        }

        /// <summary>Checks the slide data (POLYMORPHISM: overrides BaseEntity).</summary>
        public override string Validate()
        {
            if (LessonId <= 0)
            {
                return "Please choose a lesson.";
            }
            if (Validator.IsEmpty(Title))
            {
                return "Slide title is required.";
            }
            if (slideType == "Check")
            {
                if (Validator.IsEmpty(CheckQuestion) || Validator.IsEmpty(CheckAnswer))
                {
                    return "A Check slide needs a question and an answer.";
                }
            }
            else if (Validator.IsEmpty(Body) && Validator.IsEmpty(CodeExample))
            {
                return "The slide needs a text or a code example.";
            }
            if (OrderNo < 1)
            {
                return "Order number must be 1 or more.";
            }
            return "";
        }

        /// <summary>For lists: "3. Loops in real life".</summary>
        public override string ToString()
        {
            return OrderNo + ". " + Title;
        }
    }
}
