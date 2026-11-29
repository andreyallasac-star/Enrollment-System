INSERT INTO Sections (SectionCode, SectionName, GradeLevel, SchoolYear, AdviserName)
SELECT v.SectionCode, v.SectionName, v.GradeLevel, v.SchoolYear, v.AdviserName
FROM (VALUES
    ('GREEN',  'Green Lanterns',  'Grade 7',  '2026-2027', 'Ms. Elena Cruz'),
    ('BLUE',   'Blue Lanterns',   'Grade 8',  '2026-2027', 'Mr. Marco Reyes'),
    ('RED',    'Red Lanterns',    'Grade 9',  '2026-2027', 'Ms. Clara Santos'),
    ('YELLOW', 'Yellow Lanterns', 'Grade 10', '2026-2027', 'Mr. Daniel Ramos')
) AS v(SectionCode, SectionName, GradeLevel, SchoolYear, AdviserName)
WHERE NOT EXISTS (SELECT 1 FROM Sections s WHERE s.SectionCode = v.SectionCode);

UPDATE Sections SET AdviserName = 'Ms. Elena Cruz'   WHERE SectionCode = 'GREEN'   AND (AdviserName = 'TBA' OR AdviserName = '');
UPDATE Sections SET AdviserName = 'Mr. Marco Reyes'  WHERE SectionCode = 'BLUE'    AND (AdviserName = 'TBA' OR AdviserName = '');
UPDATE Sections SET AdviserName = 'Ms. Clara Santos' WHERE SectionCode = 'RED'     AND (AdviserName = 'TBA' OR AdviserName = '');
UPDATE Sections SET AdviserName = 'Mr. Daniel Ramos' WHERE SectionCode = 'YELLOW'  AND (AdviserName = 'TBA' OR AdviserName = '');
UPDATE Sections SET AdviserName = 'Ms. Joy Mendoza'  WHERE SectionCode = 'CRYSTAL' AND (AdviserName = 'TBA' OR AdviserName = '');