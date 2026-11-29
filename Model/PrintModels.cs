using System;
using System.Collections.Generic;

namespace Model
{
    public class InstallmentScheduleItem
    {
        public string Label { get; set; } = "";
        public string DueDate { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public class InvoiceData
    {
        public int ReceiptId { get; set; }
        public string InvoiceNumber => $"INV-{ReceiptId:D6}";
        public DateTime PaymentDate { get; set; }
        public string StudentId { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string SchoolYear { get; set; } = "";
        public string GradeLevel { get; set; } = "";
        public string Section { get; set; } = "";
        public string PaymentMethod { get; set; } = "";
        public decimal AmountPaid { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal ChangeAmount { get; set; }
        public decimal TotalAssessment { get; set; }
        public decimal TotalPaidToDate { get; set; }
        public decimal RemainingBalance => Math.Max(0m, TotalAssessment - TotalPaidToDate);
        public string ProcessedBy { get; set; } = "";
        public string Status { get; set; } = "Active";
        public string VoidReason { get; set; } = "";
    }

    public class SoaPaymentLine
    {
        public int ReceiptId { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string ProcessedBy { get; set; } = "";
        public decimal AmountPaid { get; set; }
        public string Status { get; set; } = "Active";
    }

    public class SoaData
    {
        public StudentProfileDTO Profile { get; set; }
        public List<SoaPaymentLine> Payments { get; set; } = new List<SoaPaymentLine>();
        public List<InstallmentScheduleItem> Schedule { get; set; } = new List<InstallmentScheduleItem>();
    }

    public class CorData
    {
        public StudentProfileDTO Profile { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public List<Subject> Subjects { get; set; } = new List<Subject>();
        public List<InstallmentScheduleItem> Schedule { get; set; } = new List<InstallmentScheduleItem>();
    }
}