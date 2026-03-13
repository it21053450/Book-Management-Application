using Microsoft.EntityFrameworkCore;
using BookManagementAPI.Data;
using BookManagementAPI.Models;

namespace BookManagementAPI.Repositories
{
    /// <summary>
    /// Implementation of IBookRepository
    /// Handles all database operations for books using Entity Framework Core
    /// </summary>
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all books from the database
        /// </summary>
        public async Task<List<Book>> GetAllBooksAsync()
        {
            try
            {
                return await _context.Books
                    .OrderByDescending(b => b.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving books from database", ex);
            }
        }

        /// <summary>
        /// Retrieves a specific book by its ID
        /// </summary>
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            try
            {
                return await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving book with ID {id}", ex);
            }
        }

        /// <summary>
        /// Adds a new book to the database
        /// </summary>
        public async Task<Book> AddBookAsync(Book book)
        {
            try
            {
                book.CreatedAt = DateTime.UtcNow;
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                return book;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding book to database", ex);
            }
        }

        /// <summary>
        /// Updates an existing book in the database
        /// </summary>
        public async Task<Book> UpdateBookAsync(Book book)
        {
            try
            {
                var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Id == book.Id);
                
                if (existingBook == null)
                {
                    throw new Exception($"Book with ID {book.Id} not found");
                }

                // Update properties
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.ISBN = book.ISBN;
                existingBook.PublicationDate = book.PublicationDate;
                existingBook.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return existingBook;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating book in database", ex);
            }
        }

        /// <summary>
        /// Deletes a book from the database
        /// </summary>
        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {
                var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
                
                if (book == null)
                {
                    return false;
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting book from database", ex);
            }
        }

        /// <summary>
        /// Checks if a book exists in the database
        /// </summary>
        public async Task<bool> BookExistsAsync(int id)
        {
            try
            {
                return await _context.Books.AnyAsync(b => b.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking if book exists", ex);
            }
        }
    }
}
