# Quick Reference Guide

## 🚀 Start Both Servers

### Terminal 1 - Backend
```bash
cd Backend
dotnet run
# Runs on: http://localhost:5000
# Swagger: https://localhost:5001/swagger
```

### Terminal 2 - Frontend
```bash
cd frontend
npm start
# Runs on: http://localhost:4200
```

## 🔗 Important URLs

| Service | URL | Purpose |
|---------|-----|---------|
| Frontend | `http://localhost:4200` | Web application |
| Backend API | `http://localhost:5000/api` | REST API base |
| Swagger Docs | `https://localhost:5001/swagger` | API documentation |
| Books Endpoint | `http://localhost:5000/api/books` | Books CRUD |

## 📝 API Endpoints Quick Reference

```bash
# Get all books
GET http://localhost:5000/api/books

# Get book by ID (replace 1 with actual ID)
GET http://localhost:5000/api/books/1

# Create book
POST http://localhost:5000/api/books
Content-Type: application/json
{
  "title": "Book Title",
  "author": "Author Name",
  "isbn": "978-3-16-148410-0",
  "publicationDate": "2023-01-15"
}

# Update book
PUT http://localhost:5000/api/books/1
Content-Type: application/json
{
  "title": "Updated Title",
  "author": "Updated Author",
  "isbn": "978-3-16-148410-0",
  "publicationDate": "2023-01-15"
}

# Delete book
DELETE http://localhost:5000/api/books/1
```

## 🛠️ Database Setup

### 1. Update Connection String
**File:** `Backend/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=BookManagementDb;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### 2. Create Database
```bash
cd Backend

# For first migration (if needed)
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

### 3. Verify Database
- Open SQL Server Management Studio
- Connect to your server
- Verify `BookManagementDb` exists
- Check `Book` table with columns: Id, Title, Author, ISBN, PublicationDate, CreatedAt, UpdatedAt

## 📁 Key Files to Modify

### For Database Connection
- **Backend/appsettings.json** - Connection string

### For API URL (if different port)
- **frontend/src/app/services/book.service.ts** - Line with `apiUrl`

### For Styling
- **frontend/src/styles.scss** - Global styles
- **frontend/src/app/components/*/**.scss - Component styles

### For Backend Logic
- **Backend/Services/BookService.cs** - Business logic
- **Backend/Controllers/BooksController.cs** - API endpoints

## 🧪 Testing the Application

1. **Start both servers** (see above)
2. **Open** `http://localhost:4200` in browser
3. **Click** "+ Add Book"
4. **Fill** the form:
   - Title: "The Hobbit"
   - Author: "J.R.R. Tolkien"
   - ISBN: "978-0547928227"
   - Date: "1937-09-21"
5. **Click** "➕ Add Book"
6. **See** success message and book in list
7. **Test** Edit and Delete functions

## 🔧 Common Commands

### Backend Commands
```bash
# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run

# Run tests
dotnet test

# Create migration
dotnet ef migrations add MigrationName

# Apply migration
dotnet ef database update

# Publish for production
dotnet publish -c Release -o ./publish
```

### Frontend Commands
```bash
# Install dependencies
npm install

# Start development server
npm start

# Build for production
npm run build:prod

# Run tests
npm test

# Run linting
npm run lint
```

## 🐛 Troubleshooting Quick Fixes

### Port Already in Use
```bash
# Backend on different port
dotnet run --urls="http://localhost:5002"

# Frontend on different port
ng serve --port 4300
```

### Clear Cache and Reinstall
```bash
# Backend
rm -r bin obj
dotnet restore

# Frontend
rm -r node_modules package-lock.json
npm install
```

### Database Issues
```bash
# Reset database (warning: deletes data!)
dotnet ef database drop
dotnet ef database update
```

### CORS Errors
- Ensure backend is running
- Check API URL in book.service.ts
- Verify CORS policy in Program.cs includes frontend URL

## 📊 Project Structure at a Glance

```
Enhancer/
├── Backend/
│   ├── Controllers/     → API endpoints (BooksController.cs)
│   ├── Services/        → Business logic (BookService.cs)
│   ├── Repositories/    → Data access (BookRepository.cs)
│   ├── Models/          → Entities (Book.cs)
│   ├── Data/            → DbContext (ApplicationDbContext.cs)
│   ├── Program.cs       → Configuration
│   └── appsettings.json → Settings & connection string
│
└── frontend/
    └── src/
        ├── app/
        │   ├── components/     → UI components
        │   ├── services/       → API service (BookService)
        │   ├── models/         → Interfaces (book.model.ts)
        │   ├── app.module.ts   → Root module
        │   └── app-routing.module.ts → Routes
        ├── main.ts             → Entry point
        ├── styles.scss         → Global styles
        └── index.html          → HTML template
```

## 🎨 Component Routes

```
/ (Book List)
├── Display all books
├── Edit book button → /edit-book/:id
└── Delete book button

/add-book (Add Book Form)
├── Form with validation
└── Submit → saves and returns to /

/edit-book/:id (Edit Book Form)
├── Pre-filled form
└── Submit → saves and returns to /
```

## ✅ Pre-Deployment Checklist

- [ ] Backend connection string updated
- [ ] Database created and migrations applied
- [ ] Frontend API URL configured
- [ ] Both servers start without errors
- [ ] Can add a book successfully
- [ ] Can edit a book successfully
- [ ] Can delete a book successfully
- [ ] Form validation works
- [ ] Success/error messages display
- [ ] Responsive design tested on mobile

## 📚 Documentation Files

| File | Purpose |
|------|---------|
| [README.md](../README.md) | Project overview |
| [SETUP_GUIDE.md](../SETUP_GUIDE.md) | Detailed setup instructions |
| [Backend/README.md](../Backend/README.md) | Backend documentation |
| [frontend/README.md](../frontend/README.md) | Frontend documentation |
| [PROJECT_CHECKLIST.md](../PROJECT_CHECKLIST.md) | Completion checklist |
| [QUICK_REFERENCE.md](./QUICK_REFERENCE.md) | This file |

## 🔐 Security Notes

- ✅ Enable HTTPS in production
- ✅ Sanitize user inputs (done via validation)
- ✅ Use environment variables for sensitive data
- ✅ Implement authentication when needed
- ✅ Add authorization for protected endpoints
- ✅ Use CORS judiciously

## 📈 Future Enhancements

- [ ] User authentication & authorization
- [ ] Search functionality
- [ ] Advanced filtering and sorting
- [ ] Book categories/genres
- [ ] Rating system
- [ ] Export to CSV/PDF
- [ ] Dark mode
- [ ] Mobile app version
- [ ] Unit and integration tests
- [ ] CI/CD pipeline

---

**Last Updated:** March 2024  
**Status:** ✅ Production Ready
