# EntityFrameworkApp

A .NET 8 console application that uses Entity Framework Core with SQL Server to create the event-management database model.

## Prerequisites

- .NET 8 SDK
- SQL Server, SQL Server Express, or LocalDB installed and running
- A Windows account with permission to connect to SQL Server and create the database

The project uses the Microsoft Entity Framework Core SQL Server provider version 8.0.11.

## Connection string

The application reads the connection string from the `ConnectionStrings__DefaultConnection` environment variable. If the variable is not set, it uses:

```text
Server=.;Database=EntityFrameworkAppDb;Trusted_Connection=True;TrustServerCertificate=True;
```

`Server=.` targets the default local SQL Server instance. Use the connection string for the installed instance if SQL Server Express or LocalDB is being used instead. For example:

```text
Server=.\SQLEXPRESS;Database=EntityFrameworkAppDb;Trusted_Connection=True;TrustServerCertificate=True;
```

```text
Server=(localdb)\MSSQLLocalDB;Database=EntityFrameworkAppDb;Trusted_Connection=True;TrustServerCertificate=True;
```

Do not commit passwords or other sensitive credentials to source control.

### Set the connection string in PowerShell

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=.\SQLEXPRESS;Database=EntityFrameworkAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

### Set the connection string in Command Prompt

```cmd
set ConnectionStrings__DefaultConnection=Server=.\SQLEXPRESS;Database=EntityFrameworkAppDb;Trusted_Connection=True;TrustServerCertificate=True;
```

## Run the application

From the solution directory, run:

```bash
dotnet restore
dotnet run --project EF-2/EF-2.csproj
```

On startup, the application calls `Database.EnsureCreated()`. If the database does not exist, EF Core creates `EntityFrameworkAppDb` and its tables from the model. The model contains:

- `Attendees`
- `Badges`
- `EventOrganizers`
- `Events`
- `OrganizerProfiles`

If the model changes after the database has already been created, `EnsureCreated()` does not update the existing schema. Recreate the development database or use EF Core migrations when schema evolution is required.

## Relationships

- An attendee has one badge, and a badge belongs to one attendee.
- An event organizer has many events.
- An event belongs to one event organizer.
- An event organizer has one organizer profile.
- An organizer profile belongs to one event organizer.
