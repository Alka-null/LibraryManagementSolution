# PostgreSQL Configuration Guide

## Overview

This Library Management System uses **PostgreSQL** as the database. This guide helps you set up and configure PostgreSQL for the application.

## PostgreSQL Installation

### Windows

1. **Download PostgreSQL**
   - Visit: https://www.postgresql.org/download/windows/
   - Download the installer (version 12 or higher recommended)

2. **Run the Installer**
   - Accept default installation directory
   - Set port: **5432** (default)
   - Set superuser password (remember this!)
   - Accept default locale

3. **Verify Installation**
   ```cmd
   psql --version
   ```

### Linux (Ubuntu/Debian)

```bash
# Update package list
sudo apt update

# Install PostgreSQL
sudo apt install postgresql postgresql-contrib

# Start PostgreSQL service
sudo systemctl start postgresql
sudo systemctl enable postgresql

# Verify installation
psql --version

# Set password for postgres user
sudo -u postgres psql
ALTER USER postgres PASSWORD 'your_password';
\q
```

### macOS

```bash
# Install via Homebrew
brew install postgresql

# Start PostgreSQL service
brew services start postgresql

# Verify installation
psql --version

# Create postgres user if needed
createuser -s postgres
```

## Database Setup

### Option 1: Let Migrations Create Database (Recommended)

The application will automatically create the database when you run migrations.

1. Update `appsettings.json` with your credentials
2. Run: `dotnet dotnet-ef database update`
3. Done! Database created with all tables and seed data.

### Option 2: Manual Database Creation

```bash
# Connect to PostgreSQL
psql -U postgres

# Create database
CREATE DATABASE "LibraryManagementDB";

# Grant permissions (if using different user)
GRANT ALL PRIVILEGES ON DATABASE "LibraryManagementDB" TO your_user;

# Exit
\q
```

## Connection String Configuration

### Basic Connection String

In `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=your_password"
}
```

### Parameters Explained

| Parameter | Description | Example |
|-----------|-------------|---------|
| Server | PostgreSQL server hostname | localhost, 192.168.1.100, db.example.com |
| Port | PostgreSQL port number | 5432 (default) |
| Database | Database name | LibraryManagementDB |
| User Id | PostgreSQL username | postgres, app_user |
| Password | User password | your_password |

### Advanced Connection String Options

```json
"DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=password;Pooling=true;Minimum Pool Size=0;Maximum Pool Size=100;Connection Idle Lifetime=300;SSL Mode=Prefer;Trust Server Certificate=true"
```

**Advanced Parameters:**

| Parameter | Description | Default | Recommended |
|-----------|-------------|---------|-------------|
| Pooling | Enable connection pooling | true | true |
| Minimum Pool Size | Min connections in pool | 0 | 0-5 |
| Maximum Pool Size | Max connections in pool | 100 | 100 |
| Connection Idle Lifetime | Seconds before idle connection closes | 300 | 300 |
| SSL Mode | SSL encryption mode | Prefer | Require (production) |
| Trust Server Certificate | Trust self-signed certs | false | true (dev only) |
| Timeout | Connection timeout in seconds | 15 | 30 |
| Command Timeout | Command execution timeout | 30 | 60 |

### SSL Connection (Production)

```json
"DefaultConnection": "Server=your-server.com;Port=5432;Database=LibraryManagementDB;User Id=app_user;Password=secure_password;SSL Mode=Require;Trust Server Certificate=false"
```

## PostgreSQL Configuration File (postgresql.conf)

### Finding the Configuration File

```bash
# Linux
/etc/postgresql/{version}/main/postgresql.conf

# Windows
C:\Program Files\PostgreSQL\{version}\data\postgresql.conf

# macOS (Homebrew)
/usr/local/var/postgres/postgresql.conf
```

### Important Settings for Development

