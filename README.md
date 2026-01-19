# Library Management System API

A RESTful API for managing library books with JWT-based authentication, built with ASP.NET Core 6 Web API and Entity Framework Core with **PostgreSQL**.

## Features

- ? Full CRUD operations for books
- ? JWT-based authentication and authorization
- ? User registration and login
- ? Search functionality (filter by title or author)
- ? Pagination support
- ? Swagger/OpenAPI documentation
- ? Global exception handling
- ? Database seeding with sample data
- ? Clean architecture with layered design
- ? **PostgreSQL database**

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [PostgreSQL](https://www.postgresql.org/download/) (version 12 or higher)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd LibraryManagement
```

### 2. Configure Database Connection

Update the connection string in `appsettings.json`:

**PostgreSQL (Default):**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=your_password"
}
```

**Connection String Parameters:**
- **Server**: PostgreSQL server host (localhost for local development)
- **Port**: PostgreSQL port (default is 5432)
- **Database**: Database name
- **User Id**: PostgreSQL username
- **Password**: PostgreSQL password

### 3. Restore NuGet Packages

```bash
dotnet restore
```

### 4. Apply Database Migrations

```bash
dotnet dotnet-ef database update
```

This will:
- Create the PostgreSQL database
- Create the Books and Users tables
- Seed 5 sample books

### 5. Run the Application

```bash
dotnet run
```

The API will start at `https://localhost:7XXX` (check console output for exact port).

### 6. Access Swagger UI

Open your browser and navigate to:
```
https://localhost:7XXX
```

Swagger UI will be displayed at the root URL, allowing you to test all endpoints.

## API Endpoints

### Authentication

| Method | Endpoint | Description | Authentication |
|--------|----------|-------------|----------------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login and receive JWT token | No |

### Books (All require authentication)

| Method | Endpoint | Description | Authentication |
|--------|----------|-------------|----------------|
| GET | `/api/books` | Get all books (supports search & pagination) | Yes |
| GET | `/api/books/{id}` | Get a specific book by ID | Yes |
| POST | `/api/books` | Add a new book | Yes |
| PUT | `/api/books/{id}` | Update a book's details | Yes |
| DELETE | `/api/books/{id}` | Delete a book | Yes |

### Query Parameters

**Search:**
```
GET /api/books?search=Clean Code
```

**Pagination:**
```
GET /api/books?pageNumber=1&pageSize=10
```

**Combined:**
```
GET /api/books?search=Martin&pageNumber=1&pageSize=5
```

## Testing the API

### 1. Register a User

**Request:**
```json
POST /api/auth/register
Content-Type: application/json

{
  "username": "testuser",
  "email": "test@example.com",
  "password": "Test@1234"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "testuser",
  "email": "test@example.com"
}
```

### 2. Login

**Request:**
```json
POST /api/auth/login
Content-Type: application/json

{
  "username": "testuser",
  "password": "Test@1234"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "testuser",
  "email": "test@example.com"
}
```

### 3. Use JWT Token

Copy the token from the login/register response and use it in the Authorization header:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**In Swagger UI:**
1. Click the "Authorize" button at the top
2. Enter: `Bearer <your-token-here>`
3. Click "Authorize"

### 4. Create a Book

**Request:**
```json
POST /api/books
Authorization: Bearer <your-token>
Content-Type: application/json

{
  "title": "C# in Depth",
  "author": "Jon Skeet",
  "isbn": "978-1617294532",
  "publishedDate": "2019-03-30"
}
```

### 5. Get All Books

**Request:**
```
GET /api/books
Authorization: Bearer <your-token>
```

### 6. Update a Book

**Request:**
```json
PUT /api/books/1
Authorization: Bearer <your-token>
Content-Type: application/json

{
  "title": "Clean Code - Updated",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "publishedDate": "2008-08-01"
}
```

### 7. Delete a Book

**Request:**
```
DELETE /api/books/1
Authorization: Bearer <your-token>
```

## Project Structure

```
LibraryManagement/
??? Controllers/          # API controllers
?   ??? AuthController.cs
?   ??? BooksController.cs
??? Models/              # Domain entities
?   ??? Book.cs
?   ??? User.cs
??? DTOs/                # Data Transfer Objects
?   ??? AuthDto.cs
?   ??? BookDto.cs
?   ??? PaginatedResponse.cs
??? Data/                # Database context and seeding
?   ??? LibraryContext.cs
?   ??? DbSeeder.cs
??? Repositories/        # Data access layer
?   ??? IBookRepository.cs
?   ??? BookRepository.cs
?   ??? IUserRepository.cs
?   ??? UserRepository.cs
??? Services/            # Business logic layer
?   ??? IBookService.cs
?   ??? BookService.cs
?   ??? IAuthService.cs
?   ??? AuthService.cs
??? Helpers/             # Utility classes
?   ??? PasswordHasher.cs
?   ??? IJwtTokenGenerator.cs
?   ??? JwtTokenGenerator.cs
??? Middleware/          # Custom middleware
?   ??? ExceptionMiddleware.cs
??? Program.cs           # Application entry point
??? appsettings.json     # Configuration
```

## Technologies Used

- **ASP.NET Core 6** - Web API framework
- **Entity Framework Core 6** - ORM for database operations
- **PostgreSQL** - Database (via Npgsql)
- **JWT (JSON Web Tokens)** - Authentication
- **Swagger/OpenAPI** - API documentation
- **PBKDF2** - Password hashing

## Sample Data

The database is automatically seeded with 5 sample books on startup:

1. Clean Code - Robert C. Martin
2. The Pragmatic Programmer - Andrew Hunt
3. Design Patterns - Erich Gamma
4. Domain-Driven Design - Eric Evans
5. Refactoring - Martin Fowler

## Security Features

- ? JWT-based authentication
- ? Passwords hashed using PBKDF2 with random salt
- ? Protected endpoints require valid JWT token
- ? Token expiration (configurable, default 60 minutes)

## Error Handling

The API includes global exception handling that returns consistent error responses:

```json
{
  "statusCode": 500,
  "message": "Internal Server Error",
  "details": "Exception message"
}
```

## Configuration

### Database Connection (appsettings.json)

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=your_password"
}
```

### JWT Settings (appsettings.json)

```json
"JwtSettings": {
  "SecretKey": "YourSuperSecretKeyForJWTTokenGenerationAtLeast32Characters",
  "Issuer": "LibraryManagementAPI",
  "Audience": "LibraryManagementUsers",
  "ExpiryMinutes": 60
}
```

**Important:** Change the `SecretKey` in production!

## Development

### PostgreSQL Setup

1. **Install PostgreSQL** from https://www.postgresql.org/download/
2. **Create a database** (optional - migrations will create it):
   ```sql
   CREATE DATABASE "LibraryManagementDB";
   ```
3. **Update connection string** in appsettings.json with your credentials

### Adding Migrations

```bash
dotnet dotnet-ef migrations add MigrationName
dotnet dotnet-ef database update
```

### Removing Last Migration

```bash
dotnet dotnet-ef migrations remove
```

### Reset Database

```bash
dotnet dotnet-ef database drop --force
dotnet dotnet-ef database update
```

## Building the Solution

```bash
dotnet build
```

## Running Tests (if applicable)

```bash
dotnet test
```

## PostgreSQL-Specific Notes

### Differences from SQL Server
- PostgreSQL uses **case-sensitive** table and column names by default (quoted identifiers)
- Connection string format is different
- Auto-increment uses `SERIAL` or `IDENTITY` columns
- Some SQL syntax differences (handled by EF Core)

### pgAdmin
You can use [pgAdmin](https://www.pgadmin.org/) to manage your PostgreSQL database visually.

### Connection Issues
If you encounter connection issues:
1. Ensure PostgreSQL service is running
2. Check firewall settings (port 5432)
3. Verify username and password
4. Check `pg_hba.conf` for authentication settings

## Architecture

This project follows clean architecture principles with clear separation of concerns:

- **Controllers**: Handle HTTP requests and responses
- **Services**: Contain business logic
- **Repositories**: Manage data access
- **Models**: Define domain entities
- **DTOs**: Define API contracts
- **Middleware**: Handle cross-cutting concerns (exception handling)
- **Helpers**: Provide utility functions (password hashing, JWT generation)

## Best Practices Implemented

- ? Dependency Injection
- ? Repository Pattern
- ? Service Layer Pattern
- ? DTO Pattern
- ? Exception Handling Middleware
- ? Async/Await for database operations
- ? Proper HTTP status codes
- ? Code comments for business logic
- ? SOLID principles

## License

This project is created as a recruitment exercise.

## Contact

For questions or issues, please contact the development team.
