-- IT Helpdesk Management System - Phase 2
-- Run once on a SQL Server instance where ITHMSDB does not exist.
USE master;
GO
CREATE DATABASE ITHMSDB;
GO
USE ITHMSDB;
GO

CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(80) NOT NULL,
    Email NVARCHAR(120) NOT NULL UNIQUE,
    Role INT NOT NULL DEFAULT 0 CHECK (Role IN (0,1,2))
);

CREATE TABLE dbo.UserAccounts (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE REFERENCES dbo.Users(UserId),
    Username NVARCHAR(120) NOT NULL UNIQUE,
    Email NVARCHAR(120) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(512) NOT NULL
);

CREATE TABLE dbo.Tickets (
    TicketId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL CHECK (LEN(Title) BETWEEN 5 AND 100),
    Description NVARCHAR(2000) NOT NULL CHECK (LEN(Description) BETWEEN 10 AND 2000),
    Category NVARCHAR(40) NOT NULL CHECK (Category IN (N'Hardware',N'Software',N'Network',N'Account',N'Other')),
    Priority INT NOT NULL DEFAULT 1 CHECK (Priority IN (0,1,2,3)),
    Status INT NOT NULL DEFAULT 0 CHECK (Status IN (0,1,2,3)),
    CreatedAt DATETIMEOFFSET(0) NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    UserId INT NOT NULL REFERENCES dbo.Users(UserId),
    AssignedTechnicianId INT NULL REFERENCES dbo.Users(UserId)
);

CREATE TABLE dbo.TicketComments (
    CommentId INT IDENTITY(1,1) PRIMARY KEY,
    TicketId INT NOT NULL REFERENCES dbo.Tickets(TicketId) ON DELETE CASCADE,
    UserId INT NOT NULL REFERENCES dbo.Users(UserId),
    Message NVARCHAR(1000) NOT NULL CHECK (LEN(Message) BETWEEN 1 AND 1000),
    CreatedAt DATETIMEOFFSET(0) NOT NULL DEFAULT SYSDATETIMEOFFSET()
);
GO

CREATE VIEW [dbo].[vw_TicketSummary]
AS
SELECT t.TicketId, t.Title, t.Description, t.Category, t.Priority,
       t.Status, t.CreatedAt, t.UserId, t.AssignedTechnicianId,
       u.FullName AS CreatedByName, u.Email AS CreatedByEmail,
       a.Username AS CreatedByUsername
FROM dbo.Tickets t, dbo.Users u, dbo.UserAccounts a
WHERE t.UserId = u.UserId AND u.UserId = a.UserId;
GO

-- Sample records (preserve original IDs and timestamps).

SET IDENTITY_INSERT dbo.Users ON;
INSERT [dbo].[Users] ([UserId], [FullName], [Email], [Role]) VALUES (1, N'Demo Employee', N'employee@example.com', 0);
INSERT [dbo].[Users] ([UserId], [FullName], [Email], [Role]) VALUES (2, N'Demo Technician', N'technician@example.com', 1);
INSERT [dbo].[Users] ([UserId], [FullName], [Email], [Role]) VALUES (3, N'Demo Administrator', N'admin@example.com', 2);
SET IDENTITY_INSERT dbo.Users OFF;
GO

SET IDENTITY_INSERT dbo.UserAccounts ON;
INSERT [dbo].[UserAccounts] ([AccountId], [UserId], [Username], [Email], [PasswordHash]) VALUES (1, 1, N'employee', N'employee@example.com', N'AQAAAAIAAYagAAAAEMz2OmjzS5puHstv4oKP1MT/B140hNBgiGqDRcZC9Tf3W/2mLsxdQI71TimZZljvGg==');
INSERT [dbo].[UserAccounts] ([AccountId], [UserId], [Username], [Email], [PasswordHash]) VALUES (2, 2, N'technician', N'technician@example.com', N'AQAAAAIAAYagAAAAEGJg6E4D+oQPyazg+3trWzYonpAnJH+4KzH5Pncxb9bbknHWitTtgn4XoOcg670NhQ==');
INSERT [dbo].[UserAccounts] ([AccountId], [UserId], [Username], [Email], [PasswordHash]) VALUES (3, 3, N'admin', N'admin@example.com', N'AQAAAAIAAYagAAAAEA2Z8M/ipnSiP2xkubIVVPQy8u+Qeh4Fq3us4YiktbFWUUMZaV5bDvs3pLjaWh/EKQ==');
SET IDENTITY_INSERT dbo.UserAccounts OFF;
GO

SET IDENTITY_INSERT dbo.Tickets ON;
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (1, N'WiFi not connecting', N'Laptop disconnects repeatedly from the university WiFi network.', N'Network', 2, 0, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, NULL);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (2, N'University portal login error', N'University portal rejects my login after I enter the correct password.', N'Account', 1, 1, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, 2);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (3, N'Printer queue is stuck', N'Office printer is displaying documents in the queue but does not print.', N'Hardware', 1, 0, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, NULL);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (4, N'Laptop fails to boot', N'My laptop displays a black screen after pressing the power button.', N'Hardware', 3, 1, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, 2);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (5, N'Antivirus update failure', N'The antivirus application reported an update failure on my workstation.', N'Software', 1, 2, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, 2);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (6, N'Email password reset', N'My university email account is locked after several login attempts.', N'Account', 2, 2, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, 2);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (7, N'Shared drive access denied', N'I cannot open the department shared folder from my computer.', N'Network', 2, 0, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, NULL);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (8, N'Network outage in lab', N'Computers in the teaching laboratory have lost network connectivity.', N'Network', 3, 1, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, 2);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (9, N'Mouse needs replacement', N'The old mouse stopped working and was replaced successfully.', N'Hardware', 0, 3, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, 2);
INSERT [dbo].[Tickets] ([TicketId], [Title], [Description], [Category], [Priority], [Status], [CreatedAt], [UserId], [AssignedTechnicianId]) VALUES (10, N'Software license expired', N'The licensed application cannot start because its license has expired.', N'Software', 1, 0, CAST(N'2026-12-04T14:32:18.0000000+04:00' AS DateTimeOffset), 1, NULL);
SET IDENTITY_INSERT dbo.Tickets OFF;
GO

SET IDENTITY_INSERT dbo.TicketComments ON;
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (1, 1, 1, N'The WiFi issue also occurs on my phone.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (2, 1, 2, N'Please try forgetting the wireless network and reconnecting.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (3, 2, 1, N'I tested a different browser with the same error.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (4, 2, 2, N'I am checking the account settings and sign-in logs.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (5, 4, 1, N'I tested the laptop using a second charger.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (6, 4, 2, N'The laptop is scheduled for a hardware inspection.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (7, 5, 2, N'The antivirus definitions were updated successfully.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (8, 6, 1, N'I can access my email again after the reset.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (9, 8, 2, N'We are investigating the affected laboratory network switch.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
INSERT [dbo].[TicketComments] ([CommentId], [TicketId], [UserId], [Message], [CreatedAt]) VALUES (10, 7, 1, N'The shared folder was accessible yesterday, but not today.', CAST(N'2026-12-04T14:33:23.0000000+04:00' AS DateTimeOffset));
SET IDENTITY_INSERT dbo.TicketComments OFF;
GO