```conf
# Connection Settings
listen_addresses = 'localhost'          # Listen on localhost only
port = 5432                             # Default port
max_connections = 100                   # Maximum concurrent connections

# Memory Settings (adjust based on your RAM)
shared_buffers = 256MB                  # 25% of RAM (for dedicated server)
effective_cache_size = 1GB              # 50% of RAM
work_mem = 4MB                          # Memory for sorts
maintenance_work_mem = 64MB             # Memory for maintenance tasks

# Query Tuning
random_page_cost = 1.1                  # For SSDs (default 4.0 for HDD)

# Logging
log_destination = 'stderr'
logging_collector = on
log_directory = 'pg_log'
log_filename = 'postgresql-%Y-%m-%d.log'
log_statement = 'all'                   # Log all SQL (dev only)
```

## Client Authentication (pg_hba.conf)

### Location

```bash
# Linux
/etc/postgresql/{version}/main/pg_hba.conf

# Windows
C:\Program Files\PostgreSQL\{version}\data\pg_hba.conf

# macOS (Homebrew)
/usr/local/var/postgres/pg_hba.conf
```

### Development Configuration

Add these lines to allow local connections:

```conf
# TYPE  DATABASE        USER            ADDRESS                 METHOD

# IPv4 local connections:
host    all             all             127.0.0.1/32            md5

# IPv6 local connections:
host    all             all             ::1/128                 md5

# Local socket connections:
local   all             all                                     md5
```

### After Editing pg_hba.conf

Restart PostgreSQL:

```bash
# Linux
sudo systemctl restart postgresql

# Windows (as Administrator)
net stop postgresql-x64-{version}
net start postgresql-x64-{version}

# macOS
brew services restart postgresql
```

## User Management

### Create Application User (Recommended for Production)

```sql
-- Connect as postgres
psql -U postgres

-- Create user
CREATE USER libraryapp WITH PASSWORD 'secure_password';

-- Create database
CREATE DATABASE "LibraryManagementDB" OWNER libraryapp;

-- Grant privileges
GRANT ALL PRIVILEGES ON DATABASE "LibraryManagementDB" TO libraryapp;

-- Connect to database
\c LibraryManagementDB

-- Grant schema privileges
GRANT ALL ON SCHEMA public TO libraryapp;
```

Update connection string:
```json
"DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=libraryapp;Password=secure_password"
```

## Database Schema

After running migrations, you'll have:

### Tables

```sql
-- Books table
CREATE TABLE "Books" (
    "Id" SERIAL PRIMARY KEY,
    "Title" VARCHAR(200) NOT NULL,
    "Author" VARCHAR(100) NOT NULL,
    "ISBN" VARCHAR(20) NOT NULL UNIQUE,
    "PublishedDate" TIMESTAMP NOT NULL
);

-- Users table
CREATE TABLE "Users" (
    "Id" SERIAL PRIMARY KEY,
    "Username" VARCHAR(50) NOT NULL UNIQUE,
    "Email" VARCHAR(100) NOT NULL UNIQUE,
    "PasswordHash" TEXT NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Indexes
CREATE UNIQUE INDEX "IX_Books_ISBN" ON "Books" ("ISBN");
CREATE UNIQUE INDEX "IX_Users_Username" ON "Users" ("Username");
CREATE UNIQUE INDEX "IX_Users_Email" ON "Users" ("Email");
```

## Useful PostgreSQL Commands

### Database Operations

```sql
-- List all databases
\l

-- Connect to database
\c LibraryManagementDB

-- List all tables
\dt

-- Describe table structure
\d "Books"
\d "Users"

-- View table data
SELECT * FROM "Books";
SELECT * FROM "Users";

-- Count records
SELECT COUNT(*) FROM "Books";

-- Drop database (careful!)
DROP DATABASE "LibraryManagementDB";
```

### User Operations

```sql
-- List all users
\du

-- Create user
CREATE USER username WITH PASSWORD 'password';

-- Grant privileges
GRANT ALL PRIVILEGES ON DATABASE dbname TO username;

-- Change user password
ALTER USER username PASSWORD 'newpassword';

-- Drop user
DROP USER username;
```

### Backup and Restore

```bash
# Backup database
pg_dump -U postgres -F c -b -v -f "backup.dump" LibraryManagementDB

# Restore database
pg_restore -U postgres -d LibraryManagementDB -v "backup.dump"

# Backup to SQL file
pg_dump -U postgres LibraryManagementDB > backup.sql

# Restore from SQL file
psql -U postgres -d LibraryManagementDB < backup.sql
```

