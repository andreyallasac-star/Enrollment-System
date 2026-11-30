using System;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class EnrollmentController
    {
        private readonly EnrollmentRepository _enrollmentRepo = new EnrollmentRepository();
        private readonly PaymentRepository _paymentRepo = new PaymentRepository();

        public (bool IsFull, int CurrentCount, int Capacity) GetSectionCapacity(string sectionCode)
        {
            if (string.IsNullOrWhiteSpace(sectionCode)) return (false, 0, 0);
            try { return _enrollmentRepo.CheckSectionCapacity(sectionCode); }
            catch { return (false, 0, 0); }
        }

        public Enrollment GetActiveEnrollment(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId)) return null;
            try { return _enrollmentRepo.GetActiveEnrollment(studentId); }
            catch { return null; }
        }

        public (bool Eligible, string StatusText, Assessment Assessment, decimal TotalPaid) CheckEnrollmentEligibility(string studentId)
        {
            try
            {
                var assessment = _paymentRepo.GetLatestAssessment(studentId);
                if (assessment == null)
                    return (false, "NOT ASSESSED —\nAssess student first", null, 0m);

                decimal paid = _paymentRepo.GetTotalPaid(studentId, assessment.AssessmentId);

                if (assessment.Status == "Paid" || assessment.TotalAssessment <= 0)
                    return (true, $"PAID (₱{paid:N2}) — Eligible to Enroll", assessment, paid);

                if (assessment.PaymentPlan.StartsWith("Installment"))
                {
                    decimal minRequired = assessment.EnrollmentFee > 0 ? assessment.EnrollmentFee : InstallmentHelper.StandardEnrollmentFee;
                    if (paid >= minRequired)
                        return (true, $"PARTIAL (₱{paid:N2} paid / Min. ₱{minRequired:N2}) — Eligible", assessment, paid);

                    return (false, $"UNPAID — Pay Enrollment Fee (₱{minRequired:N2}) at Cashier first", assessment, paid);
                }

                return (false, $"UNPAID (Full Payment ₱{assessment.TotalAssessment:N2} required at Cashier)", assessment, paid);
            }
            catch (Exception ex)
            {
                return (false, "Error checking payment: " + ex.Message, null, 0m);
            }
        }

        public (bool Success, string Message) CancelEnrollment(string studentId, string reason)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                return (false, "Please search for an enrolled student first.");
            if (string.IsNullOrWhiteSpace(reason))
                return (false, "Please provide a cancellation reason.");

            return _enrollmentRepo.CancelEnrollment(studentId.Trim(), reason.Trim());
        }

        public string EnrollStudent(Enrollment enrollment)
        {
            if (string.IsNullOrWhiteSpace(enrollment.StudentId))
                return "Student ID is required. Please search for a student first.";

            try
            {
                string studentStatus = _enrollmentRepo.GetStudentStatus(enrollment.StudentId);
                if (studentStatus == "Inactive")
                    return "Cannot enroll an inactive student. Activate them in Student Management first.";

                if (!_enrollmentRepo.HasGuardianInfo(enrollment.StudentId))
                    return "Guardian information is required before enrolling. Please update Guardian details in Student Management.";

                var elig = CheckEnrollmentEligibility(enrollment.StudentId);
                if (!elig.Eligible || elig.Assessment == null)
                    return $"Cannot enroll student: {elig.StatusText}";

                enrollment.SchoolYear = elig.Assessment.SchoolYear;
                enrollment.SectionCode = elig.Assessment.SectionCode;
                enrollment.AssessedFee = elig.Assessment.TotalAssessment;

                if (string.IsNullOrWhiteSpace(enrollment.SectionCode))
                    return "No section is assigned on this student's assessment.";

                if (_enrollmentRepo.IsStudentAlreadyEnrolled(enrollment.StudentId, enrollment.SchoolYear))
                    return $"Student {enrollment.StudentId} is already enrolled for School Year {enrollment.SchoolYear}.";

                var capacityCheck = _enrollmentRepo.CheckSectionCapacity(enrollment.SectionCode);
                if (capacityCheck.Capacity > 0 && capacityCheck.IsFull)
                    return $"Section {enrollment.SectionCode} is full ({capacityCheck.CurrentCount}/{capacityCheck.Capacity}).";

                return _enrollmentRepo.EnrollStudent(enrollment) ? "Success" : "Database error: Could not enroll student.";
            }
            catch (Exception ex)
            {
                return "Database error while enrolling student: " + ex.Message;
            }
        }
    }
}