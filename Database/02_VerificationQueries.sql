
USE EduTrack_CodeFirst_DB;
GO

-- 1. Verify database tables

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';

-- 2. Verify migration history

SELECT *
FROM dbo.__EFMigrationsHistory;

-- 3. Verify categories

SELECT *
FROM dbo.Categories;

-- 4. Verify users

SELECT
    UserId,
    Name,
    Email,
    Designation,
    CreatedAt
FROM dbo.Users;

-- 5. Verify courses

SELECT
    c.CourseId,
    c.CourseName,
    cat.CategoryName,
    u.Name AS CreatorName
FROM dbo.Courses c
INNER JOIN dbo.Categories cat
    ON c.CategoryId = cat.CategoryId
INNER JOIN dbo.Users u
    ON c.CreatedBy = u.UserId;

-- 6. Verify resources

SELECT
    r.ResourceId,
    r.Title,
    r.ResourceUrl,
    c.CourseName
FROM dbo.Resources r
INNER JOIN dbo.Courses c
    ON r.CourseId = c.CourseId;

-- 7. Dashboard statistics

SELECT 'Users' AS Entity, COUNT(*) AS Total
FROM dbo.Users

UNION ALL

SELECT 'Teachers', COUNT(*)
FROM dbo.Users
WHERE Designation = 'Teacher'

UNION ALL

SELECT 'Students', COUNT(*)
FROM dbo.Users
WHERE Designation = 'Student'

UNION ALL

SELECT 'Courses', COUNT(*)
FROM dbo.Courses

UNION ALL

SELECT 'Resources', COUNT(*)
FROM dbo.Resources

UNION ALL

SELECT 'Categories', COUNT(*)
FROM dbo.Categories;

-- 8. Courses by category

SELECT
    cat.CategoryName,
    COUNT(c.CourseId) AS CourseCount
FROM dbo.Categories cat
LEFT JOIN dbo.Courses c
    ON cat.CategoryId = c.CategoryId
GROUP BY cat.CategoryName;

-- 9. Verify foreign key relationships

SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS ChildTable,
    OBJECT_NAME(fk.referenced_object_id) AS ParentTable,
    fk.delete_referential_action_desc AS DeleteAction
FROM sys.foreign_keys fk;
