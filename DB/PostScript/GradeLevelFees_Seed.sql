INSERT INTO GradeLevelFees (GradeLevel, SchoolYear, TuitionFee, MiscFee)
SELECT v.GradeLevel, v.SchoolYear, v.TuitionFee, v.MiscFee
FROM (VALUES
    ('Grade 7',  '2026-2027', 10000.00, 2500.00),
    ('Grade 8',  '2026-2027', 12500.00, 2500.00),
    ('Grade 9',  '2026-2027', 13000.00, 2500.00),
    ('Grade 10', '2026-2027', 14500.00, 2500.00)
) AS v(GradeLevel, SchoolYear, TuitionFee, MiscFee)
WHERE NOT EXISTS (
    SELECT 1 FROM GradeLevelFees f
    WHERE f.GradeLevel = v.GradeLevel AND f.SchoolYear = v.SchoolYear
);

UPDATE GradeLevelFees SET MiscFee = 2500.00 WHERE MiscFee = 0;