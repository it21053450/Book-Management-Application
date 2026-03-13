namespace BookManagementAPI.Models
{
    /// <summary>
    /// Book entity model representing a book record in the database
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Unique identifier for the book
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Title of the book
        /// </summary>
        public required string Title { get; set; }

        /// <summary>
        /// Author of the book
        /// </summary>
        public required string Author { get; set; }

        /// <summary>
        /// ISBN (International Standard Book Number) of the book
        /// </summary>
        public required string ISBN { get; set; }

        /// <summary>
        /// Publication date of the book
        /// </summary>
        public DateTime PublicationDate { get; set; }

        /// <summary>
        /// Timestamp for when the record was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp for when the record was last updated
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
