using Microsoft.AspNetCore.Mvc;
using BookManagementAPI.Models;
using BookManagementAPI.Services;

namespace BookManagementAPI.Controllers
{
    /// <summary>
    /// API controller for book management operations
    /// Handles all HTTP requests related to book CRUD operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        /// <summary>
        /// Get all books
        /// </summary>
        /// <returns>List of all books</returns>
        /// <response code="200">Returns the list of books</response>
        /// <response code="500">If there is a server error</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
            try
            {
                _logger.LogInformation("GetAllBooks endpoint called");
                var books = await _bookService.GetAllBooksAsync();
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllBooks endpoint");
                return StatusCode(500, new { message = "An error occurred while retrieving books", error = ex.Message });
            }
        }

        /// <summary>
        /// Get a book by ID
        /// </summary>
        /// <param name="id">The ID of the book to retrieve</param>
        /// <returns>The book object if found</returns>
        /// <response code="200">Returns the requested book</response>
        /// <response code="404">If the book is not found</response>
        /// <response code="400">If the ID is invalid</response>
        /// <response code="500">If there is a server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            try
            {
                _logger.LogInformation($"GetBookById endpoint called with ID: {id}");

                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid book ID. ID must be greater than 0" });
                }

                var book = await _bookService.GetBookByIdAsync(id);

                if (book == null)
                {
                    return NotFound(new { message = $"Book with ID {id} not found" });
                }

                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetBookById endpoint with ID: {id}");
                return StatusCode(500, new { message = "An error occurred while retrieving the book", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new book
        /// </summary>
        /// <param name="book">The book object to create</param>
        /// <returns>The created book object with ID</returns>
        /// <response code="201">Book created successfully</response>
        /// <response code="400">If the input is invalid</response>
        /// <response code="500">If there is a server error</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Book>> CreateBook([FromBody] Book book)
        {
            try
            {
                _logger.LogInformation("CreateBook endpoint called");

                if (book == null)
                {
                    return BadRequest(new { message = "Book object is required" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdBook = await _bookService.CreateBookAsync(book);
                return CreatedAtAction(nameof(GetBookById), new { id = createdBook.Id }, createdBook);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error in CreateBook endpoint");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateBook endpoint");
                return StatusCode(500, new { message = "An error occurred while creating the book", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="id">The ID of the book to update</param>
        /// <param name="book">The updated book object</param>
        /// <returns>The updated book object</returns>
        /// <response code="200">Book updated successfully</response>
        /// <response code="404">If the book is not found</response>
        /// <response code="400">If the input is invalid</response>
        /// <response code="500">If there is a server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Book>> UpdateBook(int id, [FromBody] Book book)
        {
            try
            {
                _logger.LogInformation($"UpdateBook endpoint called with ID: {id}");

                if (book == null)
                {
                    return BadRequest(new { message = "Book object is required" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updatedBook = await _bookService.UpdateBookAsync(id, book);
                return Ok(updatedBook);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, $"Validation error in UpdateBook endpoint with ID: {id}");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex) when (ex.Message.Contains("not found"))
            {
                _logger.LogWarning(ex, $"Book not found in UpdateBook endpoint with ID: {id}");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in UpdateBook endpoint with ID: {id}");
                return StatusCode(500, new { message = "An error occurred while updating the book", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a book
        /// </summary>
        /// <param name="id">The ID of the book to delete</param>
        /// <returns>Success message</returns>
        /// <response code="200">Book deleted successfully</response>
        /// <response code="404">If the book is not found</response>
        /// <response code="400">If the ID is invalid</response>
        /// <response code="500">If there is a server error</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DeleteBook(int id)
        {
            try
            {
                _logger.LogInformation($"DeleteBook endpoint called with ID: {id}");

                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid book ID. ID must be greater than 0" });
                }

                var result = await _bookService.DeleteBookAsync(id);

                if (!result)
                {
                    return NotFound(new { message = $"Book with ID {id} not found" });
                }

                return Ok(new { message = $"Book with ID {id} deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in DeleteBook endpoint with ID: {id}");
                return StatusCode(500, new { message = "An error occurred while deleting the book", error = ex.Message });
            }
        }
    }
}
