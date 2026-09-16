-- =========================================================
-- Виконати ПІСЛЯ того, як EF Core створив таблиці (dotnet ef database update)
-- =========================================================

-- 1. Подання: користувачі та фільми, які вони додали
CREATE OR ALTER VIEW dbo.vw_UserMovies AS
SELECT
    u.Id            AS UserId,
    u.UserName      AS UserName,
    m.Id            AS MovieId,
    m.Title         AS MovieTitle,
    m.Year          AS Year
FROM Users u
INNER JOIN Movies m ON m.AddedByUserId = u.Id;
GO

-- 2. Процедура, що додає користувача
CREATE OR ALTER PROCEDURE dbo.sp_AddUser
    @UserName NVARCHAR(200),
    @Email    NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Users (UserName, Email)
    VALUES (@UserName, @Email);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewUserId;
END
GO
