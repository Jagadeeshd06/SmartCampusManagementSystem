-- =========================================================
-- Smart Campus Management System - MVP Database Schema
-- Covers: Auth/Roles, Departments, Students, Complaints,
--         Complaint Categories, Maintenance Requests
-- Target: SQL Server (matches your BAS/BudgetDB setup)
-- =========================================================

CREATE DATABASE SmartCampusDB;
GO
USE SmartCampusDB;
GO

-- =========================================================
-- 1. ROLES  (Student, Faculty, HOD, Principal, Admin)
-- =========================================================
CREATE TABLE Roles (
    RoleId      INT IDENTITY(1,1) PRIMARY KEY,
    RoleName    NVARCHAR(50) NOT NULL UNIQUE
);
GO

INSERT INTO Roles (RoleName) VALUES
('Student'), ('Faculty'), ('HOD'), ('Principal'), ('CE'), ('Admin');
GO

-- =========================================================
-- 2. DEPARTMENTS
-- =========================================================
CREATE TABLE Departments (
    DepartmentId    INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName  NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- =========================================================
-- 3. USERS  (all logins - student/faculty/HOD/principal/admin)
-- =========================================================
CREATE TABLE Users (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(150) NOT NULL,
    Email           NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(256) NOT NULL,      -- PBKDF2 ($-separated salt+hash); legacy SHA-256 hex also accepted
    RoleId          INT NOT NULL FOREIGN KEY REFERENCES Roles(RoleId),
    DepartmentId    INT NULL FOREIGN KEY REFERENCES Departments(DepartmentId),
    IsTemporaryPwd  BIT NOT NULL DEFAULT 0,       -- forces password change on first login
    IsActive        BIT NOT NULL DEFAULT 1,
    CreatedAt       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =========================================================
-- 4. STUDENTS  (extends Users with student-specific fields)
-- =========================================================
CREATE TABLE Students (
    StudentId       INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT NOT NULL UNIQUE FOREIGN KEY REFERENCES Users(UserId),
    RollNumber      NVARCHAR(30) NOT NULL UNIQUE,
    Year            INT NOT NULL,                 -- 1-4
    Section         NVARCHAR(10) NULL,
    CGPA            DECIMAL(4,2) NULL,
    AttendancePct   DECIMAL(5,2) NULL
);
GO

-- =========================================================
-- 5. COMPLAINT CATEGORY  (Infrastructure, Academic, Hostel, etc.)
-- =========================================================
CREATE TABLE ComplaintCategory (
    CategoryId      INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName    NVARCHAR(100) NOT NULL UNIQUE
);
GO

INSERT INTO ComplaintCategory (CategoryName) VALUES
('Infrastructure'), ('Academic'), ('Technology'), ('Hostel'),
('Canteen'), ('Safety and Security'), ('Environmental');
GO

-- =========================================================
-- 6. COMPLAINTS
-- =========================================================
CREATE TABLE Complaints (
    ComplaintId     INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT NOT NULL FOREIGN KEY REFERENCES Users(UserId),   -- submitted by
    CategoryId      INT NOT NULL FOREIGN KEY REFERENCES ComplaintCategory(CategoryId),
    DepartmentId    INT NULL FOREIGN KEY REFERENCES Departments(DepartmentId),
    Title           NVARCHAR(200) NOT NULL,
    Description     NVARCHAR(1000) NULL,
    Building        NVARCHAR(100) NULL,
    Room            NVARCHAR(50) NULL,
    PhotoUrl        NVARCHAR(300) NULL,
    Priority        NVARCHAR(20) NOT NULL DEFAULT 'Medium',   -- Low/Medium/High
    Status          NVARCHAR(30) NOT NULL DEFAULT 'Submitted', -- Submitted/InReview/Approved/Resolved/Rejected
    CreatedAt       DATETIME NOT NULL DEFAULT GETDATE(),
    ResolvedAt      DATETIME NULL,
    WorkProofUrl    NVARCHAR(300) NULL,        -- photo of completed work, uploaded by CE
    AdminVerifiedAt DATETIME NULL,              -- set when Admin clicks Verified / Completed
    Rating          INT NULL                                  -- 1-5, set by student after resolution
);
GO

-- =========================================================
-- 7. MAINTENANCE REQUESTS  (the approval-chain workflow:
--    Dept in-charge -> HOD -> Principal -> CE -> Admin -> Closed)
-- =========================================================
CREATE TABLE MaintenanceRequests (
    RequestId           INT IDENTITY(1,1) PRIMARY KEY,
    ComplaintId         INT NOT NULL FOREIGN KEY REFERENCES Complaints(ComplaintId),
    AssignedToUserId     INT NULL FOREIGN KEY REFERENCES Users(UserId),
    Stage               NVARCHAR(30) NOT NULL,     -- DeptInCharge/HOD/Principal/CE/Admin/Closed
    Remarks              NVARCHAR(500) NULL,
    UpdatedAt            DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =========================================================
-- 8. NOTIFICATIONS  (status updates sent back to student at each stage)
-- =========================================================
CREATE TABLE Notifications (
    NotificationId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId              INT NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    Message             NVARCHAR(300) NOT NULL,
    IsRead              BIT NOT NULL DEFAULT 0,
    CreatedAt           DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =========================================================
-- 9. PLACEMENTS  (posted by Admin/Principal, visible to all students)
-- =========================================================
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
GO

-- =========================================================
-- Helpful indexes for dashboard queries
-- =========================================================
CREATE INDEX IX_Complaints_Status ON Complaints(Status);
CREATE INDEX IX_Complaints_UserId ON Complaints(UserId);
CREATE INDEX IX_MaintenanceRequests_ComplaintId ON MaintenanceRequests(ComplaintId);
GO
