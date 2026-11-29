:r .\Users_Seed.sql
GO
:r .\SchoolSettings_Seed.sql
GO
:r .\Discounts_Seed.sql
GO
:r .\GradeLevelFees_Seed.sql
GO
:r .\Sections_Seed.sql
GO
:r .\Subjects_Seed.sql
GO
IF NOT EXISTS (SELECT 1 FROM Students)
BEGIN
:r .\Students_Seed.sql
END
GO
:r .\Enrollments_Seed.sql
GO
:r .\StudentGrades_Seed.sql
GO
:r .\ExistingData_Backfill.sql
GO