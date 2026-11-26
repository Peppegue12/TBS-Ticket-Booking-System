# TBS – Ticket Booking System

A Windows Forms desktop app in C# (.NET 10) backed by SQL Server.

- **Login / Register** – user accounts stored in SQL Server, passwords hashed with PBKDF2-SHA256 (100,000 iterations, random salt) and checked with a constant-time comparison.
- **Upcoming Movies** – after login, movies are loaded from the database in the background and shown as cards with poster, cast, release date and description.
- Parameterised SQL queries throughout (no SQL injection).

## Tech

C# · Windows Forms · .NET 10 · SQL Server · Microsoft.Data.SqlClient

## Run it

Requires Windows, the .NET 10 SDK and a local SQL Server instance (e.g. SQL Server Express or Developer).

1. Open `Database/TicketBookingDB.sql` in SQL Server Management Studio and run it. It creates the `TicketBookingDB` database, the `Users` and `tbl_news` tables and some sample movies.
2. Open `client.sln` in Visual Studio and press **F5**, or run:

   ```bash
   dotnet run
   ```

3. Register a username and password, then log in.

The connection string in `LoginForm.cs` points to the default local instance (`Server=.`). If you use SQL Server Express, change it to `Server=.\SQLEXPRESS`.

## Project structure

```
Program.cs              entry point
LoginForm.cs            login / registration and password hashing
UpcomingMoviesForm.cs   movie list built from the database
admin/                  movie poster images (copied to the output folder on build)
Database/               SQL script to create the database
```
