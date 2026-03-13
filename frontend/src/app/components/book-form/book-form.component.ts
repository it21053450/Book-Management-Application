import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { BookService } from '../../services/book.service';
import { Book, BookRequest } from '../../models/book.model';

/**
 * Book Form Component
 * Handles adding and editing books with form validation
 */
@Component({
  selector: 'app-book-form',
  templateUrl: './book-form.component.html',
  styleUrls: ['./book-form.component.scss']
})
export class BookFormComponent implements OnInit {
  // Form group for book form
  bookForm!: FormGroup;

  // Flag to indicate if we're editing or creating
  isEditMode: boolean = false;

  // Book ID when editing
  bookId: number | null = null;

  // Loading state
  loading: boolean = false;

  // Submitted state for showing validation errors
  submitted: boolean = false;

  // Error message
  errorMessage: string = '';

  // Success message
  successMessage: string = '';

  constructor(
    private formBuilder: FormBuilder,
    private bookService: BookService,
    private router: Router,
    private activatedRoute: ActivatedRoute
  ) {
    this.initializeForm();
  }

  /**
   * Angular lifecycle hook
   * Initializes the component and loads book data if editing
   */
  ngOnInit(): void {
    // Check if we're in edit mode
    this.activatedRoute.params.subscribe(params => {
      if (params['id']) {
        this.isEditMode = true;
        this.bookId = +params['id']; // Convert string to number
        this.loadBook(this.bookId!); // Assert that bookId is not null
      }
    });
  }

  /**
   * Initialize the reactive form with validators
   */
  private initializeForm(): void {
    this.bookForm = this.formBuilder.group({
      title: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(500)]],
      author: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(300)]],
      isbn: ['', [Validators.required]],
      publicationDate: ['', [Validators.required, this.validatePastDate.bind(this)]]
    });
  }

  /**
   * Custom validator to ensure publication date is not in the future
   */
  private validatePastDate(control: any) {
    if (!control.value) {
      return null;
    }

    const selectedDate = new Date(control.value);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    if (selectedDate > today) {
      return { futureDate: true };
    }

    return null;
  }

  /**
   * Load book data when editing
   * @param bookId - Book ID to load
   */
  private loadBook(bookId: number): void {
    this.loading = true;
    this.bookService.getBookById(bookId).subscribe({
      next: (book) => {
        this.populateForm(book);
        this.loading = false;
      },
      error: (error) => {
        this.errorMessage = 'Failed to load book: ' + error.message;
        this.loading = false;
      }
    });
  }

  /**
   * Populate form with book data
   * @param book - Book data to populate
   */
  private populateForm(book: Book): void {
    const pubDate = new Date(book.publicationDate);
    const formattedDate = pubDate.toISOString().split('T')[0];

    this.bookForm.patchValue({
      title: book.title,
      author: book.author,
      isbn: book.isbn,
      publicationDate: formattedDate
    });
  }

  /**
   * Handle form submission
   */
  onSubmit(): void {
    this.submitted = true;
    this.errorMessage = '';
    this.successMessage = '';

    if (this.bookForm.invalid) {
      this.errorMessage = 'Please fix the validation errors before submitting.';
      return;
    }

    const bookData: BookRequest = this.bookForm.value;

    if (this.isEditMode && this.bookId) {
      this.updateBook(bookData);
    } else {
      this.createBook(bookData);
    }
  }

  /**
   * Create a new book
   * @param bookData - Book data to create
   */
  private createBook(bookData: BookRequest): void {
    this.loading = true;
    this.bookService.createBook(bookData).subscribe({
      next: (response) => {
        this.successMessage = 'Book created successfully!';
        this.loading = false;

        // Navigate to book list after 1.5 seconds
        setTimeout(() => {
          this.router.navigate(['/']);
        }, 1500);
      },
      error: (error) => {
        this.errorMessage = 'Failed to create book: ' + error.message;
        this.loading = false;
      }
    });
  }

  /**
   * Update an existing book
   * @param bookData - Updated book data
   */
  private updateBook(bookData: BookRequest): void {
    if (!this.bookId) return;

    this.loading = true;
    this.bookService.updateBook(this.bookId, bookData).subscribe({
      next: (response) => {
        this.successMessage = 'Book updated successfully!';
        this.loading = false;

        // Navigate to book list after 1.5 seconds
        setTimeout(() => {
          this.router.navigate(['/']);
        }, 1500);
      },
      error: (error) => {
        this.errorMessage = 'Failed to update book: ' + error.message;
        this.loading = false;
      }
    });
  }

  /**
   * Navigate back to book list
   */
  cancel(): void {
    this.router.navigate(['/']);
  }

  /**
   * Reset form to initial state
   */
  resetForm(): void {
    if (this.isEditMode && this.bookId) {
      this.loadBook(this.bookId);
    } else {
      this.bookForm.reset();
      this.submitted = false;
    }
  }

  /**
   * Get form control for template
   */
  get f() {
    return this.bookForm.controls;
  }

  /**
   * Check if a field has error
   */
  hasError(fieldName: string, errorType: string): boolean {
    const field = this.bookForm.get(fieldName);
    return !!(field && field.hasError(errorType) && (field.dirty || field.touched || this.submitted));
  }

  /**
   * Get error message for a field
   */
  getErrorMessage(fieldName: string): string {
    const field = this.bookForm.get(fieldName);

    if (!field || !field.errors) {
      return '';
    }

    if (field.hasError('required')) {
      return `${this.capitalizeFieldName(fieldName)} is required`;
    }
    if (field.hasError('minlength')) {
      return `${this.capitalizeFieldName(fieldName)} must be at least ${field.errors['minlength'].requiredLength} characters`;
    }
    if (field.hasError('maxlength')) {
      return `${this.capitalizeFieldName(fieldName)} cannot exceed ${field.errors['maxlength'].requiredLength} characters`;
    }
    if (field.hasError('pattern')) {
      return 'ISBN format is invalid. Please enter a valid ISBN.';
    }
    if (field.hasError('futureDate')) {
      return 'Publication date cannot be in the future';
    }

    return 'Invalid input';
  }

  /**
   * Capitalize field name for display
   */
  private capitalizeFieldName(fieldName: string): string {
    return fieldName.charAt(0).toUpperCase() + fieldName.slice(1).replace(/([A-Z])/g, ' $1');
  }
}
