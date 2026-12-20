using System;

namespace LearnSharp.Data
{
    /// <summary>
    /// Our own (custom) exception for database problems.
    /// Repositories catch the technical SqliteException and throw this one instead,
    /// with a friendly Message for the user. The original error is kept in
    /// InnerException so a developer can still see the details.
    /// </summary>
    public class DatabaseException : Exception
    {
        /// <summary>Creates the exception with a friendly message and the original error.</summary>
        public DatabaseException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
