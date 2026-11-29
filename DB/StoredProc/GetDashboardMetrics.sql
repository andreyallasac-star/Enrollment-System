CREATE PROCEDURE GetDashboardMetrics
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentSY NVARCHAR(10) = (SELECT TOP 1 SettingValue FROM SchoolSettings WHERE SettingKey = 'CurrentSchoolYear');

    SELECT 
        (SELECT COUNT(*) FROM Students WHERE Status = 'Active') AS TotalStudents,
        (SELECT COUNT(*) FROM Enrollments WHERE Status = 'Enrolled' AND (@CurrentSY IS NULL OR SchoolYear = @CurrentSY)) AS CurrentlyEnrolled,
        (SELECT COUNT(*) FROM Sections WHERE Status = 'Active' AND (@CurrentSY IS NULL OR SchoolYear = @CurrentSY)) AS TotalSections,
        (SELECT COUNT(DISTINCT StudentId) FROM Assessments WHERE Status IN ('Unpaid', 'Partial')) AS PendingPayments;
END