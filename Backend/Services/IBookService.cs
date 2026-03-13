using BookManagementAPI.Models;

namespace BookManagementAPI.Services
{
    /// <summary>
    /// Interface for book business logic service
    /// </summary>
    public interface IBookService
    {
        /// <summary>
        /// Get all books with business logic processing
        /// </summary>
        Task<IEnumerable<Book>> GetAllBooksAsync();

        /// <summary>
        /// Get a specific book by ID with validation
        /// </summary>
        Task<Book?> GetBookByIdAsync(int id);

        /// <summary>
        /// Create a new book with validation
        /// </summary>
        Task<Book> CreateBookAsync(Book book);

        /// <summary>
        /// Update an existing book with validation
        /// </summary>
        Task<Book> UpdateBookAsync(int id, Book book);

        /// <summary>
        /// Delete a book with validation
        /// </summary>
        Task<bool> DeleteBookAsync(int id);
    }
}
