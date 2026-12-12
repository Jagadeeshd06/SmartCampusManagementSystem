-- Run this AFTER SmartCampusDB_Schema.sql, once, to create your first login.
-- Departments must exist before you can create users, so seed a couple first.

USE SmartCampusDB;
GO

INSERT INTO Departments (DepartmentName) VALUES
('Computer Science'), ('Electronics'), ('Mechanical'), ('Civil');
GO

-- First Admin account. Password below is 'Admin@123' pre-hashed with SHA256 (old format; the app accepts it and upgrades it to PBKDF2 on first login)
-- so you can log in immediately, then
-- change it - or create further Admin/HOD/Principal/Faculty accounts
-- from the Admin Dashboard once you're in.
INSERT INTO Users (FullName, Email, PasswordHash, RoleId, DepartmentId, IsTemporaryPwd, IsActive)
VALUES (
    'System Admin',
    'admin@smartcampus.local',
    'e86f78a8a3caf0b60d8e74e5942aa6d86dc150cd3c03338aef25b7d2d7e3acc7',  -- SHA256("Admin@123")
    (SELECT RoleId FROM Roles WHERE RoleName = 'Admin'),
    NULL,
    1,   -- forces password change on first login
    1
);
GO
