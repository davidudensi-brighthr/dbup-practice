# Reading Club Database

This is a DbUp-based database migration project for a Reading Club application.

## Project Structure

```
ReadingClub.Database/
├── ReadingClub.Database.csproj   # Project file
├── Program.cs                     # Main entry point
├── DatabaseOperations.cs          # DbUp configuration
├── CommandArgs/                   # Command-line argument classes
│   ├── Options.cs
│   ├── CleanDatabaseOption.cs
│   └── UpgradeDatabaseOption.cs
├── Scripts/                       # SQL migration scripts
│   ├── 0000-CreateBookTable.sql
│   └── 0001-CreateReaderTable.sql
├── build.bat                      # Build the project
├── update-local.bat               # Run migrations incrementally
└── clean-local.bat                # Clean database and run all migrations
```

## Prerequisites

- .NET 8.0 SDK
- SQL Server or SQL Server Express

## Getting Started

1. **Build the project:**
   ```
   build.bat
   ```

2. **Run migrations (incremental):**
   ```
   update-local.bat
   ```

3. **Clean and rebuild database:**
   ```
   clean-local.bat
   ```

## Database Connection

By default, the project connects to:
- Server: `(local)\sqlexpress`
- Database: `readingclub_dev`
- Authentication: Windows Authentication (Trusted Connection)

To use a different connection string:
```
dotnet run -- deploy -c "server=YOUR_SERVER; database=YOUR_DATABASE; trusted_connection=true"
```

## Commands

### Deploy
Runs only new migrations that haven't been applied yet:
```
dotnet run -- deploy
```

### Clean Deploy
Drops all tables (except SchemaVersions) and runs all migrations from scratch:
```
dotnet run -- clean-deploy
```

### Custom Connection String
```
dotnet run -- deploy -c "your-connection-string"
```

## Database Schema

### Book Table
Stores information about books in the reading club:
- Id, Title, Author, ISBN
- PublishedYear, Genre, PageCount
- Description
- CreatedDate, UpdatedDate

### Reader Table
Stores information about reading club members:
- Id, FirstName, LastName, Email
- MembershipDate, IsActive
- FavoriteGenre, PhoneNumber
- CreatedDate, UpdatedDate

## Adding New Migrations

1. Create a new SQL file in the `Scripts` folder
2. Name it with the next sequential number: `0002-YourMigrationName.sql`
3. The file will automatically be included as an embedded resource
4. Run `update-local.bat` to apply the new migration

## How It Works

This project uses DbUp, a .NET library that helps you deploy changes to SQL Server databases. It tracks which SQL scripts have been run already, and runs the change scripts that are needed to get your database up to date.

Scripts are:
- Embedded as resources in the assembly
- Run in alphabetical order (that's why we number them)
- Tracked in a `SchemaVersions` table
- Run within transactions (each script is its own transaction)
