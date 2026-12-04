CREATE DATABASE Comp1551CwV2;
GO
USE Comp1551CwV2;
GO

CREATE TABLE dbo.PersonRoles (
    Id INT PRIMARY KEY,
    [Name] NVARCHAR(50) NOT NULL UNIQUE,
    [Description] NVARCHAR(255),
    CHECK ((Id = 1 AND [Name] = N'Performer') OR
           (Id = 2 AND [Name] = N'Crew') OR
           (Id = 3 AND [Name] = N'Vendor'))
);

CREATE TABLE dbo.Genders (
    Id TINYINT PRIMARY KEY,
    [Name] NVARCHAR(30) NOT NULL UNIQUE,
    CHECK ((Id = 0 AND [Name] = N'Male') OR
           (Id = 1 AND [Name] = N'Female') OR
           (Id = 2 AND [Name] = N'Other'))
);

CREATE TABLE dbo.EmploymentTypes (
    Id TINYINT PRIMARY KEY,
    [Name] NVARCHAR(30) NOT NULL UNIQUE,
    CHECK ((Id = 1 AND [Name] = N'FullTime') OR
           (Id = 2 AND [Name] = N'PartTime'))
);

CREATE TABLE dbo.Genres (
    Id INT PRIMARY KEY IDENTITY(1, 1),
    [Name] NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.ProductCategories (
    Id INT PRIMARY KEY IDENTITY(1, 1),
    [Name] NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.People (
    Id INT PRIMARY KEY IDENTITY(1, 1),
    FullName NVARCHAR(100) NOT NULL,
    GenderId TINYINT NULL,
    Telephone VARCHAR(20) NOT NULL,
    Email NVARCHAR(254) NOT NULL UNIQUE,
    RoleId INT NOT NULL,
    UNIQUE (Id, RoleId),
    FOREIGN KEY (GenderId) REFERENCES dbo.Genders(Id),
    FOREIGN KEY (RoleId) REFERENCES dbo.PersonRoles(Id)
);

CREATE TABLE dbo.Performers (
    PersonId INT PRIMARY KEY,
    RoleId INT NOT NULL DEFAULT 1 CHECK (RoleId = 1),
    Fee DECIMAL(18, 2) NOT NULL CHECK (Fee >= 0),
    FOREIGN KEY (PersonId, RoleId) REFERENCES dbo.People(Id, RoleId) ON DELETE CASCADE
);

CREATE TABLE dbo.Crew (
    PersonId INT PRIMARY KEY,
    RoleId INT NOT NULL DEFAULT 2 CHECK (RoleId = 2),
    HourlyRate DECIMAL(18, 2) NOT NULL CHECK (HourlyRate >= 0),
    EmploymentTypeId TINYINT NOT NULL,
    WeeklyHours INT NOT NULL,
    CHECK ((EmploymentTypeId = 1 AND WeeklyHours BETWEEN 25 AND 40) OR
           (EmploymentTypeId = 2 AND WeeklyHours BETWEEN 1 AND 24)),
    FOREIGN KEY (EmploymentTypeId) REFERENCES dbo.EmploymentTypes(Id),
    FOREIGN KEY (PersonId, RoleId) REFERENCES dbo.People(Id, RoleId) ON DELETE CASCADE
);

CREATE TABLE dbo.Vendors (
    PersonId INT PRIMARY KEY,
    RoleId INT NOT NULL DEFAULT 3 CHECK (RoleId = 3),
    VendorName NVARCHAR(150) NOT NULL,
    FOREIGN KEY (PersonId, RoleId) REFERENCES dbo.People(Id, RoleId) ON DELETE CASCADE
);

CREATE TABLE dbo.PerformerGenres (
    PerformerId INT NOT NULL,
    GenreId INT NOT NULL,
    PRIMARY KEY (PerformerId, GenreId),
    FOREIGN KEY (PerformerId) REFERENCES dbo.Performers(PersonId) ON DELETE CASCADE,
    FOREIGN KEY (GenreId) REFERENCES dbo.Genres(Id)
);

CREATE TABLE dbo.VendorCategories (
    VendorId INT NOT NULL,
    CategoryId INT NOT NULL,
    PRIMARY KEY (VendorId, CategoryId),
    FOREIGN KEY (VendorId) REFERENCES dbo.Vendors(PersonId) ON DELETE CASCADE,
    FOREIGN KEY (CategoryId) REFERENCES dbo.ProductCategories(Id)
);
