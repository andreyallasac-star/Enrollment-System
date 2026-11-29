CREATE PROCEDURE SearchStudentAccount
    @Keyword NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        s.StudentId,
        ISNULL(s.LRN, '') AS LRN,
        ISNULL(s.StudentType, '') AS StudentType,
        s.FirstName + ' ' + ISNULL(s.MiddleName + ' ', '') + s.LastName AS FullName,
        s.DateOfBirth,
        s.Gender,
        CONCAT_WS(', ',
            NULLIF(s.HouseNo, ''),
            NULLIF(s.Barangay, ''), 
            NULLIF(s.Municipality, ''), 
            NULLIF(s.Province, '')) AS Address,
        CASE WHEN ISNULL(LTRIM(RTRIM(s.GuardianFirstName)), '') <> '' AND ISNULL(LTRIM(RTRIM(s.GuardianLastName)), '') <> '' THEN 1 ELSE 0 END AS HasGuardian,
        ISNULL(a.SchoolYear, e.SchoolYear) AS SchoolYear,
        ISNULL(secEnr.GradeLevel, ISNULL(a.GradeLevel, secAsm.GradeLevel)) AS GradeLevel,
        ISNULL(secEnr.SectionName, secAsm.SectionName) AS Section,
        ISNULL(e.SectionCode, a.SectionCode) AS SectionCode,
        ISNULL(secEnr.AdviserName, ISNULL(secAsm.AdviserName, 'TBA')) AS AdviserName,
        CASE WHEN e.EnrollmentId IS NOT NULL THEN 'Enrolled' ELSE 'Not Enrolled' END AS EnrollmentStatus,
        ISNULL(e.RequirementsStatus, 'N/A') AS RequirementsStatus,
        ISNULL(a.AssessmentId, 0) AS AssessmentId,
        ISNULL(a.TuitionFee, 0) AS TuitionFee,
        ISNULL(a.OtherFee, 0) AS OtherFee,
        ISNULL(a.DiscountName, 'None') AS DiscountName,
        ISNULL(a.DiscountAmount, 0) AS DiscountAmount,
        ISNULL(a.TotalAssessment, 0) AS TotalAssessment,
        ISNULL(a.Status, 'Not Assessed') AS AssessmentStatus,
        ISNULL(a.PaymentPlan, 'Full Payment') AS PaymentPlan,
        ISNULL(a.EnrollmentFee, 0) AS EnrollmentFee,
        ISNULL(a.InstallmentCount, 0) AS InstallmentCount,
        ISNULL(a.InstallmentAmount, 0) AS InstallmentAmount,
        ISNULL((SELECT SUM(p.AmountPaid) FROM Payments p WHERE p.AssessmentId = a.AssessmentId AND ISNULL(p.Status, 'Active') = 'Active'), 0) AS TotalPaid
    FROM Students s
    OUTER APPLY (
        SELECT TOP 1 asm.AssessmentId, asm.SchoolYear, asm.GradeLevel, asm.SectionCode,
                     asm.TuitionFee, asm.OtherFee, asm.DiscountName, asm.DiscountAmount,
                     asm.TotalAssessment, asm.Status, asm.PaymentPlan, asm.EnrollmentFee,
                     asm.InstallmentCount, asm.InstallmentAmount
        FROM Assessments asm
        WHERE asm.StudentId = s.StudentId
          AND asm.Status <> 'Voided'
        ORDER BY asm.AssessmentId DESC
    ) a
    OUTER APPLY (
        SELECT TOP 1 en.EnrollmentId, en.SchoolYear, en.SectionCode, en.RequirementsStatus
        FROM Enrollments en
        WHERE en.StudentId = s.StudentId
          AND en.Status = 'Enrolled'
          AND (a.SchoolYear IS NULL OR en.SchoolYear = a.SchoolYear)
        ORDER BY en.EnrollmentDate DESC
    ) e
    LEFT JOIN Sections secEnr ON e.SectionCode = secEnr.SectionCode
    LEFT JOIN Sections secAsm ON a.SectionCode = secAsm.SectionCode
    WHERE s.StudentId = @Keyword
       OR s.LRN = @Keyword
       OR (s.FirstName + ' ' + s.LastName) LIKE '%' + @Keyword + '%';
END