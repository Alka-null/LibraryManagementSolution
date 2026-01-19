# Quick Start Guide

This guide will help you get the Library Management System API up and running quickly with **PostgreSQL**.

## Prerequisites Checklist

- [ ] .NET 6 SDK installed
- [ ] PostgreSQL installed (version 12 or higher)
- [ ] Your favorite IDE (Visual Studio 2022 or VS Code)

## Step-by-Step Setup

### 1. Restore Packages

```bash
dotnet restore
```

### 2. Install PostgreSQL (if not already installed)

**Windows:**
- Download from https://www.postgresql.org/download/windows/
- Install with default settings
- Remember your postgres user password

**Linux (Ubuntu/Debian):**
```bash
sudo apt update
sudo apt install postgresql postgresql-contrib
sudo systemctl start postgresql
```

**macOS:**
```bash
brew install postgresql
brew services start postgresql
```

### 3. Update Database Connection String

Edit `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=YOUR_PASSWORD"
}
```

Replace `YOUR_PASSWORD` with your PostgreSQL password.

### 4. Apply Database Migrations

```bash
dotnet dotnet-ef database update
```

This will:
- Create the LibraryManagementDB database in PostgreSQL
- Create the Books and Users tables
- Seed 5 sample books

### 5. Run the Application

```bash
dotnet run
```

### 6. Access Swagger UI

Open your browser and go to:
```
https://localhost:7XXX
```
(Replace XXX with the port shown in console)

## Quick Test Flow

### Test 1: Register a User

1. In Swagger, expand `POST /api/auth/register`
2. Click "Try it out"
3. Use this request body:
```json
{
  "username": "admin",
  "email": "admin@library.com",
  "password": "Admin@123"
}
```
4. Click "Execute"
5. Copy the `token` from the response

### Test 2: Authorize

1. Click the "Authorize" button at the top of Swagger UI
2. Enter: `Bearer YOUR_TOKEN_HERE` (paste the token you copied)
3. Click "Authorize"

### Test 3: Get All Books

1. Expand `GET /api/books`
2. Click "Try it out"
3. Click "Execute"
4. You should see 5 sample books

### Test 4: Create a Book

1. Expand `POST /api/books`
2. Click "Try it out"
3. Use this request body:
```json
{
  "title": "Test Book",
  "author": "Test Author",
  "isbn": "978-1234567890",
  "publishedDate": "2024-01-01"
}
```
4. Click "Execute"
5. You should get a 201 Created response

### Test 5: Search Books

1. Expand `GET /api/books`
2. Click "Try it out"
3. Enter "Clean" in the search field
4. Click "Execute"
5. You should see books matching "Clean"

### Test 6: Pagination

1. Expand `GET /api/books`
2. Click "Try it out"
3. Enter:
   - pageNumber: 1
   - pageSize: 2
4. Click "Execute"
5. You should see only 2 books with pagination metadata

## Common Commands

### Reset Database
```bash
dotnet dotnet-ef database drop --force
dotnet dotnet-ef database update
```

### Add New Migration
```bash
dotnet dotnet-ef migrations add MigrationName
```

### View All Migrations
```bash
dotnet dotnet-ef migrations list
```

## PostgreSQL-Specific Commands

### Connect to PostgreSQL
```bash
psql -U postgres
```

### List Databases
```sql
\l
```

### Connect to Database
```sql
\c LibraryManagementDB
```

### List Tables
```sql
\dt
```

### View Books Table
```sql
SELECT * FROM "Books";
```

### View Users Table
```sql
SELECT * FROM "Users";
```

## Troubleshooting

### Issue: "Cannot connect to database"
**Solution 1:** Make sure PostgreSQL service is running
```bash
# Windows
# Check services or run: pg_ctl status

# Linux
sudo systemctl status postgresql

# macOS
brew services list
```

**Solution 2:** Check connection string in appsettings.json
- Verify server (localhost)
- Verify port (5432)
- Verify username (postgres)
- Verify password

### Issue: "Password authentication failed"
**Solution:** 
- On Windows: Use password set during PostgreSQL installation
- On Linux: Reset password:
```bash
sudo -u postgres psql
ALTER USER postgres PASSWORD 'new_password';
```

### Issue: "Database does not exist"
**Solution:** Let migrations create it, or create manually:
```sql
CREATE DATABASE "LibraryManagementDB";
```

### Issue: "JWT SecretKey not configured"
**Solution:** Check that `appsettings.json` has the JwtSettings section configured.

### Issue: "dotnet-ef command not found"
**Solution:** Run:
```bash
dotnet tool restore
```

### Issue: PostgreSQL not accepting connections
**Solution:** Check `pg_hba.conf` file and ensure it allows local connections:
```
# IPv4 local connections:
host    all             all             127.0.0.1/32            md5
```

## Default Sample Books

After seeding, you'll have these books:

1. **Clean Code** by Robert C. Martin (ISBN: 978-0132350884)
2. **The Pragmatic Programmer** by Andrew Hunt (ISBN: 978-0135957059)
3. **Design Patterns** by Erich Gamma (ISBN: 978-0201633610)
4. **Domain-Driven Design** by Eric Evans (ISBN: 978-0321125215)
5. **Refactoring** by Martin Fowler (ISBN: 978-0134757599)

## API Endpoints Summary

| Endpoint | Method | Auth Required | Description |
|----------|--------|---------------|-------------|
| /api/auth/register | POST | No | Register new user |
| /api/auth/login | POST | No | Login and get token |
| /api/books | GET | Yes | Get all books (search & pagination) |
| /api/books/{id} | GET | Yes | Get book by ID |
| /api/books | POST | Yes | Create new book |
| /api/books/{id} | PUT | Yes | Update book |
| /api/books/{id} | DELETE | Yes | Delete book |

## PostgreSQL Tools

### pgAdmin 4
Visual database management tool:
- Download: https://www.pgadmin.org/
- Connect to localhost:5432
- Browse tables, run queries

### VS Code Extension
Install "PostgreSQL" extension for VS Code to manage database directly in IDE.

### Command Line (psql)
```bash
# Connect
psql -U postgres -d LibraryManagementDB

# Useful commands
\dt              # List tables
\d "Books"       # Describe Books table
\q               # Quit
```

## Next Steps

- [ ] Test all endpoints in Swagger
- [ ] Try different search queries
- [ ] Test pagination with different page sizes
- [ ] Create multiple users
- [ ] Try updating and deleting books
- [ ] Explore error handling by testing invalid inputs
- [ ] Use pgAdmin to view database structure
- [ ] Check data in PostgreSQL directly

## Production Considerations

Before deploying to production:

1. **Change JWT Secret Key** in `appsettings.json`
2. **Use environment variables** for sensitive data
3. **Update connection string** to production PostgreSQL database
4. **Enable SSL** for PostgreSQL connections (add `SSL Mode=Require` to connection string)
5. **Set up connection pooling** (already enabled by default in Npgsql)
6. **Add rate limiting** to prevent abuse
7. **Set up logging** (Application Insights, Serilog, etc.)
8. **Add input validation attributes** to DTOs
9. **Implement refresh tokens** for better security
10. **Set up CI/CD pipeline**

## PostgreSQL Production Connection String

For production with SSL:
```json
"DefaultConnection": "Server=your-server.com;Port=5432;Database=LibraryManagementDB;User Id=app_user;Password=secure_password;SSL Mode=Require;Trust Server Certificate=true"
```

## Support

For issues or questions:
- Check the main README.md
- Review the code comments in the source files
- Examine the Swagger documentation
- Check PostgreSQL logs: `pg_log` directory

Happy coding with PostgreSQL! ????
