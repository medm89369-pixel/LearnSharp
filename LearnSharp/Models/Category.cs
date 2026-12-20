using LearnSharp.Services;

namespace LearnSharp.Models
{
    /// <summary>
    /// A group of lessons, for example "C# Basics" or "Collections".
    /// </summary>
    public class Category : BaseEntity
    {
        /// <summary>Unique name of the category.</summary>
        public string Name { get; set; }

        /// <summary>Short description of what the category covers.</summary>
        public string Description { get; set; }

        /// <summary>Creates an empty category.</summary>
        public Category()
        {
            Name = "";
            Description = "";
        }

        /// <summary>Checks the category data (POLYMORPHISM: overrides BaseEntity).</summary>
        public override string Validate()
        {
            if (Validator.IsEmpty(Name))
            {
                return "Category name is required.";
            }
            if (!Validator.MinLength(Name, 2))
            {
                return "Category name must have at least 2 characters.";
            }
            if (!Validator.MaxLength(Name, 50))
            {
                return "Category name can have at most 50 characters.";
            }
            return "";
        }

        /// <summary>The ComboBox shows the result of ToString(), so we return the name.</summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
