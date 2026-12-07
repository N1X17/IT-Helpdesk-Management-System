# IT Helpdesk Management System (ITHMS)

## Overview

ITHMS is a web-based application designed to streamline technical support and ticket management within an organization. It provides a centralized platform for reporting technical issues, managing support requests, and tracking their progress.

## Features

- **Employees:** Submit support tickets, track their status, and view ticket details.
- **Technicians:** Manage assigned tickets and provide support through comments.
- **Administrators:** Manage users, assign tickets, update ticket statuses and priorities, and monitor system statistics.
- **Security:** Role-based access control, password hashing, session-based authentication, and input validation.

## Technologies

- ASP.NET Core Razor Pages
- C# and .NET 10
- SQL Server and ADO.NET
- HTML, CSS, JavaScript and jQuery
- Bootstrap

## Getting Started

1. Clone the repository.
2. Execute `ITHMSDB.sql` to create and populate the database.
3. Configure the connection string in `appsettings.json`.
4. Open `ITHMS.slnx` in Visual Studio, restore dependencies, and run the application.

## Demonstration Accounts

| Role | Email | Password |
|---|---|---|
| Employee | employee@example.com | Demo123! |
| Technician | technician@example.com | Demo123! |
| Administrator | admin@example.com | Demo123! |

These accounts are intended for local testing and demonstration only.
