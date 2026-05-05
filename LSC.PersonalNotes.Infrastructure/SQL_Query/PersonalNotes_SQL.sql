use [master]
go

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = 'PersonalNotes')
BEGIN
    -- Create the database
    CREATE DATABASE PersonalNotes;
END
ELSE
BEGIN
   DROP DATABASE PersonalNotes;
END

Go
use PersonalNotes

go
-------------------------------------------
-- 1. UserProfile Table
-------------------------------------------
CREATE TABLE UserProfile (
    UserId INT IDENTITY(1,1),
    DisplayName NVARCHAR(100) NOT NULL 
        CONSTRAINT DF_UserProfile_DisplayName DEFAULT 'Guest',
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    AdObjId NVARCHAR(128) NOT NULL,
    ProfileImageUrl NVARCHAR(500) NULL,
    CreatedOn DATETIME2 NOT NULL 
        CONSTRAINT DF_UserProfile_CreatedOn DEFAULT GETUTCDATE(),

    CONSTRAINT PK_UserProfile_UserId PRIMARY KEY (UserId)
);
GO


-------------------------------------------
-- 2. Categories Table
-------------------------------------------
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,

    UserId INT NOT NULL,

    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT FK_Categories_UserProfile 
        FOREIGN KEY (UserId) REFERENCES UserProfile(UserId)
        ON DELETE CASCADE  -- allowed
);
GO


-------------------------------------------
-- 3. Notes Table
-------------------------------------------
CREATE TABLE Notes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Content NVARCHAR(MAX) NULL,
    CategoryId INT NOT NULL,
    UserId INT NOT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedOn DATETIME2 NULL,

    CONSTRAINT FK_Notes_Categories 
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
        ON DELETE CASCADE,   -- allowed

    -- ❗ NO CASCADE HERE (prevents multiple cascade paths)
    CONSTRAINT FK_Notes_UserProfile 
        FOREIGN KEY (UserId) REFERENCES UserProfile(UserId)
        ON DELETE NO ACTION
);
GO


-------------------------------------------
-- Indexes
-------------------------------------------
CREATE INDEX IX_Categories_UserId ON Categories(UserId);
CREATE INDEX IX_Notes_UserId ON Notes(UserId);
CREATE INDEX IX_Notes_CategoryId ON Notes(CategoryId);
GO
                                    
                                    
USE [PersonalNotes]
GO

INSERT INTO [dbo].[UserProfile]
           ([DisplayName]
           ,[FirstName]
           ,[LastName]
           ,[Email]
           ,[AdObjId]
           ,[ProfileImageUrl]
           ,[CreatedOn])
     VALUES
           ('Learn Smart Coding',
           'Karthik',
           'Kannan',
           'learnsmartcoding@gmail.com',
            NEWID(),
            '',
            getutcdate())
GO


INSERT INTO [dbo].[Categories] ([Name], [UserId], [CreatedOn])
VALUES
('Work', 1, SYSDATETIME()),
('Learning', 1, SYSDATETIME()),
('Personal', 1, SYSDATETIME()),
('Ideas', 1, SYSDATETIME()),
('YouTube', 1, SYSDATETIME());
GO

INSERT INTO [dbo].[Notes]
([Title], [Content], [CategoryId], [UserId], [CreatedOn], [UpdatedOn])
VALUES
-- Work
('Sprint Planning Notes',
 'Discussed backlog priorities, sprint goals, and estimated story points for upcoming sprint.',
 1, 1, SYSDATETIME(), SYSDATETIME()),

('Meeting with Product Team',
 'Key takeaways: improve onboarding flow, reduce API response time, and add analytics tracking.',
 1, 1, SYSDATETIME(), SYSDATETIME()),

-- Learning
('Angular 21 Standalone Components',
 'Learned about standalone components, @if and @for syntax, and why NgModules are deprecated.',
 2, 1, SYSDATETIME(), SYSDATETIME()),

('Tailwind CSS Notes',
 'Utility-first CSS, responsive design using breakpoints, and creating reusable component classes.',
 2, 1, SYSDATETIME(), SYSDATETIME()),

-- Personal
('Daily Routine',
 'Morning walk, focused coding session, YouTube content planning, and family time.',
 3, 1, SYSDATETIME(), SYSDATETIME()),

('Health Goals',
 'Reduce sugar intake, exercise 4 times a week, and get consistent sleep.',
 3, 1, SYSDATETIME(), SYSDATETIME()),

-- Ideas
('App Idea: Expense Tracker',
 'Build a simple expense tracker using Angular, .NET API, and Azure AD B2C.',
 4, 1, SYSDATETIME(), SYSDATETIME()),

('Video Series Idea',
 'Angular Essentials: Bite-Sized Lessons – short videos covering one concept at a time.',
 4, 1, SYSDATETIME(), SYSDATETIME()),

-- YouTube
('YouTube Video Plan',
 'Record Angular 21 UI series, focus on real-world layouts, Tailwind styling, and clean architecture.',
 5, 1, SYSDATETIME(), SYSDATETIME()),

('Thumbnail Ideas',
 'Use bold text, minimal icons, and consistent branding for Learn Smart Coding channel.',
 5, 1, SYSDATETIME(), SYSDATETIME());
GO