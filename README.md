# Course Library

## Lecture 8 - Programming Assignment

A simple university library management application developed using
ASP.NET Core MVC and Entity Framework Core with the Code First approach.

## Technologies

- C#
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core 10.0.0
- SQLite
- Razor Views
- Bootstrap
- LINQ
- Dependency Injection

## Features

- Display books with their authors.
- Add new books and select an existing author.
- Display authors and their books.
- Display book details and borrowing history.
- Create borrowings for existing books.
- Validate user input.
- Reject borrowings for non-existent books.
- Seed the database with 3 authors and 5 books.

## Requirements

- .NET 10 SDK
- Entity Framework Core CLI tools

No external database server is required.

## How to Run

Navigate to the MVC project directory:

    cd CourseLibrary.Web

Restore dependencies:

    dotnet restore

Install EF Core CLI tools if not already installed:

    dotnet tool install --global dotnet-ef --version 10.0.0

For Linux or WSL, add the tools directory to PATH:

    export PATH="$PATH:$HOME/.dotnet/tools"

Create the database by applying the existing migration:

    dotnet ef database update

Build the application:

    dotnet build

Run the application:

    dotnet run --no-launch-profile --urls http://localhost:5000

Open in a browser:

    http://localhost:5000/Books

The application was developed and tested using WSL Ubuntu.

## Application Routes

| URL | Description |
| --- | --- |
| /Books | List all books |
| /Books/Create | Add a new book |
| /Books/Details/1 | Book details and borrowing history |
| /Authors | List all authors |
| /Borrowings/Create | Create a borrowing |

## Project Structure

    CourseLibrary.sln
    README.md
    CourseLibrary.Web/
        Controllers/
        Data/
        Models/
        Services/
        ViewModels/
        Views/
        Migrations/
        wwwroot/
        Program.cs
        appsettings.json

## Database Configuration

The application uses SQLite.

The connection string is stored in:

    CourseLibrary.Web/appsettings.json

Connection string:

    Data Source=CourseLibrary.db;Foreign Keys=True

No database username or password is required.

The database file is excluded from Git because it can
be recreated using EF Core migrations.

## DbContext

The custom DbContext is located in:

    CourseLibrary.Web/Data/LibraryDbContext.cs

LibraryDbContext contains three DbSet properties:

- Authors
- Books
- Borrowings

It is registered using AddDbContext in Program.cs
and uses the default Scoped lifetime.

## Relationships

Relationships are configured using Fluent API in
the OnModelCreating method of LibraryDbContext.

- One Author can have many Books.
- One Book can have many Borrowings.
- Each Book must reference an existing Author.
- Each Borrowing must reference an existing Book.

DeleteBehavior.Restrict prevents deleting entities
that have related records.

## Migrations

The initial migration was created using:

    dotnet ef migrations add InitialCreate

Migration files are located in:

    CourseLibrary.Web/Migrations/

To create or restore the database:

    dotnet ef database update

There is no need to generate the initial migration again
because it is already included in the repository.

## Data Seeding

Seed data is configured using HasData in the
OnModelCreating method of LibraryDbContext.

Fixed primary key values are used.

### Authors

- George Orwell
- J.R.R. Tolkien
- Agatha Christie

### Books

| Title | Author | Published Year |
| --- | --- | --- |
| 1984 | George Orwell | 1949 |
| Animal Farm | George Orwell | 1945 |
| The Hobbit | J.R.R. Tolkien | 1937 |
| The Fellowship of the Ring | J.R.R. Tolkien | 1954 |
| Murder on the Orient Express | Agatha Christie | 1934 |

Applying the same migration again does not duplicate
the initial seed records.

## Business Logic

Business rules are implemented in:

    CourseLibrary.Web/Services/LibraryService.cs

Controllers use ILibraryService through dependency injection.

The service handles database queries, validates data,
checks whether authors and books exist, and saves records.

Controllers do not manually create DbContext instances.

## Validation

- Book Title is required.
- ISBN is required.
- PublishedYear must be greater than 1900.
- The selected author must exist.
- BorrowerName is required.
- The selected book must exist.

Validation is implemented using Data Annotations,
ViewModels and service-level checks.

BorrowedAt is assigned automatically using UTC time.
ReturnedAt is initially null.

## Testing

The following operations were verified manually:

- Application startup.
- Database creation through migrations.
- Displaying seed data.
- Displaying books and authors.
- Creating a new book.
- Creating a borrowing.
- Displaying book details and borrowing history.
- Rejecting a non-existent book ID.
- Checking database foreign key integrity.
- Reapplying an existing migration.

A modified browser form was used to submit BookId 99999.
The application rejected the request.

The following SQL query returned zero:

    SELECT COUNT(*) FROM Borrowings WHERE BookId = 99999;

The following command returned no foreign key violations:

    PRAGMA foreign_key_check;

## Questions and Answers

### 1. What does ORM mean and what problem does EF Core solve?

ORM stands for Object-Relational Mapping.

EF Core maps C# objects to relational database tables.
It allows developers to query and modify database records
using C# and LINQ instead of manually writing SQL for
every database operation.

### 2. What is the role of DbContext?

DbContext represents a session with the database.
It manages queries, change tracking, relationships
and saving entity changes to the database.

### 3. How is DbSet different from a normal C# list?

A normal C# list stores objects in memory.

DbSet represents a set of entities in a database.
It supports LINQ queries that EF Core can translate
into SQL. Changes can be persisted to the database
using SaveChanges or SaveChangesAsync.

### 4. Why should DbContext be Scoped in a web application?

A Scoped DbContext provides one context instance
per HTTP request scope.

This allows components within a request to share
the same change tracking and unit of work.

DbContext is not thread-safe, so unrelated requests
should not share the same instance.

### 5. What does an EF Core migration do?

An EF Core migration describes changes to the
database schema based on changes to the entity model.

Migrations can create tables, add columns, configure
relationships and insert seed data.

They allow database changes to be versioned.

### 6. Why should seeding be idempotent?

Idempotent seeding prevents duplicate records
and unintended changes when initialization
is performed multiple times.

It makes database initialization predictable and safe.

### 7. When is Code First a good choice, and when should Database First be considered?

Code First is a good choice for new applications
where developers control the database design.

Database First should be considered when an existing
database already defines the tables and relationships.

EF Core can scaffold entity classes and a DbContext
from an existing database schema.

## Security

- The connection string contains no production passwords.
- POST actions use anti-forgery validation.
- User input is validated on the server.
- EF Core uses parameterized SQL for database operations.

NuGet dependencies were checked using:

    dotnet list package --vulnerable --include-transitive

At the time of testing, no known vulnerable packages
were reported by the configured NuGet sources.

This application is intended for educational purposes
and local development.