## Performance Tuning

### Connection Pooling

Npgsql (PostgreSQL .NET driver) automatically manages connection pooling. Configuration in connection string:

```json
"DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=password;Pooling=true;Minimum Pool Size=5;Maximum Pool Size=100"
```

### Indexing

The application already creates indexes on:
- Books.ISBN (unique)
- Users.Username (unique)
- Users.Email (unique)

### Query Optimization

```sql
-- Analyze query performance
EXPLAIN ANALYZE SELECT * FROM "Books" WHERE "Title" LIKE '%Clean%';

-- Update table statistics
ANALYZE "Books";
ANALYZE "Users";

-- Vacuum and analyze
VACUUM ANALYZE;
```

## Monitoring

### Check Active Connections

```sql
SELECT * FROM pg_stat_activity 
WHERE datname = 'LibraryManagementDB';
```

### Check Database Size

```sql
SELECT pg_size_pretty(pg_database_size('LibraryManagementDB'));
```

### Check Table Sizes

```sql
SELECT 
    schemaname,
    tablename,
    pg_size_pretty(pg_total_relation_size(schemaname||'.'||tablename)) AS size
FROM pg_tables
WHERE schemaname = 'public'
ORDER BY pg_total_relation_size(schemaname||'.'||tablename) DESC;
```

## Troubleshooting

### Cannot Connect to PostgreSQL

1. **Check if service is running:**
   ```bash
   # Linux
   sudo systemctl status postgresql
   
   # Windows
   # Check Services app
   
   # macOS
   brew services list
   ```

2. **Check port is listening:**
   ```bash
   netstat -an | grep 5432
   ```

3. **Check firewall:**
   - Allow port 5432
   - On Windows: Add inbound rule for port 5432

### Password Authentication Failed

1. **Check username and password** in connection string
2. **Reset password:**
   ```sql
   psql -U postgres
   ALTER USER postgres PASSWORD 'newpassword';
   ```

3. **Check pg_hba.conf** authentication method (should be `md5` or `scram-sha-256`)

### Permission Denied

```sql
-- Grant all privileges
GRANT ALL PRIVILEGES ON DATABASE "LibraryManagementDB" TO your_user;
GRANT ALL ON SCHEMA public TO your_user;
```

### Migrations Fail

1. **Check connection string** is correct
2. **Ensure database exists** or let migrations create it
3. **Check user has permissions** to create tables
4. **Delete Migrations folder** and recreate:
   ```bash
   rm -rf Migrations
   dotnet dotnet-ef migrations add InitialCreate
   dotnet dotnet-ef database update
   ```

## Environment-Specific Configuration

### Development (appsettings.Development.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB_Dev;User Id=postgres;Password=dev_password"
  }
}
```

### Production

Use environment variables:

```bash
export ConnectionStrings__DefaultConnection="Server=prod-server.com;Port=5432;Database=LibraryManagementDB;User Id=app_user;Password=secure_password;SSL Mode=Require"
```

Or Azure App Configuration, AWS Parameter Store, etc.

## Docker PostgreSQL (Optional)

### Run PostgreSQL in Docker

```bash
docker run --name postgres-library \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=LibraryManagementDB \
  -p 5432:5432 \
  -d postgres:14
```

Connection string:
```json
"DefaultConnection": "Server=localhost;Port=5432;Database=LibraryManagementDB;User Id=postgres;Password=postgres"
```

## Additional Resources

- **PostgreSQL Documentation:** https://www.postgresql.org/docs/
- **Npgsql Documentation:** https://www.npgsql.org/doc/
- **EF Core PostgreSQL Provider:** https://www.npgsql.org/efcore/
- **pgAdmin:** https://www.pgadmin.org/
- **PostgreSQL Tutorial:** https://www.postgresqltutorial.com/

## Support

For PostgreSQL-specific issues:
1. Check logs in `pg_log` directory
2. Enable query logging in postgresql.conf
3. Use pgAdmin to diagnose connection issues
4. Check EF Core migrations output

---

**Your PostgreSQL database is now ready for the Library Management System!** ???
