CREATE PROCEDURE CreateSection
    @SectionCode NVARCHAR(20),
    @SectionName NVARCHAR(100),
    @GradeLevel NVARCHAR(20),
    @SchoolYear NVARCHAR(10),
    @Capacity INT = 40,
    @AdviserName NVARCHAR(100) = 'TBA'
AS
BEGIN
    INSERT INTO Sections (SectionCode, SectionName, GradeLevel, SchoolYear, Capacity, AdviserName, Status)
    VALUES (@SectionCode, @SectionName, @GradeLevel, @SchoolYear, @Capacity, ISNULL(NULLIF(LTRIM(RTRIM(@AdviserName)), ''), 'TBA'), 'Active');
END