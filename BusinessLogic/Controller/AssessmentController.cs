using System;
using System.Collections.Generic;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class AssessmentController
    {
        private readonly AssessmentRepository _assessmentRepo = new AssessmentRepository();
        private readonly EnrollmentRepository _enrollmentRepo = new EnrollmentRepository();

        public List<Discount> GetActiveDiscounts()
        {
            try { return _assessmentRepo.GetActiveDiscounts(); }
            catch { return new List<Discount>(); }
        }

        public (decimal TuitionFee, decimal MiscFee) GetGradeFees(string gradeLevel, string schoolYear)
        {
            try { return _assessmentRepo.GetGradeFees(gradeLevel, schoolYear); }
            catch { return (0m, 2500m); }
        }

        public decimal ComputeTuition(string gradeLevel, string schoolYear) => GetGradeFees(gradeLevel, schoolYear).TuitionFee;

        public (bool IsFull, int CurrentCount, int Capacity) GetSectionCapacity(string sectionCode)
        {
            if (string.IsNullOrWhiteSpace(sectionCode)) return (false, 0, 0);
            try { return _assessmentRepo.CheckSectionCapacityIncludingAssessments(sectionCode); }
            catch { return (false, 0, 0); }
        }

        public string SaveAssessment(Assessment assessment)
        {
            if (string.IsNullOrWhiteSpace(assessment.StudentId))
                return "Please enter a valid Student ID.";

            if (string.IsNullOrWhiteSpace(assessment.SchoolYear))
                return "Please select a School Year.";

            if (string.IsNullOrWhiteSpace(assessment.GradeLevel))
                return "Please select a valid Grade Level.";

            if (string.IsNullOrWhiteSpace(assessment.SectionCode))
                return "Please select an active Section.";

            if (assessment.PromotionStatus == "For Remedial")
                return "Assessment blocked: Student has 1-2 failed subjects and must complete remedial first.";

            if (assessment.PromotionStatus == "Graduate")
                return "This student has already completed Grade 10 (Junior High School).";

            if (assessment.OtherFee < 0 || assessment.DiscountAmount < 0 || assessment.TotalAssessment < 0)
                return "Fee and discount amounts cannot be negative.";

            if (assessment.TotalAssessment == 0 && assessment.DiscountAmount <= 0)
                return "Please compute fees before saving. Total Assessment must be greater than zero.";

            try
            {
                if (!_assessmentRepo.IsStudentActive(assessment.StudentId))
                    return "Cannot assess an inactive student. Please activate their account in Student Management first.";

                var balanceCheck = _enrollmentRepo.GetPreviousUnpaidBalance(assessment.StudentId, assessment.SchoolYear);
                if (balanceCheck.HasUnpaidBalance)
                    return $"Cannot assess student: unpaid balance of ₱{balanceCheck.RemainingBalance:N2} remains from School Year {balanceCheck.UnpaidSchoolYear}. Please settle it at the Cashier first.";

                if (_assessmentRepo.CheckAssessmentExists(assessment.StudentId, assessment.SchoolYear))
                    return $"This student already has an active assessment for School Year {assessment.SchoolYear}.";

                var cap = _assessmentRepo.CheckSectionCapacityIncludingAssessments(assessment.SectionCode);
                if (cap.Capacity > 0 && cap.IsFull)
                    return $"Section {assessment.SectionCode} is full ({cap.CurrentCount}/{cap.Capacity}). Please choose another section.";

                return _assessmentRepo.SaveAssessment(assessment) ? "Success" : "Database Error: Could not save assessment.";
            }
            catch (Exception ex)
            {
                return "Database error while saving assessment: " + ex.Message;
            }
        }
    }
}