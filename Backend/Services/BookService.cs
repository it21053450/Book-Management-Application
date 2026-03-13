using BookManagementAPI.Models;
using BookManagementAPI.Repositories;

namespace BookManagementAPI.Services
{
    /// <summary>
    /// Implementation of IBookService
    /// Contains business logic for book operations
    /// </summary>
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<BookService> _logger;

        public BookService(IBookRepository bookRepository, ILogger<BookService> logger)
        {
            _bookRepository = bookRepository;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all books from the database
        /// </summary>
        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all books from database");
                var books = await _bookRepository.GetAllBooksAsync();
                _logger.LogInformation($"Successfully retrieved {books.Count} books");
                return books;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all books");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a specific book by ID with validation
        /// </summary>
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    throw new ArgumentException("Book ID must be greater than 0", nameof(id));
                }

                _logger.LogInformation($"Fetching book with ID: {id}");
                var book = await _bookRepository.GetBookByIdAsync(id);
                
                if (book == null)
                {
                    _logger.LogWarning($"Book with ID {id} not found");
                }

                return book;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving book with ID {id}");
                throw;
            }
        }

        /// <summary>
        /// Creates a new book with input validation
        /// </summary>
        public async Task<Book> CreateBookAsync(Book book)
        {
            try
            {
                // Validate input
                ValidateBook(book);

                _logger.LogInformation($"Creating new book: {book.Title}");
                var createdBook = await _bookRepository.AddBookAsync(book);
                _logger.LogInformation($"Book created successfully with ID: {createdBook.Id}");
                
                return createdBook;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book");
                throw;
            }
        }

        /// <summary>
        /// Updates an existing book with input validation
        /// </summary>
        public async Task<Book> UpdateBookAsync(int id, Book book)
        {
            try
            {
                if (id <= 0)
                {
                    throw new ArgumentException("Book ID must be greater than 0", nameof(id));
                }

                // Validate input
                ValidateBook(book);

                // Check if book exists
                var existingBook = await _bookRepository.GetBookByIdAsync(id);
                if (existingBook == null)
                {
                    throw new Exception($"Book with ID {id} not found");
                }

                book.Id = id;
                _logger.LogInformation($"Updating book with ID: {id}");
                var updatedBook = await _bookRepository.UpdateBookAsync(book);
                _logger.LogInformation($"Book with ID {id} updated successfully");

                return updatedBook;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating book with ID {id}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a book with validation
        /// </summary>
        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    throw new ArgumentException("Book ID must be greater than 0", nameof(id));
                }

                _logger.LogInformation($"Deleting book with ID: {id}");
                var result = await _bookRepository.DeleteBookAsync(id);
                
                if (result)
                {
                    _logger.LogInformation($"Book with ID {id} deleted successfully");
                }
                else
                {
                    _logger.LogWarning($"Book with ID {id} not found for deletion");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting book with ID {id}");
                throw;
            }
        }

        /// <summary>
        /// Validates book object for business rules
        /// </summary>
        private static void ValidateBook(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException(nameof(book));
            }

            if (string.IsNullOrWhiteSpace(book.Title))
            {
                throw new ArgumentException("Book title is required", nameof(book.Title));
            }

            if (string.IsNullOrWhiteSpace(book.Author))
            {
                throw new ArgumentException("Book author is required", nameof(book.Author));
            }

            if (string.IsNullOrWhiteSpace(book.ISBN))
            {
                throw new ArgumentException("Book ISBN is required", nameof(book.ISBN));
            }

            if (book.PublicationDate == default)
            {
                throw new ArgumentException("Book publication date is required", nameof(book.PublicationDate));
            }

            if (book.PublicationDate > DateTime.Now)
            {
                throw new ArgumentException("Publication date cannot be in the future", nameof(book.PublicationDate));
            }

            if (book.Title.Length > 500)
            {
                throw new ArgumentException("Book title cannot exceed 500 characters", nameof(book.Title));
            }

            if (book.Author.Length > 300)
            {
                throw new ArgumentException("Book author cannot exceed 300 characters", nameof(book.Author));
            }
        }
    }
}
