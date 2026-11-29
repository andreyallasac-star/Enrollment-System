CREATE TABLE Assessments (
    AssessmentId INT PRIMARY KEY IDENTITY(1,1),
    StudentId NVARCHAR(20) NOT NULL, 
    SchoolYear NVARCHAR(10) NOT NULL,
    GradeLevel NVARCHAR(20) NULL,
    SectionCode NVARCHAR(20) NULL,
    TuitionFee DECIMAL(18,2) NOT NULL,
    OtherFee DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    DiscountName NVARCHAR(100) NOT NULL DEFAULT 'None',
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    TotalAssessment DECIMAL(18,2) NOT NULL,
    PaymentPlan NVARCHAR(40) NOT NULL DEFAULT 'Full Payment',
    EnrollmentFee DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    InstallmentCount INT NOT NULL DEFAULT 0,
    InstallmentAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    PromotionStatus NVARCHAR(30) NOT NULL DEFAULT 'Eligible',
    AssessmentDate DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Unpaid',

    CONSTRAINT FK_Assessments_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE
);