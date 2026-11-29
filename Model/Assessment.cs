using System;

namespace Model
{
    public class Assessment
    {
        public int AssessmentId { get; set; }
        public string StudentId { get; set; } = "";
        public string SchoolYear { get; set; } = "";
        public string GradeLevel { get; set; } = "";
        public string SectionCode { get; set; } = "";
        public decimal TuitionFee { get; set; }
        public decimal OtherFee { get; set; }
        public string DiscountName { get; set; } = "None";
        public decimal DiscountAmount { get; set; }
        public decimal TotalAssessment { get; set; }
        public string PaymentPlan { get; set; } = "Full Payment";
        public decimal EnrollmentFee { get; set; }
        public int InstallmentCount { get; set; }
        public decimal InstallmentAmount { get; set; }
        public string PromotionStatus { get; set; } = "Eligible";
        public DateTime AssessmentDate { get; set; }
        public string Status { get; set; } = "Unpaid";
    }
}