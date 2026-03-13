# Book Management Application - Frontend

## Overview
This is an Angular-based frontend for the Book Management Application. It provides a user-friendly interface for managing books with support for creating, reading, updating, and deleting books.

## Project Structure
```
frontend/
├── src/
│   ├── app/
│   │   ├── components/           # Angular components
│   │   │   ├── book-list/        # Display all books
│   │   │   └── book-form/        # Add/Edit book form
│   │   ├── models/               # TypeScript interfaces and models
│   │   │   └── book.model.ts     # Book entity definition
│   │   ├── services/             # Angular services
│   │   │   └── book.service.ts   # HTTP service for API communication
│   │   ├── app.component.ts      # Root component
│   │   ├── app.module.ts         # Root module
│   │   └── app-routing.module.ts # Routing configuration
│   ├── assets/                   # Static assets
│   ├── index.html                # Main HTML file
│   ├── main.ts                   # Application entry point
│   └── styles.scss               # Global styles
├── angular.json                  # Angular configuration
├── package.json                  # NPM dependencies
├── tsconfig.json                 # TypeScript configuration
└── README.md                     # This file
```

## Features

✓ Display list of all books  
✓ Add new books  
✓ Edit existing books  
✓ Delete books with confirmation  
✓ Form validation with error messages  
✓ Responsive design (mobile, tablet, desktop)  
✓ Loading indicators  
✓ Success/error notifications  
✓ Pagination for book lists  
✓ Clean and modern UI  

## Prerequisites

- Node.js 18+ and npm 9+
- Angular CLI 17+
- A code editor (VS Code recommended)

## Installation and Setup

### 1. Install Dependencies

```bash
# Navigate to frontend directory
cd frontend

# Install npm packages
npm install
```

### 2. Configure API URL

Update the API URL in [src/app/services/book.service.ts](src/app/services/book.service.ts):

```typescript
private apiUrl = 'http://localhost:5000/api/books';
```

Replace `localhost:5000` with your backend API server URL.

### 3. Start Development Server

```bash
# Run development server
npm start

# Or use ng serve
ng serve

# Navigate to http://localhost:4200/ in your browser
```

The application will automatically reload when you modify any source files.

### 4. Build for Production

```bash
# Build production bundle
npm run build:prod

# Output will be in dist/book-management-app/
```

## Component Documentation

### Book List Component
- **Location:** [src/app/components/book-list](src/app/components/book-list)
- **Purpose:** Display all books in a table format
- **Features:**
  - List all books from the backend
  - Edit and delete books
  - Pagination support
  - Responsive table design

### Book Form Component
- **Location:** [src/app/components/book-form](src/app/components/book-form)
- **Purpose:** Create and edit books
- **Features:**
  - Form validation with real-time error messages
  - Support for both create and edit modes
  - Date picker for publication date
  - ISBN format validation
  - Cancel and reset options

## Service Documentation

### Book Service
- **Location:** [src/app/services/book.service.ts](src/app/services/book.service.ts)
- **Purpose:** Handle all HTTP communication with the backend API
- **Methods:**
  - `getAllBooks()` - Get all books
  - `getBookById(id)` - Get a specific book
  - `createBook(book)` - Create a new book
  - `updateBook(id, book)` - Update a book
  - `deleteBook(id)` - Delete a book

## Routing

The application uses Angular Router with the following routes:

| Route | Component | Purpose |
|-------|-----------|---------|
| `/` | BookListComponent | Display all books |
| `/add-book` | BookFormComponent | Add new book form |
| `/edit-book/:id` | BookFormComponent | Edit book form |

## Code Comments

All files include comprehensive comments explaining:
- Component/Service purpose
- Method functionality
- Input/Output parameters
- Important logic and validation

## Clean Architecture Principles

1. **Separation of Concerns** - Components, services, and models are separated
2. **Reusable Services** - Book service can be injected and reused
3. **Component Modularity** - Each component has single responsibility
4. **Reactive Forms** - Uses Angular Reactive Forms for form handling
5. **Error Handling** - Proper error handling and user feedback
6. **Responsive Design** - Mobile-first approach with responsive layouts
7. **Code Organization** - Logical folder structure and naming conventions

## Styling

- **Global Styles:** [src/styles.scss](src/styles.scss)
- **Component Styles:** Individual SCSS files in component folders
- **Color Scheme:** Professional blue and gray palette
- **Responsive:** Mobile, tablet, and desktop support

## Form Validation

### Book Title
- Required field
- Minimum 3 characters
- Maximum 500 characters

### Book Author
- Required field
- Minimum 2 characters
- Maximum 300 characters

### ISBN
- Required field
- Valid ISBN-10 or ISBN-13 format

### Publication Date
- Required field
- Cannot be in the future
- Date picker interface

## API Integration

The frontend communicates with the backend API at:
```
Base URL: http://localhost:5000/api/books
```

### Endpoints Used

```
GET    /api/books              - Get all books
GET    /api/books/{id}         - Get book by ID
POST   /api/books              - Create new book
PUT    /api/books/{id}         - Update book
DELETE /api/books/{id}         - Delete book
```

## Testing

Run unit tests:

```bash
ng test
```

Run end-to-end tests:

```bash
ng e2e
```

## Performance Optimization

- Lazy loading for routes (can be implemented)
- OnPush change detection (can be implemented)
- HTTP caching with proper headers
- Pagination to limit data loads

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)
- Mobile browsers (iOS Safari, Chrome Mobile)

## Troubleshooting

### CORS Errors
If you get CORS errors, ensure the backend is configured to accept requests from `http://localhost:4200`.

### API Connection Issues
1. Check if backend is running on the correct port
2. Verify API URL in [book.service.ts](src/app/services/book.service.ts)
3. Check browser console for detailed errors

### Form Validation Issues
Check browser console and Firefox/Chrome DevTools for validation error details.

## Development Guidelines

1. **Component Creation:** Use `ng generate component` command
2. **Service Creation:** Use `ng generate service` command
3. **Code Style:** Follow Angular style guide
4. **Comments:** Always add comments for complex logic
5. **Error Handling:** Always handle errors gracefully

## Related Documentation

- [Angular Guide](https://angular.io/guide)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
- [Bootstrap CSS Framework](https://getbootstrap.com/) (optional for styling)

## Notes

- API URL configuration is essential before testing
- Ensure backend API is running before starting the frontend
- The application uses Angular 17 with modern features
- All components use TypeScript with strict mode enabled

## Future Enhancements

- Search functionality
- Advanced filtering
- Sort by different columns
- Export to CSV/PDF
- User authentication
- Dark mode theme
- Book categories/genres
- Rating system
