namespace LearnSharp.Models
{
    /// <summary>
    /// The common parent of every model class (ABSTRACTION + INHERITANCE).
    /// It holds the Id that every table has, and forces each child class
    /// to write its own Validate() method (POLYMORPHISM).
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>Primary key of the row in the database.</summary>
        public int Id { get; set; }

        /// <summary>
        /// Checks the object's data. Returns an empty string when everything is valid,
        /// otherwise a friendly error message that can be shown to the user.
        /// It is abstract, so every child class MUST override it.
        /// </summary>
        public abstract string Validate();
    }
}
