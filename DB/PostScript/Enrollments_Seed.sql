;WITH Numbered AS (
    SELECT StudentId, ROW_NUMBER() OVER (ORDER BY StudentId) AS rn
    FROM Students
    WHERE LRN IS NULL OR LTRIM(RTRIM(LRN)) = ''
)
UPDATE s
SET s.LRN = '107823' + RIGHT('000000' + CAST(n.rn AS VARCHAR(6)), 6)
FROM Students s
INNER JOIN Numbered n ON s.StudentId = n.StudentId;

INSERT INTO Enrollments (StudentId, SectionCode, SchoolYear, AssessedFee, Status, HasPSA, HasForm138, HasGoodMoral, HasForm137, RequirementsStatus)
SELECT s.StudentId, v.SectionCode, '2026-2027', v.Fee, 'Enrolled', 1, 1, 1,
       CASE WHEN s.StudentType = 'Transferee' THEN 1 ELSE 0 END,
       'Complete'
FROM (VALUES
    ('2026-0001', 'GREEN',  12500.00),
    ('2026-0002', 'GREEN',  12500.00),
    ('2026-0003', 'GREEN',  12500.00),
    ('2026-0004', 'GREEN',  12500.00),
    ('2026-0005', 'GREEN',  12500.00),
    ('2026-0006', 'BLUE',   15000.00),
    ('2026-0007', 'BLUE',   15000.00),
    ('2026-0008', 'BLUE',   15000.00),
    ('2026-0009', 'BLUE',   15000.00),
    ('2026-0010', 'BLUE',   15000.00),
    ('2026-0011', 'RED',    15500.00),
    ('2026-0012', 'RED',    15500.00),
    ('2026-0013', 'RED',    15500.00),
    ('2026-0014', 'RED',    15500.00),
    ('2026-0015', 'RED',    15500.00),
    ('2026-0016', 'YELLOW', 17000.00),
    ('2026-0017', 'YELLOW', 17000.00),
    ('2026-0018', 'YELLOW', 17000.00),
    ('2026-0019', 'YELLOW', 17000.00),
    ('2026-0020', 'YELLOW', 17000.00)
) AS v(StudentId, SectionCode, Fee)
INNER JOIN Students s ON s.StudentId = v.StudentId
INNER JOIN Sections sec ON sec.SectionCode = v.SectionCode
WHERE NOT EXISTS (
    SELECT 1 FROM Enrollments e
    WHERE e.StudentId = v.StudentId AND e.SchoolYear = '2026-2027' AND e.Status = 'Enrolled'
);

UPDATE e
SET e.AssessedFee = f.TuitionFee + ISNULL(f.MiscFee, 2500.00)
FROM Enrollments e
INNER JOIN Sections sec ON sec.SectionCode = e.SectionCode
INNER JOIN GradeLevelFees f ON f.GradeLevel = sec.GradeLevel AND f.SchoolYear = e.SchoolYear
WHERE e.Status = 'Enrolled'
  AND e.StudentId BETWEEN '2026-0001' AND '2026-0020'
  AND e.AssessedFee = f.TuitionFee;

INSERT INTO Assessments (
    StudentId, SchoolYear, GradeLevel, SectionCode,
    TuitionFee, OtherFee, DiscountName, DiscountAmount, TotalAssessment,
    PaymentPlan, EnrollmentFee, InstallmentCount, InstallmentAmount, PromotionStatus, Status
)
SELECT
    e.StudentId,
    e.SchoolYear,
    sec.GradeLevel,
    e.SectionCode,
    f.TuitionFee,
    ISNULL(f.MiscFee, 2500.00),
    'None',
    0.00,
    f.TuitionFee + ISNULL(f.MiscFee, 2500.00),
    CASE WHEN e.StudentId <= '2026-0010' THEN 'Full Payment' ELSE 'Installment - Quarterly' END,
    CASE WHEN e.StudentId <= '2026-0010' THEN f.TuitionFee + ISNULL(f.MiscFee, 2500.00) ELSE 2000.00 END,
    CASE WHEN e.StudentId <= '2026-0010' THEN 1 ELSE 4 END,
    CASE WHEN e.StudentId <= '2026-0010' THEN f.TuitionFee + ISNULL(f.MiscFee, 2500.00)
         ELSE ROUND(((f.TuitionFee + ISNULL(f.MiscFee, 2500.00)) - 2000.00) / 4.0, 2) END,
    'Eligible',
    CASE WHEN e.StudentId <= '2026-0010' THEN 'Paid' ELSE 'Partial' END
FROM Enrollments e
INNER JOIN Sections sec ON sec.SectionCode = e.SectionCode
INNER JOIN GradeLevelFees f ON f.GradeLevel = sec.GradeLevel AND f.SchoolYear = e.SchoolYear
WHERE e.Status = 'Enrolled'
  AND e.StudentId BETWEEN '2026-0001' AND '2026-0020'
  AND NOT EXISTS (
      SELECT 1 FROM Assessments a
      WHERE a.StudentId = e.StudentId AND a.SchoolYear = e.SchoolYear AND a.Status <> 'Voided'
  );

INSERT INTO Payments (StudentId, AssessmentId, AmountPaid, AmountTendered, ChangeAmount, PaymentMethod, ProcessedBy, Status)
SELECT
    a.StudentId,
    a.AssessmentId,
    CASE WHEN a.PaymentPlan = 'Full Payment' THEN a.TotalAssessment ELSE a.EnrollmentFee END,
    CASE WHEN a.PaymentPlan = 'Full Payment' THEN a.TotalAssessment ELSE a.EnrollmentFee END,
    0.00,
    CASE WHEN a.PaymentPlan = 'Full Payment' THEN 'Cash (Full Payment)' ELSE 'Installment' END,
    'cashier1',
    'Active'
FROM Assessments a
WHERE a.StudentId BETWEEN '2026-0001' AND '2026-0020'
  AND a.SchoolYear = '2026-2027'
  AND a.Status <> 'Voided'
  AND NOT EXISTS (
      SELECT 1 FROM Payments p
      WHERE p.AssessmentId = a.AssessmentId AND ISNULL(p.Status, 'Active') = 'Active'
  );