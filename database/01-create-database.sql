/* =====================================================================
   A3 - EF Core DB FIRST
   The database is the source of truth. Run this script in SSMS (or sqlcmd)
   BEFORE scaffolding the C# classes with Scaffold-DbContext.
   ===================================================================== */
IF DB_ID(N'StudentTeacherA3Db') IS NULL
    CREATE DATABASE StudentTeacherA3Db;
GO
USE StudentTeacherA3Db;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NOT NULL DROP TABLE dbo.Students;
IF OBJECT_ID(N'dbo.Users',    N'U') IS NOT NULL DROP TABLE dbo.Users;
GO

/* Accounts that can log in (Student or Teacher). Passwords are stored HASHED (BCrypt). */
CREATE TABLE dbo.Users
(
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Name          NVARCHAR(120) NOT NULL,
    DateOfBirth   DATE          NOT NULL,
    Designation   NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(256) NOT NULL,
    PasswordHash  NVARCHAR(500) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL,
    CreatedAt     DATETIME2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role  CHECK (Role IN (N'Student', N'Teacher'))
);
GO

/* Student directory managed by teachers (CRUD). */
CREATE TABLE dbo.Students
(
    Id                 INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
    Name               NVARCHAR(120) NOT NULL,
    DateOfBirth        DATE          NOT NULL,
    Designation        NVARCHAR(100) NOT NULL,
    Email              NVARCHAR(256) NOT NULL,
    CreatedAt          DATETIME2(0)  NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CreatedByTeacherId INT NULL,
    CONSTRAINT UQ_Students_Email UNIQUE (Email),
    CONSTRAINT FK_Students_Users_CreatedByTeacher FOREIGN KEY (CreatedByTeacherId)
        REFERENCES dbo.Users (Id) ON DELETE SET NULL
);
GO

CREATE INDEX IX_Students_CreatedByTeacherId ON dbo.Students (CreatedByTeacherId);
GO

/* Sample data so the directory is not empty (accounts are created via the Register screen). */
INSERT INTO dbo.Students (Name, DateOfBirth, Designation, Email) VALUES
 (N'Asha Raman',  '2005-03-14', N'Student', N'asha.raman@example.com'),
 (N'Karthik S',   '2004-11-02', N'Student', N'karthik.s@example.com'),
 (N'Meena Iyer',  '2005-07-21', N'Student', N'meena.iyer@example.com');
GO

/* Handy checks */
SELECT * FROM dbo.Users;
SELECT * FROM dbo.Students;
GO
