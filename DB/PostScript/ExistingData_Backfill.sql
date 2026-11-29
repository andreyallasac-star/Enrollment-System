UPDATE a  SET a.GradeLevel = sec.GradeLevel,
    a.SectionCode = e.SectionCode
FROM Assessments a
INNER JOIN Enrollments e ON e.StudentId = a.StudentId AND e.SchoolYear = a.SchoolYear AND e.Status = 'Enrolled'
INNER JOIN Sections sec ON sec.SectionCode = e.SectionCode
WHERE a.SectionCode IS NULL;

UPDATE Payments
SET AmountTendered = AmountPaid
WHERE AmountTendered = 0;