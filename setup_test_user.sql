-- SQL Script to setup test users for School Management System
-- Run this script in SQL Server Management Studio against SchoolManagementDB

-- Check if USERS table exists and show current data
SELECT 'Current USERS table data:' as Status;
GO

SELECT UserId, Username, Password, FullName, Role 
FROM USERS;
GO

-- Check row count
SELECT COUNT(*) as UserCount FROM USERS;
GO

-- If you need to add test users, uncomment and run these INSERT statements:
-- Option 1: Add admin user
INSERT INTO USERS (Username, Password, FullName, Role) 
VALUES ('admin', 'admin123', 'Administrator', 'Qu?n tr? viên');

-- Option 2: Add teacher user
INSERT INTO USERS (Username, Password, FullName, Role) 
VALUES ('hung', '4856', 'Hung Nguyen', 'Giáo viên');

-- Option 3: Add student user  
INSERT INTO USERS (Username, Password, FullName, Role)
VALUES ('student1', 'pass123', 'Student One', 'Hoc sinh');

GO

-- Verify users were added
SELECT 'Users after insert:' as Status;
SELECT UserId, Username, Password, FullName, Role 
FROM USERS
ORDER BY UserId;
GO
