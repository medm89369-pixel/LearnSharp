using LearnSharp.Services;

namespace LearnSharp.Models
{
    /// <summary>
    /// One lesson: an explanation, a code example and a difficulty level.
    /// Every lesson belongs to one category.
    /// </summary>
    public class Lesson : BaseEntity
    {
        /// <summary>The allowed difficulty values (used to fill ComboBoxes too).</summary>
        public static readonly string[] Difficulties = { "Beginner", "Intermediate", "Advanced" };

        /// <summary>Foreign key to the Categories table.</summary>
        public int CategoryId { get; set; }

        /// <summary>Name of the category (filled by a JOIN, only for display).</summary>
        public string CategoryName { get; set; }

        /// <summary>Lesson title.</summary>
        public string Title { get; set; }

        /// <summary>The explanation text.</summary>
        public string Content { get; set; }

        /// <summary>A small C# program that shows the topic.</summary>
        public string CodeExample { get; set; }

        /// <summary>Beginner, Intermediate or Advanced.</summary>
        public string Difficulty { get; set; }

        /// <summary>Position of the lesson inside its category.</summary>
        public int OrderNo { get; set; }

        /// <summary>Creates an empty beginner lesson.</summary>
        public Lesson()
        {
            CategoryName = "";
            Title = "";
            Content = "";
            CodeExample = "";
            Difficulty = "Beginner";
            OrderNo = 1;
        }

        /// <summary>Checks the lesson data (POLYMORPHISM: overrides BaseEntity).</summary>
        public override string Validate()
        {
            if (CategoryId <= 0)
            {
                return "Please choose a category.";
            }
            if (Validator.IsEmpty(Title))
            {
                return "Lesson title is required.";
            }
            if (!Validator.MinLength(Title, 3))
            {
                return "Lesson title must have at least 3 characters.";
            }
            if (Validator.IsEmpty(Content))
            {
                return "Lesson content is required.";
            }
            if (System.Array.IndexOf(Difficulties, Difficulty) < 0)
            {
                return "Difficulty must be Beginner, Intermediate or Advanced.";
            }
            if (OrderNo < 1)
            {
                return "Order number must be 1 or more.";
            }
            return "";
        }

        /// <summary>Shows the title in lists and ComboBoxes.</summary>
        public override string ToString()
        {
            return Title;
        }
    }
}
