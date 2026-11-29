INSERT INTO StudentGrades (StudentId, SubjectId, SchoolYear, FinalRating, RemedialRating, Remarks)
SELECT '2026-0021', s.SubjectId, '2025-2026', 85.00, NULL, 'Passed'
FROM Subjects s
WHERE s.GradeLevel = 'Grade 7'
  AND EXISTS (SELECT 1 FROM Students st WHERE st.StudentId = '2026-0021')
  AND NOT EXISTS (SELECT 1 FROM StudentGrades g WHERE g.StudentId = '2026-0021' AND g.SubjectId = s.SubjectId AND g.SchoolYear = '2025-2026');

INSERT INTO StudentGrades (StudentId, SubjectId, SchoolYear, FinalRating, RemedialRating, Remarks)
SELECT '2026-0022', s.SubjectId, '2025-2026',
       CASE WHEN s.SubjectCode = 'MATH7' THEN 71.00 ELSE 82.00 END,
       NULL,
       CASE WHEN s.SubjectCode = 'MATH7' THEN 'Failed' ELSE 'Passed' END
FROM Subjects s
WHERE s.GradeLevel = 'Grade 7'
  AND EXISTS (SELECT 1 FROM Students st WHERE st.StudentId = '2026-0022')
  AND NOT EXISTS (SELECT 1 FROM StudentGrades g WHERE g.StudentId = '2026-0022' AND g.SubjectId = s.SubjectId AND g.SchoolYear = '2025-2026');

INSERT INTO StudentGrades (StudentId, SubjectId, SchoolYear, FinalRating, RemedialRating, Remarks)
SELECT '2026-0024', s.SubjectId, '2025-2026',
       CASE WHEN s.SubjectCode IN ('MATH7', 'SCI7', 'ENG7') THEN 70.00 ELSE 80.00 END,
       NULL,
       CASE WHEN s.SubjectCode IN ('MATH7', 'SCI7', 'ENG7') THEN 'Failed' ELSE 'Passed' END
FROM Subjects s
WHERE s.GradeLevel = 'Grade 7'
  AND EXISTS (SELECT 1 FROM Students st WHERE st.StudentId = '2026-0024')
  AND NOT EXISTS (SELECT 1 FROM StudentGrades g WHERE g.StudentId = '2026-0024' AND g.SubjectId = s.SubjectId AND g.SchoolYear = '2025-2026');