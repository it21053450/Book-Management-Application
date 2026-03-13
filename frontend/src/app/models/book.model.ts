/**
 * Book Model
 * Represents a book entity in the application
 */
export interface Book {
  id?: number;
  title: string;
  author: string;
  isbn: string;
  publicationDate: Date | string;
  createdAt?: Date;
  updatedAt?: Date | null;
}

/**
 * Book Response Model
 * Used for API responses
 */
export interface BookResponse extends Book {
  id: number;
  createdAt: Date;
  updatedAt: Date | null;
}

/**
 * Book Request Model
 * Used for creating or updating books
 */
export interface BookRequest {
  title: string;
  author: string;
  isbn: string;
  publicationDate: Date | string;
}
