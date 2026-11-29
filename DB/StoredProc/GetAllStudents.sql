CREATE PROCEDURE GetAllStudents
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentSY NVARCHAR(10) = (SELECT TOP 1 SettingValue FROM SchoolSettings WHERE SettingKey = 'CurrentSchoolYear');

    SELECT 
        s.StudentId,
        s.LRN,
        s.FirstName, 
        s.MiddleName, 
        s.LastName, 
        s.DateOfBirth, 
        s.Gender, 
        s.StudentType, 
        s.HouseNo,
        s.Barangay, 
        s.Municipality,
        s.Province,
        s.PostalCode,
        s.GuardianFirstName,
        s.GuardianMiddleName,
        s.GuardianLastName, 
        s.GuardianContact, 
        s.GuardianRelationship,
        s.GuardianGender,
        s.GuardianHouseNo,
        s.GuardianBarangay, 
        s.GuardianMunicipality,
        s.GuardianProvince, 
        s.GuardianPostalCode,
        s.Status AS AccountStatus,
        ISNULL(e.Status, 'Not Enrolled') AS EnrollmentStatus
    FROM Students s
    LEFT JOIN (
        SELECT StudentId, Status,
               ROW_NUMBER() OVER(PARTITION BY StudentId ORDER BY EnrollmentDate DESC) as rn
        FROM Enrollments
        WHERE Status = 'Enrolled'
          AND (@CurrentSY IS NULL OR SchoolYear = @CurrentSY)
    ) e ON s.StudentId = e.StudentId AND e.rn = 1;
END