# Book Management API - Backend

## Overview
This is an ASP.NET Core RESTful API for managing books with full CRUD operations. It uses Entity Framework Core with SQL Server for database operations and follows clean architecture principles.

## Architecture

### Project Structure
```
Backend/
├── Controllers/           # API endpoint definitions
├── Models/               # Entity models (Book)
├── Data/                 # Entity Framework DbContext
├── Repositories/         # Data access layer with repository pattern
├── Services/             # Business logic layer
├── Program.cs            # Application startup configuration
├── appsettings.json      # Configuration file
└── BookManagementAPI.csproj # Project file with dependencies
```

### Architecture Layers

1. **Controllers Layer** - Handles HTTP requests and responses
2. **Services Layer** - Contains business logic and validation
3. **Repository Layer** - Abstracts data access operations
4. **Data Layer** - Entity Framework Core DbContext
5. **Models Layer** - Entity definitions for database

## Prerequisites

- .NET 8 SDK or later
- SQL Server 2019 or later
- Visual Studio 2022 or Visual Studio Code

## Setup Instructions

### 1. Database Configuration

Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=BookManagementDb;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name (e.g., `localhost` or `.\SQLEXPRESS`).

### 2. Create Database

Run the following commands in the Package Manager Console or terminal:

```bash
# Navigate to the Backend directory
cd Backend

# Restore packages
dotnet restore

# Create migrations
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

Alternatively, use `EnsureCreated()` in `Program.cs` which will automatically create the database on first run.

### 3. Run the Application

```bash
# From the Backend directory
dotnet run
```

The API will be available at: `https://localhost:5001` or `http://localhost:5000`

Swagger documentation will be available at: `https://localhost:5001/swagger`

## API Endpoints

### Get All Books
```
GET /api/books
```

### Get Book by ID
```
GET /api/books/{id}
```

### Create New Book
```
POST /api/books
Content-Type: application/json

{
  "title": "Book Title",
  "author": "Author Name",
  "isbn": "978-3-16-148410-0",
  "publicationDate": "2023-01-15"
}
```

### Update Book
```
PUT /api/books/{id}
Content-Type: application/json

{
  "title": "Updated Title",
  "author": "Updated Author",
  "isbn": "978-3-16-148410-0",
  "publicationDate": "2023-01-15"
}
```

### Delete Book
```
DELETE /api/books/{id}
```

## Code Comments and Documentation

All classes, methods, and properties include XML documentation comments that explain:
- Purpose of the code
- Parameters and return values
- Exceptions that may be thrown
- Business logic and validation rules

## Clean Architecture Principles Applied

1. **Separation of Concerns** - Each layer has specific responsibilities
2. **Dependency Injection** - Services are injected, not instantiated
3. **Repository Pattern** - Data access is abstracted through interfaces
4. **Single Responsibility** - Each class has one reason to change
5. **Logging** - Comprehensive logging for debugging and monitoring
6. **Validation** - Input validation at service layer
7. **Error Handling** - Proper exception handling with meaningful messages

## Features

✓ RESTful API design  
✓ CRUD operations for books  
✓ Entity Framework Core with SQL Server  
✓ Service and Repository layers  
✓ Input validation and error handling  
✓ Comprehensive logging  
✓ CORS configuration for Angular frontend  
✓ Swagger API documentation  
✓ Clean code with detailed comments  

## Database Schema

### Books Table
- **Id** (int) - Primary Key, Auto-increment
- **Title** (nvarchar(500)) - Required
- **Author** (nvarchar(300)) - Required
- **ISBN** (nvarchar(20)) - Required, Unique
- **PublicationDate** (datetime) - Required
- **CreatedAt** (datetime) - Auto-set on creation
- **UpdatedAt** (datetime) - Auto-set on update

## Dependencies

- EntityFrameworkCore 8.0.0
- EntityFrameworkCore.SqlServer 8.0.0
- EntityFrameworkCore.Tools 8.0.0
- Swashbuckle.AspNetCore 6.4.0

## Notes for Database Setup

When you're ready to connect to your actual SQL Server database:

1. Update the connection string in `appsettings.json`
2. Run `dotnet ef migrations add ` only if you made schema changes
3. Run `dotnet ef database update` to apply migrations
4. The database and tables will be created automatically

The application is designed to work with both development and production databases seamlessly.
