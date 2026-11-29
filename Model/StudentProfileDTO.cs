using System;

namespace Model
{
    public class StudentProfileDTO
    {
        public string StudentId { get; set; } = "";
        public string LRN { get; set; } = "";
        public string StudentType { get; set; } = "";
        public string FullName { get; set; } = "";
        public string DateOfBirth { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Address { get; set; } = "";
        public bool HasGuardian { get; set; }

        public string SchoolYear { get; set; } = "Not Enrolled";
        public string GradeLevel { get; set; } = "N/A";
        public string Section { get; set; } = "N/A";
        public string SectionCode { get; set; } = "";
        public string AdviserName { get; set; } = "TBA";
        public string EnrollmentStatus { get; set; } = "Not Enrolled";
        public string RequirementsStatus { get; set; } = "N/A";

        public int AssessmentId { get; set; }
        public decimal TuitionFee { get; set; }
        public decimal OtherFee { get; set; }
        public string DiscountName { get; set; } = "None";
        public decimal DiscountAmount { get; set; }
        public decimal TotalAssessment { get; set; }
        public string AssessmentStatus { get; set; } = "Not Assessed";
        public string PaymentPlan { get; set; } = "Full Payment";
        public decimal EnrollmentFee { get; set; }
        public int InstallmentCount { get; set; }
        public decimal InstallmentAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal RemainingBalance => Math.Max(0m, TotalAssessment - TotalPaid);
    }
}