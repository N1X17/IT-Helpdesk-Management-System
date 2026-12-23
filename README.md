# IT Helpdesk Management System (ITHMS)

## Overview

The IT Helpdesk Management System (ITHMS) is a web-based application designed to streamline technical support and ticket management within an organization. It provides a centralized platform for employees to report technical issues, technicians to handle assigned support requests, and administrators to manage users and monitor system activities.

## Features

### Employee
- Create, search and view support tickets.
- Edit and delete eligible tickets.
- Track ticket status and view technician comments.
- Access personal ticket statistics.
- Manage tickets remotely through a separate web application.

### Technician
- View and search assigned tickets.
- Access ticket details.
- Add comments to support tickets.
- View assignment statistics.

### Administrator
- Manage user accounts.
- Search and filter support tickets.
- Assign tickets to technicians.
- Update ticket status and priority.
- Delete tickets and add comments.
- Monitor system-wide statistics.

### Security and Validation
- User authentication and role-based access control.
- Secure password hashing.
- Session management and bearer token authentication.
- Input validation and exception handling.
- Protection against unauthorized access.

## Technologies

- ASP.NET Core MVC
- ASP.NET Core Web API
- C# and .NET 10
- Entity Framework Core
- LINQ and Lambda Expressions
- Microsoft SQL Server
- HTML, CSS and JavaScript
- Bootstrap and jQuery
- HttpClient
- Newtonsoft.Json

## Application Architecture

The system consists of two web applications within a single Visual Studio solution:

- **ITHMS:** The main MVC application responsible for user management, ticket management, business logic, database operations and Web API services.
- **ITHMS.Remote:** A separate MVC application that enables employees to remotely manage support tickets through the Web API.

The main application communicates with SQL Server using Entity Framework Core. The remote application communicates exclusively with the main application through HTTP requests and JSON responses.

## Database

The system uses a SQL Server database named `ITHMSDB`, containing the following tables:

- `Users`
- `UserAccounts`
- `Tickets`
- `TicketComments`

The database also includes the `vw_TicketSummary` view for retrieving combined ticket information.

The `ITHMSDB.sql` script contains the database structure, constraints, relationships, database view and sample data.

## Installation and Setup

### Prerequisites

- Visual Studio with ASP.NET and web development support
- .NET 10 SDK
- Microsoft SQL Server or SQL Server LocalDB

### Setup Instructions

1. Clone the GitHub repository.
2. Execute `ITHMSDB.sql` to create and populate the database if it does not already exist.
3. Configure the `HelpdeskDb` connection string in `ITHMS/appsettings.json` according to your SQL Server environment.
4. Open `ITHMS.slnx` in Visual Studio.
5. Restore NuGet packages and build the solution.

## Running the Applications

### Main Application

Run the following command from the repository directory:

```powershell
dotnet run --project .\ITHMS\ITHMS.csproj --launch-profile https
```

### Remote Application

Open a separate terminal and run:

```powershell
dotnet run --project .\ITHMS.Remote\ITHMS.Remote.csproj --launch-profile https
```

## Demonstration Accounts

| Role | Email | Password |
|---|---|---|
| Employee | employee@example.com | Demo123! |
| Technician | technician@example.com | Demo123! |
| Administrator | admin@example.com | Demo123! |

These accounts are intended for local testing and demonstration only.
