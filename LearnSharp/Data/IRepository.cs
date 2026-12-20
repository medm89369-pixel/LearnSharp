using System.Collections.Generic;

namespace LearnSharp.Data
{
    /// <summary>
    /// The contract (ABSTRACTION) that every repository must follow.
    /// T is the model type, for example Lesson or Question.
    /// Because all repositories have the same five CRUD methods, the forms
    /// can use them in the same way.
    /// </summary>
    public interface IRepository<T>
    {
        /// <summary>Returns every row of the table as a list of objects.</summary>
        List<T> GetAll();

        /// <summary>Returns one object by its Id, or null when it does not exist.</summary>
        T GetById(int id);

        /// <summary>Inserts a new row and returns the new Id.</summary>
        int Add(T item);

        /// <summary>Updates an existing row. Returns true when a row was changed.</summary>
        bool Update(T item);

        /// <summary>Deletes a row by its Id. Returns true when a row was deleted.</summary>
        bool Delete(int id);
    }
}
