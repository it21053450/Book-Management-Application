import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { Book, BookRequest, BookResponse } from '../models/book.model';

/**
 * Book Service
 * Handles all HTTP communication with the backend API for book operations
 * Implements CRUD operations and error handling
 */
@Injectable({
  providedIn: 'root'
})
export class BookService {
  // API base URL - Update this to match your backend server
  private apiUrl = 'http://localhost:5000/api/books';

  constructor(private http: HttpClient) { }

  /**
   * Get all books from the backend
   * @returns Observable list of books
   */
  getAllBooks(): Observable<Book[]> {
    return this.http.get<Book[]>(this.apiUrl)
      .pipe(
        tap(books => console.log('Books retrieved:', books)),
        catchError(this.handleError)
      );
  }

  /**
   * Get a specific book by ID
   * @param id - Book ID to retrieve
   * @returns Observable of the book
   */
  getBookById(id: number): Observable<Book> {
    return this.http.get<Book>(`${this.apiUrl}/${id}`)
      .pipe(
        tap(book => console.log('Book retrieved:', book)),
        catchError(this.handleError)
      );
  }

  /**
   * Create a new book
   * @param bookRequest - Book data to create
   * @returns Observable of the created book with ID
   */
  createBook(bookRequest: BookRequest): Observable<BookResponse> {
    return this.http.post<BookResponse>(this.apiUrl, bookRequest)
      .pipe(
        tap(book => console.log('Book created:', book)),
        catchError(this.handleError)
      );
  }

  /**
   * Update an existing book
   * @param id - Book ID to update
   * @param bookRequest - Updated book data
   * @returns Observable of the updated book
   */
  updateBook(id: number, bookRequest: BookRequest): Observable<BookResponse> {
    return this.http.put<BookResponse>(`${this.apiUrl}/${id}`, bookRequest)
      .pipe(
        tap(book => console.log('Book updated:', book)),
        catchError(this.handleError)
      );
  }

  /**
   * Delete a book
   * @param id - Book ID to delete
   * @returns Observable of the response
   */
  deleteBook(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`)
      .pipe(
        tap(() => console.log('Book deleted:', id)),
        catchError(this.handleError)
      );
  }

  /**
   * Handle HTTP errors
   * @param error - HTTP error response
   * @returns Observable error
   */
  private handleError(error: HttpErrorResponse) {
    let errorMessage = 'An error occurred while processing your request';

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = `Error: ${error.error.message}`;
    } else {
      // Server-side error
      errorMessage = `Error Code: ${error.status}\nMessage: ${error.message}`;
      if (error.error && error.error.message) {
        errorMessage = error.error.message;
      }
    }

    console.error('Error:', errorMessage);
    return throwError(() => new Error(errorMessage));
  }
}
