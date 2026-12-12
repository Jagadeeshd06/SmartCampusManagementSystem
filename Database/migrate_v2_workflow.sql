-- Run this ONCE if you already created SmartCampusDB from the earlier
-- schema version. Safe to run on a fresh DB too (uses IF NOT EXISTS guards).
-- Adds the two new columns the corrected workflow needs.

USE SmartCampusDB;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Complaints') AND name = 'WorkProofUrl')
    ALTER TABLE Complaints ADD WorkProofUrl NVARCHAR(300) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Complaints') AND name = 'AdminVerifiedAt')
    ALTER TABLE Complaints ADD AdminVerifiedAt DATETIME NULL;
GO
