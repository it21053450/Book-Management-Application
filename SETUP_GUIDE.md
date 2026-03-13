# Complete Setup Guide - Book Management Application

This guide provides step-by-step instructions to set up and run the entire Book Management Application on your local machine.

## 📋 Prerequisites

Before you start, ensure you have the following installed:

1. **SQL Server 2019 or later**
   - Download: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Or use SQL Server Express (free version)

2. **.NET 8 SDK**
   - Download: https://dotnet.microsoft.com/en-us/download/dotnet/8.0
   - Verify: Open command prompt and run `dotnet --version`

3. **Node.js 18+ and npm 9+**
   - Download: https://nodejs.org/
   - Verify: Open command prompt and run `node --version` and `npm --version`

4. **Angular CLI 17+**
   - Install globally: `npm install -g @angular/cli@17`
   - Verify: `ng version`

5. **Git** (Optional but recommended)
   - Download: https://git-scm.com/

6. **Code Editor**
   - VS Code: https://code.visualstudio.com/
   - Visual Studio 2022: https://visualstudio.microsoft.com/

## 🗂️ Project Structure Verification

Before starting, verify your project has the following structure:

```
Enhancer/
├── Backend/
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   ├── Repositories/
│   ├── Services/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── BookManagementAPI.csproj
│   └── README.md
├── frontend/
│   ├── src/
│   │   ├── app/
│   │   ├── environments/
│   │   ├── main.ts
│   │   └── styles.scss
│   ├── package.json
│   ├── angular.json
│   └── README.md
└── README.md
```

## 🔧 Backend Setup (ASP.NET Core)

### Step 1: Open Backend Project

```bash
# Navigate to the Backend folder
cd Backend
```

### Step 2: Start SQL Server

Ensure SQL Server is running:
- Windows: Use SQL Server Configuration Manager or Services
- Docker: `docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2019-latest`

### Step 3: Update Database Connection String

Edit `Backend/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BookManagementDb;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

**Connection String Options:**

**For Windows Authentication (Local):**
```
Server=localhost;Database=BookManagementDb;Trusted_Connection=true;TrustServerCertificate=true;
```

**For SQL Server with Username/Password:**
```
Server=localhost;Database=BookManagementDb;User Id=sa;Password=YourPassword123;TrustServerCertificate=true;
```

**For Named Instance:**
```
Server=.\SQLEXPRESS;Database=BookManagementDb;Trusted_Connection=true;TrustServerCertificate=true;
```

### Step 4: Restore Dependencies

```bash
dotnet restore
```

This will download and install all required NuGet packages.

### Step 5: Create Database and Apply Migrations

**Option A: Using Entity Framework Migrations (Recommended)**

```bash
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update
```

**Option B: Using EnsureCreated() (Simpler, for development)**

The database will be created automatically when you run the application (set in `Program.cs`).

### Step 6: Run the Backend Server

```bash
dotnet run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

The API is now running!

**To test the API:**
- Open browser: `https://localhost:5001/swagger`
- You should see Swagger UI with all API endpoints documented

### Backend URLs
- **API Base:** `http://localhost:5000/api`
- **Swagger Docs:** `https://localhost:5001/swagger`

## 🎨 Frontend Setup (Angular)

### Step 1: Open Terminal in Frontend Directory

```bash
# Navigate to frontend folder
cd frontend
```

### Step 2: Install Dependencies

```bash
npm install
```

This will install all npm packages listed in `package.json`. This may take a few minutes.

### Step 3: Verify API URL Configuration

Check `src/app/services/book.service.ts`:

```typescript
private apiUrl = 'http://localhost:5000/api/books';
```

Make sure this URL matches your backend server address.

### Step 4: Start Development Server

```bash
npm start
```

Or use:

```bash
ng serve --open
```

The `--open` flag automatically opens the browser.

**Expected Output:**
```
Application bundle generated successfully.
✔ Compiled successfully.
✔ Build at: 2024-03-12T10:30:00.000Z - Hash: abc123def456
Local:   http://localhost:4200/
```

### Step 5: Access the Application

Open your browser and navigate to:
```
http://localhost:4200
```

You should see the "📚 Book Library" page with the option to add books.

## ✅ Verification Checklist

After setup, verify everything is working:

### Backend Verification
- [ ] Backend server is running on `http://localhost:5000`
- [ ] Swagger documentation is accessible at `https://localhost:5001/swagger`
- [ ] Database `BookManagementDb` is created in SQL Server
- [ ] No console errors in backend terminal

