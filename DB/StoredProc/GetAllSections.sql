CREATE PROCEDURE GetAllSections
AS
BEGIN
    SELECT SectionCode, SectionName, GradeLevel, SchoolYear, Capacity, ISNULL(AdviserName, 'TBA') AS AdviserName, Status
    FROM Sections;
END