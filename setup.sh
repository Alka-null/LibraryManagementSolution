#!/bin/bash

# Library Management System - Setup Script (PostgreSQL)
# This script will set up the PostgreSQL database and run the application

echo "========================================"
echo "Library Management System - Setup"
echo "PostgreSQL Database"
echo "========================================"
echo ""

# Check if .NET 6 SDK is installed
echo "Checking .NET 6 SDK..."
if command -v dotnet &> /dev/null
then
    dotnetVersion=$(dotnet --version)
    echo "? .NET SDK found: $dotnetVersion"
else
    echo "? .NET SDK not found. Please install .NET 6 SDK."
    exit 1
fi

echo ""

# Check if PostgreSQL is accessible
echo "Checking PostgreSQL connection..."
if command -v psql &> /dev/null
then
    export PGPASSWORD="alkanol123"
    if psql -U postgres -h localhost -p 5432 -c "SELECT version();" &> /dev/null
    then
        echo "? PostgreSQL is accessible"
    else
        echo "? Warning: Could not connect to PostgreSQL"
        echo "  Please ensure PostgreSQL is running and credentials in appsettings.json are correct"
    fi
else
    echo "? Warning: psql command not found"
    echo "  Please ensure PostgreSQL is installed and running"
fi

echo ""

# Restore NuGet packages
echo "Restoring NuGet packages..."
if dotnet restore; then
    echo "? Packages restored successfully"
else
    echo "? Failed to restore packages"
    exit 1
fi

echo ""

# Build the project
echo "Building the project..."
if dotnet build; then
    echo "? Build successful"
else
    echo "? Build failed"
    exit 1
fi

echo ""

# Update database
echo "Updating PostgreSQL database..."
if dotnet dotnet-ef database update; then
    echo "? Database updated successfully"
    echo "? Sample books seeded"
else
    echo "? Failed to update database"
    echo ""
    echo "Troubleshooting steps:"
    echo "1. Ensure PostgreSQL is installed and running"
    echo "2. Verify connection string in appsettings.json"
    echo "3. Check PostgreSQL credentials (User Id and Password)"
    echo "4. Ensure PostgreSQL is listening on port 5432"
    echo ""
    echo "Connection string format:"
    echo '  "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=your_password"'
    exit 1
fi

echo ""
echo "========================================"
echo "Setup completed successfully!"
echo "========================================"
echo ""
echo "Database: PostgreSQL"
echo "Server: localhost:5432"
echo "Database Name: LibraryManagementDB"
echo ""
echo "To run the application:"
echo "  dotnet run"
echo ""
echo "Then open your browser to access Swagger UI"
echo ""
echo "Quick Test:"
echo "1. Register a user at POST /api/auth/register"
echo "2. Copy the token from response"
echo "3. Click 'Authorize' button in Swagger"
echo "4. Enter: Bearer <your-token>"
echo "5. Try GET /api/books to see sample books"
echo ""
echo "PostgreSQL Tools:"
echo "- pgAdmin: https://www.pgadmin.org/"
echo "- Command line: psql -U postgres -d LibraryManagementDB"
echo ""
echo "Happy coding! ????"
