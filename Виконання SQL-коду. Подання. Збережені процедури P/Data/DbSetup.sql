-- =========================================================
-- Виконати ПІСЛЯ того, як EF Core створив таблиці (dotnet ef database update)
-- =========================================================

-- 2. Подання: ім'я викладача + предмети, які він викладає
CREATE OR ALTER VIEW dbo.vw_TeacherSubjects AS
SELECT
    t.Id        AS TeacherId,
    t.FullName  AS TeacherName,
    s.Id        AS SubjectId,
    s.Name      AS SubjectName
FROM Teachers t
INNER JOIN TeacherSubjects ts ON ts.TeacherId = t.Id
INNER JOIN Subjects s ON s.Id = ts.SubjectId;
GO

-- 3. Процедура, що додає викладача
CREATE OR ALTER PROCEDURE dbo.sp_AddTeacher
    @FullName NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Teachers (FullName)
    VALUES (@FullName);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewTeacherId;
END
GO
