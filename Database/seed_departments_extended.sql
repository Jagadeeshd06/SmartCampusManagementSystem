-- Adds branch-level departments (CSE specializations, etc.) alongside the
-- generic ones already seeded by seed_admin.sql. Safe to re-run - skips
-- any name that already exists, so it won't hit the UNIQUE constraint.
--
-- Both the Admin "Create Staff Account" dropdown and the Student
-- "Register" dropdown read from this same Departments table, so anything
-- added here shows up in both places immediately - no code changes needed.

USE SmartCampusDB;
GO

INSERT INTO Departments (DepartmentName)
SELECT v.Name
FROM (VALUES
    ('CSE'),
    ('CSE (AI)'),
    ('CSE (AI & ML)'),
    ('CSE (Data Science)'),
    ('CSE (Cyber Security)'),
    ('Information Technology'),
    ('Electronics and Communication (ECE)'),
    ('Electrical and Electronics (EEE)'),
    ('Mechanical Engineering'),
    ('Civil Engineering')
) AS v(Name)
WHERE NOT EXISTS (
    SELECT 1 FROM Departments d WHERE d.DepartmentName = v.Name
);
GO

-- Optional cleanup: the original seed_admin.sql added generic
-- 'Computer Science', 'Electronics', 'Mechanical', 'Civil' rows.
-- If you don't want both the generic AND branch-level versions showing
-- in the dropdown, uncomment and run this to remove the generic ones
-- (only works if no user is already assigned to them):
--
-- DELETE FROM Departments
-- WHERE DepartmentName IN ('Computer Science', 'Electronics', 'Mechanical', 'Civil')
--   AND DepartmentId NOT IN (SELECT DISTINCT DepartmentId FROM Users WHERE DepartmentId IS NOT NULL);
GO
