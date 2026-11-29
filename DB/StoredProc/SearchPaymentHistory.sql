CREATE PROCEDURE SearchPaymentHistory
    @StudentId NVARCHAR(20) = NULL,
    @ReceiptId INT = NULL,
    @DateFrom DATE,
    @DateTo DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.ReceiptId, 
        p.PaymentDate, 
        p.StudentId, 
        (s.FirstName + ' ' + s.LastName) AS StudentName,
        ISNULL(sec.SectionName, 'N/A') AS Section,
        p.AmountPaid,
        p.PaymentMethod,
        p.ProcessedBy,
        ISNULL(p.Status, 'Active') AS PaymentStatus
    FROM Payments p
    INNER JOIN Students s ON p.StudentId = s.StudentId
    LEFT JOIN Assessments a ON p.AssessmentId = a.AssessmentId
    OUTER APPLY (
        SELECT TOP 1 ISNULL(e.SectionCode, a.SectionCode) AS SectionCode
        FROM (SELECT 1 AS Dummy) d
        LEFT JOIN Enrollments e ON e.StudentId = p.StudentId AND (a.SchoolYear IS NULL OR e.SchoolYear = a.SchoolYear) AND e.Status = 'Enrolled'
    ) x
    LEFT JOIN Sections sec ON x.SectionCode = sec.SectionCode
    WHERE CAST(p.PaymentDate AS DATE) >= @DateFrom 
      AND CAST(p.PaymentDate AS DATE) <= @DateTo
      AND (@StudentId IS NULL OR p.StudentId = @StudentId)
      AND (@ReceiptId IS NULL OR p.ReceiptId = @ReceiptId)
    ORDER BY p.PaymentDate DESC;
END