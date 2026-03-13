using Microsoft.EntityFrameworkCore;
using BookManagementAPI.Models;

namespace BookManagementAPI.Data
{
    /// <summary>
    /// Database context for the Book Management application
    /// Handles all database interactions using Entity Framework Core
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet for Books table
        /// </summary>
        public DbSet<Book> Books { get; set; } = null!;

        /// <summary>
        /// Configure the database model and constraints
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                // Set primary key
                entity.HasKey(e => e.Id);

                // Configure properties
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Author)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.ISBN)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.PublicationDate)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Create index for ISBN for faster lookups
                entity.HasIndex(e => e.ISBN)
                    .IsUnique();
            });
        }
    }
}