### Frontend Verification
- [ ] Frontend is running on `http://localhost:4200`
- [ ] Page loads without console errors
- [ ] Navigation header displays "📚 Book Manager Pro"
- [ ] "Library" and "+ Add Book" links are visible

### Integration Verification
1. Click "+ Add Book" link
2. Fill in the form:
   - Title: "Test Book"
   - Author: "Test Author"
   - ISBN: "978-3-16-148410-0"
   - Publication Date: "2023-01-15"
3. Click "➕ Add Book" button
4. You should see a success message
5. Book should appear in the library list

## 🐛 Troubleshooting

### Issue: Backend won't start
**Solution:**
- Verify .NET 8 SDK is installed: `dotnet --version`
- Check if port 5000 is already in use
- Ensure all NuGet packages are restored: `dotnet restore`

### Issue: Database connection error
**Solution:**
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database user has proper permissions
- Try connecting with SQL Server Management Studio first

### Issue: Frontend won't start
**Solution:**
- Verify Node.js and npm are installed: `node --version` and `npm --version`
- Delete `node_modules` folder and run `npm install` again
- Check if port 4200 is already in use

### Issue: CORS errors in browser
**Solution:**
- Verify backend is running and accessible
- Check CORS policy in `Backend/Program.cs`
- Ensure API URL in `book.service.ts` is correct

### Issue: Can't connect to database
**Solution:**
- Use SQL Server Management Studio to verify connection
- Check Windows Firewall settings
- Restart SQL Server service

### Issue: Port already in use
**For Backend:**
```bash
# Change port in Program.cs or use:
dotnet run --urls="http://localhost:5001"
```

**For Frontend:**
```bash
ng serve --port 4300
```

## 📁 Important Files

### Backend
- `Program.cs` - Application configuration and dependency injection
- `appsettings.json` - Database connection string and settings
- `Controllers/BooksController.cs` - API endpoints
- `Data/ApplicationDbContext.cs` - Database configuration
- `Models/Book.cs` - Data model

### Frontend
- `src/main.ts` - Application entry point
- `src/app/app.module.ts` - Root module configuration
- `src/app/services/book.service.ts` - API communication
- `src/app/components/book-list/` - List view component
- `src/app/components/book-form/` - Add/Edit form component

## 🔄 Workflow: Adding a New Book

1. Start both servers (backend and frontend)
2. Navigate to `http://localhost:4200`
3. Click "+ Add Book"
4. Fill in the form with book details
5. Click "➕ Add Book"
6. Check success message
7. New book appears in the library list

## 🔄 Workflow: Editing a Book

1. In the library, click "✏️ Edit" next to a book
2. Modify the book details
3. Click "💾 Update Book"
4. Check success message
5. Return to library list

## 🔄 Workflow: Deleting a Book

1. In the library, click "🗑️ Delete" next to a book
2. Confirm deletion in the popup
3. Book is removed from the database
4. Check success message
5. Book no longer appears in the list

## 💾 Database Backup

To backup your database:

**Using SQL Server Management Studio:**
1. Right-click on `BookManagementDb`
2. Select "Tasks" > "Back Up..."
3. Choose backup location
4. Click "OK"

## 🚀 Production Deployment

### Backend Deployment (Azure, AWS, etc.)
```bash
dotnet publish -c Release -o ./publish
```

### Frontend Deployment (Netlify, Vercel, etc.)
```bash
npm run build:prod
```

Upload the `dist/book-management-app` folder to your hosting.

## 📞 Getting Help

If you encounter issues:

1. Check the error messages in the console
2. Review the README files in Backend and frontend folders
3. Verify all prerequisites are installed
4. Check that both servers are running
5. Ensure API URL configuration is correct

## 🎓 Learning Resources

- [ASP.NET Core Official Docs](https://learn.microsoft.com/en-us/aspnet/core/)
- [Angular Official Docs](https://angular.io/docs)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
- [SQL Server Documentation](https://learn.microsoft.com/en-us/sql/sql-server/)

## ✨ Next Steps

After successful setup:

1. Explore the application UI
2. Test all CRUD operations
3. Review the code structure
4. Add more features (search, filters, etc.)
5. Deploy to production
6. Add tests for critical features

---

**Congratulations! Your Book Management Application is ready to use! 🎉**

For questions or issues, refer to the respective README files in Backend and frontend folders.
