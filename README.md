# ChatRoom Legacy Code Exam

A refactored ASP.NET Core chat room application for the Software Engineering legacy code exam. The solution targets .NET 10 and separates data access and business rules into asynchronous services. Automated service tests use EF Core InMemory and do not need SQL Server.

## Student details

- Name: [Your name]
- Class: [Your class]

Replace these two values before submitting the repository.

## Requirements

- .NET SDK 10.0.403 (pinned by `global.json`)
- SQL Server Express LocalDB on Windows, or another SQL Server instance
- An IDE that supports .NET 10, or the .NET CLI

## Database setup

The default connection string is in `ChatRoom.WebApp/appsettings.json` and targets SQL Server Express LocalDB. Install LocalDB with SQL Server Express, or change `ConnectionStrings:DefaultConnection` to point to a SQL Server instance you can access. The application creates the database and seeds the demonstration data on startup; no migration command is required for this exam skeleton.

Do not commit passwords or other personal connection details. Use user secrets or an ignored local settings file for credentials.

## Restore, build, and test

Run these commands from the directory containing `ChatRoom.sln`:

```powershell
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
```

The tests use the shared InMemory test database fixture. They do not connect to SQL Server.

## Run the application

```powershell
dotnet run --project ChatRoom.WebApp
```

Use the development URL printed by the application. The supplied launch profile uses `https://localhost:13369` and `http://localhost:13370`.

Demo accounts use the username as the password:

| Username | Password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## Changes

- Upgraded all five projects to `net10.0` and aligned EF Core, SQL Server, Identity, and InMemory packages on 10.0.15.
- Extracted room, home, message, and membership operations into dependency-injected service classes with asynchronous EF Core calls.
- Added room owner authorization for add/remove member actions, candidate and member lists, duplicate protection, and invalid request handling.
- Completed the service tests for room details, creation, deletion, editing, a user's rooms, message creation, membership lists, membership changes, invalid requests, and non-owner attempts.

## Exam brief

See [the supplied exam instructions](docs/05.Working-with-Legacy-Code-Exam.docx).