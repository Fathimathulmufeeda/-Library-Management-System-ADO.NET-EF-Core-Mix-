# Library Management System API

A RESTful Web API for managing a library's authors, books, members and book borrowing. Built with ASP.NET Core (.NET 10) and SQL Server, it deliberately mixes **ADO.NET** (raw SQL and stored procedures) with **Entity Framework Core** to show both data-access approaches in one project.

---

## Features

- CRUD for Authors, Books, Members and Borrowing records
- Search and pagination for Books and Members
- Issue and return books through SQL Server stored procedures
- Check the available copies of any book
- Validation through data annotations (`[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`, `[Phone]`)
- Swagger UI for interactive testing
- Service layer behind interfaces, wired with dependency injection

---

## Tech Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 10) |
| Language | C# |
| Database | SQL Server / LocalDB |
| Data access | EF Core 10 and ADO.NET (`Microsoft.Data.SqlClient`) |
| API docs | Swagger (Swashbuckle) and built-in OpenAPI |

---

## Data Access: Who Uses What

| Module | Approach |
|---|---|
| Authors | ADO.NET (inline SQL) |
| Members | ADO.NET (inline SQL) |
| Books | EF Core |
| Borrowing (CRUD) | EF Core |
| Issue / Return / Available copies | ADO.NET stored procedures |

### Why a mix of ADO.NET and EF Core

- **EF Core** for Books and Borrowing CRUD: relationships, LINQ queries and less boilerplate code.
- **ADO.NET** for Authors and Members: full control over the SQL and its parameters.
- **ADO.NET stored procedures** for issue, return and available copies: the library rules live in the database, so the checks and updates happen together.

**Trade-off:** a borrowing record can be created in two ways, through the EF Core CRUD endpoint and through the issue stored procedure. The plain CRUD endpoint does not check available copies, so the `/issue` endpoint should be used for real borrowing.

---

## Project Structure

```
LibraryManagementAPI/
├── Controllers/    # API endpoints (Authors, Books, Members, Borrowing)
├── Services/       # Business and data-access logic
├── Interfaces/     # Service contracts
├── Models/         # Entities: Author, Book, Member, Borrowing
├── DTOs/           # IssueBookRequest, ReturnBookRequest, PagedResult<T>
├── Data/           # AppDbContext (EF Core) and DbConnection (ADO.NET)
├── Program.cs      # App configuration and DI registration
└── appsettings.json
database/
└── LibraryDB.sql   # Tables, stored procedures and sample data
```

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server LocalDB (included with Visual Studio)
- SSMS or Azure Data Studio (to run the database script)

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Fathimathulmufeeda/-Library-Management-System-ADO.NET-EF-Core-Mix-.git library-management-system
cd library-management-system
```

### 2. Set up the database

Open `database/LibraryDB.sql` in SSMS or Azure Data Studio and run it. The script creates the `LibraryDB` database with the tables `Authors`, `Books`, `Members` and `Borrowing`, the stored procedures `IssueBook`, `ReturnBook` and `CheckAvailableCopies`, and sample data.

### 3. Configure the connection string

Edit `LibraryManagementAPI/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 4. Run the API

```bash
cd LibraryManagementAPI
dotnet run
```

Open Swagger UI at `https://localhost:7036/swagger` (or `http://localhost:5198/swagger`).

<img width="1886" height="987" alt="image" src="https://github.com/user-attachments/assets/b7116e2f-1390-4a72-99ea-6c53f480934a" />
<img width="1842" height="632" alt="image" src="https://github.com/user-attachments/assets/7710cb2b-18b6-499a-a78c-ed3af01b6b76" />
<img width="1872" height="432" alt="image" src="https://github.com/user-attachments/assets/670bb5a7-7645-47bb-99a5-3a3bfed7e7cf" />




---

## API Endpoints

### Authors: `/api/Authors`

| Method | Route | Description |
|---|---|---|
| POST | `/api/Authors` | Add an author |
| GET | `/api/Authors` | List all authors |
| GET | `/api/Authors/{id}` | Get an author by ID |
| PUT | `/api/Authors/{id}` | Update an author |
| DELETE | `/api/Authors/{id}` | Delete an author |

### Books: `/api/Books`

| Method | Route | Description |
|---|---|---|
| POST | `/api/Books` | Add a book |
| GET | `/api/Books?search=&pageNumber=1&pageSize=10` | Search and paginate books |
| GET | `/api/Books/{id}` | Get a book by ID |
| PUT | `/api/Books/{id}` | Update a book |
| DELETE | `/api/Books/{id}` | Delete a book |

### Members: `/api/Members`

| Method | Route | Description |
|---|---|---|
| POST | `/api/Members` | Add a member |
| GET | `/api/Members?search=&pageNumber=1&pageSize=10` | Search and paginate members |
| GET | `/api/Members/{id}` | Get a member by ID |
| PUT | `/api/Members/{id}` | Update a member |
| DELETE | `/api/Members/{id}` | Delete a member |

### Borrowing: `/api/Borrowing`

| Method | Route | Description |
|---|---|---|
| POST | `/api/Borrowing` | Add a borrowing record |
| GET | `/api/Borrowing` | List all borrowing records |
| GET | `/api/Borrowing/{id}` | Get a record by ID |
| PUT | `/api/Borrowing/{id}` | Update a record |
| DELETE | `/api/Borrowing/{id}` | Delete a record |
| POST | `/api/Borrowing/issue` | Issue a book (stored procedure) |
| POST | `/api/Borrowing/return` | Return a book (stored procedure) |
| GET | `/api/Borrowing/available-copies/{bookId}` | Check available copies |

### Example requests

**Issue a book**

```http
POST /api/Borrowing/issue
Content-Type: application/json

{ "memberId": 1, "bookId": 3 }
```

**Return a book**

```http
POST /api/Borrowing/return
Content-Type: application/json

{ "borrowId": 5 }
```

**Paginated response shape**

```json
{
  "items": [],
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 0,
  "totalPages": 0
}
```

---

## What I Learned

- Using ADO.NET with `SqlConnection`, parameterized queries and stored procedures, alongside EF Core in the same project
- Choosing between ADO.NET and EF Core for each module and explaining the trade-off
- Putting business rules in stored procedures
- Structuring an API with controllers, services and interfaces, and registering them with dependency injection
- Validating input with data annotations
- Paginating and searching data

---

## Roadmap

- [ ] Async/await across services
- [ ] DTOs for Borrowing requests instead of binding entities directly
- [ ] Global exception handling with `ProblemDetails`
- [ ] EF Core migrations for the entity tables
- [ ] Authentication and authorization (JWT)
- [ ] Unit and integration tests

---

## Author

**Fathimathul Mufeeda**
Aspiring .NET Full-Stack Developer, Kannur, Kerala

- LinkedIn: https://www.linkedin.com/in/fathimathul-mufeeda-a929b4363
- GitHub: https://github.com/Fathimathulmufeeda
