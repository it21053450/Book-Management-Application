using BookManagementAPI.Models;

namespace BookManagementAPI.Repositories
{
    /// <summary>
    /// Interface for book repository operations
    /// Defines contract for data access operations on books
    /// </summary>
    public interface IBookRepository
    {
        /// <summary>
        /// Get all books from the database
        /// </summary>
        /// <returns>List of all books</returns>
        Task<List<Book>> GetAllBooksAsync();

        /// <summary>
        /// Get a specific book by ID
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Book object if found, null otherwise</returns>
        Task<Book?> GetBookByIdAsync(int id);

        /// <summary>
        /// Add a new book to the database
        /// </summary>
        /// <param name="book">Book object to add</param>
        /// <returns>Added book with generated ID</returns>
        Task<Book> AddBookAsync(Book book);

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="book">Book object with updated values</param>
        /// <returns>Updated book</returns>
        Task<Book> UpdateBookAsync(Book book);

        /// <summary>
        /// Delete a book from the database
        /// </summary>
        /// <param name="id">Book ID to delete</param>
        /// <returns>True if deleted successfully, false otherwise</returns>
        Task<bool> DeleteBookAsync(int id);

        /// <summary>
        /// Check if a book exists in the database
        /// </summary>
        /// <param name="id">Book ID to check</param>
        /// <returns>True if book exists, false otherwise</returns>
        Task<bool> BookExistsAsync(int id);
    }
}
