IF DB_ID(N'StudentPortalDB') IS NULL
    CREATE DATABASE StudentPortalDB;
GO
USE StudentPortalDB;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(200) NOT NULL,
        PasswordSalt NVARCHAR(200) NOT NULL,
        Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Student'))
    );
END;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        StudentNumber NVARCHAR(30) NOT NULL UNIQUE,
        FirstName NVARCHAR(80) NOT NULL,
        LastName NVARCHAR(80) NOT NULL,
        Course NVARCHAR(100) NOT NULL,
        YearLevel NVARCHAR(30) NOT NULL,
        Email NVARCHAR(150) NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, Role)
    VALUES ('admin', 'gSnHPbPVzGSEcmEPFTkytW8i8u3Aaq/NffFxfY88YIg=', 'U3R1ZGVudFBvcnRhbERlbW9TYWx0', 'Admin');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentNumber = '2026-0001')
BEGIN
    INSERT INTO dbo.Students (StudentNumber, FirstName, LastName, Course, YearLevel, Email)
    VALUES ('2026-0001', 'Juan', 'Dela Cruz', 'BS Information Technology', '1st Year', 'juan.delacruz@example.com');
END;
GO
