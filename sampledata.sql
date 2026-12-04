USE Comp1551CwV2;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.PersonRoles (Id, [Name], [Description])
VALUES (1, N'Performer', N'Artists and DJs'),
       (2, N'Crew', N'Festival staff and volunteers'),
       (3, N'Vendor', N'Food and merchandise stalls');

INSERT INTO dbo.Genders (Id, [Name])
VALUES (0, N'Male'),
       (1, N'Female'),
       (2, N'Other');

INSERT INTO dbo.EmploymentTypes (Id, [Name])
VALUES (1, N'FullTime'),
       (2, N'PartTime');

INSERT INTO dbo.Genres ([Name])
VALUES (N'Pop'),
       (N'Rock'),
       (N'EDM'),
       (N'Jazz'),
       (N'Hip Hop'),
       (N'Acoustic');

INSERT INTO dbo.ProductCategories ([Name])
VALUES (N'Food'),
       (N'Beverages'),
       (N'Merchandise'),
       (N'Clothing'),
       (N'Accessories'),
       (N'Desserts');

INSERT INTO dbo.People (FullName, GenderId, Telephone, Email, RoleId)
VALUES (N'Rose Nguyễn', 1, '0900000001', N'rosenguyen1@gmail.com', 1),
       (N'David Nguyễn', 0, '0900000002', N'davidnguyen2@gmail.com', 1),
       (N'Peter Phạm', 0, '0900000003', N'peterpham1@gmail.com', 2),
       (N'Emma Trần', 1, '0900000004', N'emmatran2@gmail.com', 2),
       (N'Sophia Võ', 1, '0900000005', N'sophiavo1@gmail.com', 3),
       (N'James Đặng', 0, '0900000006', N'jamesdang2@gmail.com', 3);

INSERT INTO dbo.Performers (PersonId, Fee)
VALUES (1, 500.00),
       (2, 350.00);

INSERT INTO dbo.Crew (PersonId, HourlyRate, EmploymentTypeId, WeeklyHours)
VALUES (3, 20.00, 1, 35),
       (4, 15.00, 2, 18);

INSERT INTO dbo.Vendors (PersonId, VendorName)
VALUES (5, N'Sophia''s Happy Kitchen'),
       (6, N'Merch you Need');

INSERT INTO dbo.PerformerGenres (PerformerId, GenreId)
VALUES (1, 1),
       (1, 6),
       (2, 3),
       (2, 5);

INSERT INTO dbo.VendorCategories (VendorId, CategoryId)
VALUES (5, 1),
       (5, 2),
       (5, 6),
       (6, 3),
       (6, 4),
       (6, 5);

COMMIT TRANSACTION;
