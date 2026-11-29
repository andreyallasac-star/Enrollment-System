using System;
using System.Collections.Generic;
using BusinessLogic.Repository;
using Model;
using System.Data;

namespace BusinessLogic.Controller
{
    public class PaymentController
    {
        private readonly PaymentRepository _paymentRepo = new PaymentRepository();

        public Assessment GetStudentAssessment(string studentId)
        {
            try { return _paymentRepo.GetStudentAssessment(studentId); }
            catch { return null; }
        }

        public Assessment GetLatestAssessment(string studentId)
        {
            try { return _paymentRepo.GetLatestAssessment(studentId); }
            catch { return null; }
        }

        public decimal GetTotalPaid(string studentId, int? assessmentId = null)
        {
            try { return _paymentRepo.GetTotalPaid(studentId, assessmentId); }
            catch { return 0m; }
        }

        public InvoiceData GetInvoiceDetails(int receiptId)
        {
            try { return _paymentRepo.GetInvoiceDetails(receiptId); }
            catch { return null; }
        }

        public List<SoaPaymentLine> GetPaymentsForAssessment(string studentId, int assessmentId)
        {
            try { return _paymentRepo.GetPaymentsForAssessment(studentId, assessmentId); }
            catch { return new List<SoaPaymentLine>(); }
        }

        public (bool Success, string Message) VoidPayment(int receiptId, string reason)
        {
            if (receiptId <= 0) return (false, "Invalid Receipt ID.");
            if (string.IsNullOrWhiteSpace(reason)) return (false, "Please provide a reason for voiding this payment.");
            try { return _paymentRepo.VoidPayment(receiptId, reason.Trim()); }
            catch (Exception ex) { return (false, "Database error: " + ex.Message); }
        }

        public (bool Success, string Message, int ReceiptId) ProcessPayment(Payment payment, decimal currentBalance, int assessmentId = 0)
        {
            if (string.IsNullOrWhiteSpace(payment.StudentId))
                return (false, "Please search for a student first.", 0);

            if (payment.AmountPaid <= 0)
                return (false, "Payment amount must be greater than zero.", 0);

            if (payment.AmountPaid > currentBalance)
                return (false, "Payment cannot exceed the current balance.", 0);

            if (payment.AmountTendered < payment.AmountPaid)
                return (false, "Cash Tendered cannot be less than the Payment Amount.", 0);

            if (string.IsNullOrWhiteSpace(payment.PaymentMethod))
                return (false, "Please select a payment method.", 0);

            try
            {
                if (!_paymentRepo.IsStudentActive(payment.StudentId))
                    return (false, "Cannot process payment for an inactive student. Activate them in Student Management first.", 0);

                payment.ChangeAmount = Math.Max(0m, payment.AmountTendered - payment.AmountPaid);
                int receiptId = _paymentRepo.ProcessPayment(payment, assessmentId);

                if (receiptId > 0)
                    return (true, "Payment successful!", receiptId);

                return (false, "Database error: Could not process payment.", 0);
            }
            catch (Exception ex)
            {
                return (false, "Payment error: " + ex.Message, 0);
            }
        }

        public DataTable GetPaymentHistory(string studentId)
        {
            try { return _paymentRepo.GetPaymentHistory(studentId); }
            catch { return new DataTable(); }
        }

        public DataTable SearchPaymentHistory(string studentId, string receiptId, DateTime dateFrom, DateTime dateTo)
        {
            try { return _paymentRepo.SearchPaymentHistory(studentId, receiptId, dateFrom, dateTo); }
            catch { return new DataTable(); }
        }
    }
}