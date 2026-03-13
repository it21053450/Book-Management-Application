# Book Management Application

A complete web application for managing a library of books with a modern frontend and robust backend API.

## 🚀 Quick Start

This project consists of two parts:

1. **Backend** - ASP.NET Core API with Entity Framework Core
2. **Frontend** - Angular web application

## 📋 Project Structure

```
Enhancer/
├── Backend/
│   ├── Controllers/              # REST API endpoints
│   ├── Models/                   # Data models
│   ├── Data/                     # Entity Framework DbContext
│   ├── Repositories/             # Data access layer
│   ├── Services/                 # Business logic layer
│   ├── Program.cs                # Application configuration
│   ├── appsettings.json          # Configuration file
│   ├── BookManagementAPI.csproj  # Project file
│   └── README.md                 # Backend documentation
│
└── frontend/
    ├── src/
    │   ├── app/
    │   │   ├── components/        # Angular components
    │   │   ├── models/            # TypeScript interfaces
    │   │   ├── services/          # HTTP services
    │   │   └── app.module.ts      # Root module
    │   ├── index.html             # Main HTML file
    │   ├── main.ts                # Entry point
    │   └── styles.scss            # Global styles
    ├── package.json               # NPM dependencies
    ├── angular.json               # Angular configuration
    ├── tsconfig.json              # TypeScript configuration
    └── README.md                  # Frontend documentation
```

## ✨ Features

### Backend Features
✓ RESTful API design with CRUD operations  
✓ Entity Framework Core with SQL Server  
✓ Repository and Service patterns  
✓ Comprehensive input validation  
✓ Error handling and logging  
✓ CORS enabled for frontend  
✓ Swagger API documentation  
✓ Clean architecture with separated concerns  

### Frontend Features
✓ Display book list with pagination  
✓ Add new books with form validation  
✓ Edit existing books  
✓ Delete books with confirmation  
✓ Responsive design (mobile, tablet, desktop)  
✓ Real-time form validation  
✓ Success/error notifications  
✓ Clean and modern UI  

## 🛠️ Technology Stack

### Backend
- **Framework:** ASP.NET Core 8.0
- **Language:** C#
- **Database:** SQL Server with Entity Framework Core
- **API Documentation:** Swagger/OpenAPI

### Frontend
- **Framework:** Angular 17
- **Language:** TypeScript
- **Styling:** SCSS
- **HTTP Client:** Angular HttpClientModule
- **Forms:** Reactive Forms

## 📦 Data Model

### Book Entity
```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }        // Required, Max 500 chars
    public string Author { get; set; }       // Required, Max 300 chars
    public string ISBN { get; set; }         // Required, Unique
    public DateTime PublicationDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK or later
- Node.js 18+ and npm 9+
- SQL Server 2019 or later
- Angular CLI 17+

### Backend Setup

1. Navigate to the Backend folder:
```bash
cd Backend
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Update the connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=BookManagementDb;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

4. Create the database:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

5. Run the backend server:
```bash
dotnet run
```

Backend will start at: `https://localhost:5001` or `http://localhost:5000`

API Documentation will be at: `https://localhost:5001/swagger`

### Frontend Setup

1. Navigate to the frontend folder:
```bash
cd frontend
npm install
```

2. The API URL is pre-configured in `src/app/services/book.service.ts`

3. Start the development server:
```bash
npm start
```

Frontend will start at: `http://localhost:4200`

## 📖 API Documentation

### Base URL
```
http://localhost:5000/api/books
```

### Endpoints

#### Get All Books
```
GET /api/books
Response: Array of Book objects
```

#### Get Book by ID
```
GET /api/books/{id}
Response: Single Book object
```

#### Create Book
```
POST /api/books
Content-Type: application/json

Body:
{
  "title": "Book Title",
  "author": "Author Name",
  "isbn": "978-3-16-148410-0",
  "publicationDate": "2023-01-15"
}

Response: Created Book with ID
```

#### Update Book
```
PUT /api/books/{id}
Content-Type: application/json

Body: Same as Create request
Response: Updated Book object
```

#### Delete Book
```
DELETE /api/books/{id}
Response: Success/Error message
```

## 🏗️ Architecture

### Clean Architecture Layers

#### Backend
1. **Controllers** - HTTP request handling
2. **Services** - Business logic and validation
3. **Repositories** - Data access abstraction
4. **Data** - Entity Framework DbContext
5. **Models** - Entity definitions

#### Frontend
1. **Components** - Visual UI components
2. **Services** - HTTP communication
3. **Models** - TypeScript interfaces
4. **Routing** - Application navigation

## 📝 Code Documentation

All code includes comprehensive comments explaining:
- Class and method purposes
- Parameter and return value descriptions
- Business logic and validation rules
- Error handling approaches

## 🔧 Configuration

### Backend Configuration
- Database connection string in `appsettings.json`
- CORS policy for frontend in `Program.cs`
- Logging configuration in `appsettings.json`

### Frontend Configuration
- API URL in `src/app/services/book.service.ts`
- Environment configuration in `src/environments/`
- Angular configuration in `angular.json`

## 🧪 Testing

### Backend
```bash
dotnet test
```

### Frontend
```bash
ng test
```

## 📦 Build and Deployment

### Backend Build
```bash
dotnet publish -c Release -o ./publish
```

### Frontend Build
```bash
npm run build:prod
```

## 🐛 Troubleshooting

### CORS Errors
- Ensure backend CORS policy includes frontend URL
- Check that frontend port matches CORS configuration

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database exists or auto-creation is enabled

### API Connection Errors
- Verify backend is running on correct port
- Check API URL in `book.service.ts`
- Check browser console for detailed errors

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [Angular Documentation](https://angular.io/docs)
- [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)

## 🎯 Future Enhancements

- User authentication and authorization
- Book categories and genres
- Search and advanced filtering
- Sorting by different columns
- Book rating and reviews
- Export to CSV/PDF
- Dark mode theme
- Mobile app version

## 📄 License

This project is created for educational purposes.

## 👨‍💻 Development Notes

### Clean Code Practices
- Clear naming conventions
- Single responsibility principle
- DRY (Don't Repeat Yourself)
- Comprehensive error handling
- Detailed code comments

### Validation
- Input validation at service layer
- Form validation in Angular components
- Database constraints at data layer
- Custom validators for complex rules

### Error Handling
- Try-catch blocks with meaningful messages
- Logging at each layer
- User-friendly error messages
- Proper HTTP status codes

## ⚡ Performance Considerations

- Pagination on book list
- Lazy loading for routes (Angular)
- HTTP caching strategies
- Optimized database queries with EF Core
- Responsive images and styles
- Minimized bundle sizes

## 🔐 Security Features

- Input validation and sanitization
- CORS protection
- Secure connection (HTTPS)
- SQL injection prevention with parameterized queries
- XSS protection in Angular

---

**Created with ❤️ for book management excellence**

For detailed documentation, see:
- [Backend README](Backend/README.md)
- [Frontend README](frontend/README.md)
