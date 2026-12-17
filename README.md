# Developer Team Performance Tracker

A C# WinForms application with a PostgreSQL database for tracking developers, their projects, and their performance (features completed and bug count).

## Features
- INSERT, UPDATE and DELETE developers
- Assign developers to projects
- Team performance list (DataGridView)
- OOP: encapsulation and inheritance (`Person` -> `Developer`)

## Project structure
| Path | Purpose |
|------|---------|
| `Program.cs` | Application entry point |
| `MainForm.cs` | User interface and button actions |
| `Db.cs` | Database connection |
| `Models/Person.cs` | Abstract base class |
| `Models/Developer.cs` | Developer class (inherits from `Person`) |
| `Data/DeveloperRepository.cs` | CRUD operations |
| `database/payroll_db.sql` | Tables, view, stored procedures, sample data |

## Setup
1. Install PostgreSQL, pgAdmin, and the .NET SDK.
2. In pgAdmin create a database named `payroll_db`, open the Query Tool on it, and run `database/payroll_db.sql`.
3. Set your database password as an environment variable, then restart the terminal or Visual Studio:
   `setx PAYROLL_DB_PASSWORD "your_postgres_password"`
4. Run the app with `dotnet run` (or press F5 in Visual Studio).

If the build fails on the framework version, change `net8.0-windows` in `PayrollApp.csproj` to match your installed SDK.
