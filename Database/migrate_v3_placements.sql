-- Run this if you already created SmartCampusDB before this update.
-- Safe to run on a fresh DB too (skips creation if the table already exists).

USE SmartCampusDB;
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Placements')
BEGIN
    CREATE TABLE Placements (
        PlacementId         INT IDENTITY(1,1) PRIMARY KEY,
        CompanyName         NVARCHAR(150) NOT NULL,
        RoleTitle           NVARCHAR(150) NOT NULL,
        PackageDetails      NVARCHAR(200) NULL,
        EligibilityCriteria NVARCHAR(500) NULL,
        DriveDate           DATETIME NULL,
        Description         NVARCHAR(1000) NULL,
        PostedByUserId      INT NOT NULL FOREIGN KEY REFERENCES Users(UserId),
        CreatedAt            DATETIME NOT NULL DEFAULT GETDATE(),
        IsActive             BIT NOT NULL DEFAULT 1
    );
END
GO
