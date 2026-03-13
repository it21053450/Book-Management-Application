import { Component, OnInit } from '@angular/core';
import { BookService } from '../../services/book.service';
import { Book } from '../../models/book.model';
import { Router } from '@angular/router';

/**
 * Book List Component
 * Displays a list of all books with options to view, edit, and delete
 */
@Component({
  selector: 'app-book-list',
  templateUrl: './book-list.component.html',
  styleUrls: ['./book-list.component.scss']
})
export class BookListComponent implements OnInit {
  // Array to hold the list of books
  books: Book[] = [];

  // Loading state indicator
  loading: boolean = false;

  // Error message to display to user
  errorMessage: string = '';

  // Success message to display to user
  successMessage: string = '';

  // Pagination
  currentPage: number = 1;
  itemsPerPage: number = 10;

  constructor(
    private bookService: BookService,
    private router: Router
  ) { }

  /**
   * Angular lifecycle hook
   * Initializes the component and loads all books
   */
  ngOnInit(): void {
    this.loadBooks();
  }

  /**
   * Load all books from the backend
   */
  loadBooks(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.bookService.getAllBooks().subscribe({
      next: (data) => {
        this.books = data;
        this.loading = false;
        console.log('Books loaded successfully:', this.books);
      },
      error: (error) => {
        this.errorMessage = 'Failed to load books: ' + error.message;
        this.loading = false;
        console.error('Error loading books:', error);
      }
    });
  }

  /**
   * Navigate to the add book page
   */
  navigateToAddBook(): void {
    this.router.navigate(['/add-book']);
  }

  /**
   * Navigate to the edit book page
   * @param id - Book ID to edit
   */
  navigateToEditBook(id: number): void {
    this.router.navigate(['/edit-book', id]);
  }

  /**
   * Delete a book with confirmation
   * @param id - Book ID to delete
   * @param title - Book title for confirmation message
   */
  deleteBook(id: number, title: string): void {
    const confirmDelete = confirm(`Are you sure you want to delete "${title}"?`);

    if (confirmDelete) {
      this.bookService.deleteBook(id).subscribe({
        next: () => {
          this.successMessage = `Book "${title}" deleted successfully!`;
          this.loadBooks();

          // Clear success message after 3 seconds
          setTimeout(() => {
            this.successMessage = '';
          }, 3000);
        },
        error: (error) => {
          this.errorMessage = 'Failed to delete book: ' + error.message;
          console.error('Error deleting book:', error);
        }
      });
    }
  }

  /**
   * Format date for display
   * @param date - Date to format
   * @returns Formatted date string
   */
  formatDate(date: Date | string | undefined): string {
    if (!date) return 'N/A';

    const dateObj = typeof date === 'string' ? new Date(date) : date;
    return dateObj.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }

  /**
   * Get paginated books
   * @returns Books for the current page
   */
  get paginatedBooks(): Book[] {
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    const endIndex = startIndex + this.itemsPerPage;
    return this.books.slice(startIndex, endIndex);
  }

  /**
   * Get total number of pages
   * @returns Total pages
   */
  get totalPages(): number {
    return Math.ceil(this.books.length / this.itemsPerPage);
  }

  /**
   * Move to next page
   */
  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  /**
   * Move to previous page
   */
  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  /**
   * Clear success message
   */
  dismissSuccess(): void {
    this.successMessage = '';
  }

  /**
   * Clear error message
   */
  dismissError(): void {
    this.errorMessage = '';
  }
}
