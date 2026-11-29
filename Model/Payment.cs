using System;

namespace Model
{
    public class Payment
    {
        public int ReceiptId { get; set; }
        public string StudentId { get; set; } = "";
        public int? AssessmentId { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal ChangeAmount { get; set; }
        public string PaymentMethod { get; set; } = "";
        public DateTime PaymentDate { get; set; }
        public string ProcessedBy { get; set; } = "";
        public string Status { get; set; } = "Active";
        public string VoidReason { get; set; } = "";
    }
}