# Library Management System - Setup Script (PostgreSQL)
# This script will set up the PostgreSQL database and run the application

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Library Management System - Setup" -ForegroundColor Cyan
Write-Host "PostgreSQL Database" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if .NET 6 SDK is installed
Write-Host "Checking .NET 6 SDK..." -ForegroundColor Yellow
$dotnetVersion = dotnet --version
if ($LASTEXITCODE -eq 0) {
    Write-Host "? .NET SDK found: $dotnetVersion" -ForegroundColor Green
} else {
    Write-Host "? .NET SDK not found. Please install .NET 6 SDK." -ForegroundColor Red
    exit 1
}

Write-Host ""

# Check if PostgreSQL is accessible
Write-Host "Checking PostgreSQL connection..." -ForegroundColor Yellow
try {
    $env:PGPASSWORD = "alkanol123"
    $result = psql -U postgres -h localhost -p 5432 -c "SELECT version();" 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "? PostgreSQL is accessible" -ForegroundColor Green
    } else {
        Write-Host "? Warning: Could not connect to PostgreSQL" -ForegroundColor Yellow
        Write-Host "  Please ensure PostgreSQL is running and credentials in appsettings.json are correct" -ForegroundColor Yellow
    }
} catch {
    Write-Host "? Warning: PostgreSQL check skipped" -ForegroundColor Yellow
    Write-Host "  Please ensure PostgreSQL is installed and running" -ForegroundColor Yellow
}

Write-Host ""

# Restore NuGet packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Packages restored successfully" -ForegroundColor Green
} else {
    Write-Host "? Failed to restore packages" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Build the project
Write-Host "Building the project..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Build successful" -ForegroundColor Green
} else {
    Write-Host "? Build failed" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Update database
Write-Host "Updating PostgreSQL database..." -ForegroundColor Yellow
dotnet dotnet-ef database update
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Database updated successfully" -ForegroundColor Green
    Write-Host "? Sample books seeded" -ForegroundColor Green
} else {
    Write-Host "? Failed to update database" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting steps:" -ForegroundColor Yellow
    Write-Host "1. Ensure PostgreSQL is installed and running" -ForegroundColor White
    Write-Host "2. Verify connection string in appsettings.json" -ForegroundColor White
    Write-Host "3. Check PostgreSQL credentials (User Id and Password)" -ForegroundColor White
    Write-Host "4. Ensure PostgreSQL is listening on port 5432" -ForegroundColor White
    Write-Host ""
    Write-Host "Connection string format:" -ForegroundColor Yellow
    Write-Host '  "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=your_password"' -ForegroundColor White
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Setup completed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Database: PostgreSQL" -ForegroundColor Cyan
Write-Host "Server: localhost:5432" -ForegroundColor Cyan
Write-Host "Database Name: LibraryManagementDB" -ForegroundColor Cyan
Write-Host ""
Write-Host "To run the application:" -ForegroundColor Yellow
Write-Host "  dotnet run" -ForegroundColor White
Write-Host ""
Write-Host "Then open your browser to access Swagger UI" -ForegroundColor Yellow
Write-Host ""
Write-Host "Quick Test:" -ForegroundColor Yellow
Write-Host "1. Register a user at POST /api/auth/register" -ForegroundColor White
Write-Host "2. Copy the token from response" -ForegroundColor White
Write-Host "3. Click 'Authorize' button in Swagger" -ForegroundColor White
Write-Host "4. Enter: Bearer <your-token>" -ForegroundColor White
Write-Host "5. Try GET /api/books to see sample books" -ForegroundColor White
Write-Host ""
Write-Host "PostgreSQL Tools:" -ForegroundColor Yellow
Write-Host "- pgAdmin: https://www.pgadmin.org/" -ForegroundColor White
Write-Host "- Command line: psql -U postgres -d LibraryManagementDB" -ForegroundColor White
Write-Host ""
Write-Host "Happy coding! ????" -ForegroundColor Cyan
