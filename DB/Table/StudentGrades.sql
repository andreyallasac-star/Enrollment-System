CREATE TABLE StudentGrades (
    GradeRecordId INT PRIMARY KEY IDENTITY(1,1),
    StudentId NVARCHAR(20) NOT NULL,
    SubjectId INT NOT NULL,
    SchoolYear NVARCHAR(10) NOT NULL,
    FinalRating DECIMAL(5,2) NOT NULL,
    RemedialRating DECIMAL(5,2) NULL,
    Remarks NVARCHAR(20) NOT NULL,
    DateRecorded DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_StudentGrades_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_StudentGrades_Subjects FOREIGN KEY (SubjectId) REFERENCES Subjects(SubjectId),
    CONSTRAINT UQ_StudentGrades_StudentSubjectSY UNIQUE (StudentId, SubjectId, SchoolYear)
);