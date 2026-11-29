CREATE PROCEDURE UpdateSection
    @SectionCode NVARCHAR(20),
    @SectionName NVARCHAR(100),
    @GradeLevel NVARCHAR(20),
    @SchoolYear NVARCHAR(10),
    @Capacity INT = 40,
    @AdviserName NVARCHAR(100) = 'TBA'
AS
BEGIN
    UPDATE Sections
    SET SectionName = @SectionName,
        GradeLevel = @GradeLevel,
        SchoolYear = @SchoolYear,
        Capacity = @Capacity,
        AdviserName = ISNULL(NULLIF(LTRIM(RTRIM(@AdviserName)), ''), 'TBA')
    WHERE SectionCode = @SectionCode;
END