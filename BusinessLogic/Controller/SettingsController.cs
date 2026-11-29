using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class SettingsController
    {
        private readonly SettingsRepository _repo = new SettingsRepository();

        public string GetCurrentSchoolYear()
        {
            try { return _repo.GetCurrentSchoolYear(); }
            catch { return $"{DateTime.Now.Year}-{DateTime.Now.Year + 1}"; }
        }

        public string SetCurrentSchoolYear(string schoolYear)
        {
            if (string.IsNullOrWhiteSpace(schoolYear) || !Regex.IsMatch(schoolYear.Trim(), @"^\d{4}-\d{4}$"))
                return "Invalid School Year format. Use YYYY-YYYY (e.g., 2026-2027).";

            var parts = schoolYear.Trim().Split('-');
            if (int.Parse(parts[1]) != int.Parse(parts[0]) + 1)
                return "The end year must be exactly one year after the start year.";

            try
            {
                return _repo.SetCurrentSchoolYear(schoolYear.Trim()) ? "Success" : "Could not save Current School Year.";
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }
        }

        public decimal GetStandardEnrollmentFee()
        {
            try { return _repo.GetStandardEnrollmentFee(); }
            catch { return 2000.00m; }
        }

        public string SetStandardEnrollmentFee(decimal amount)
        {
            if (amount <= 0)
                return "Standard Enrollment Fee must be greater than zero.";

            try
            {
                return _repo.SetStandardEnrollmentFee(amount) ? "Success" : "Could not save Standard Enrollment Fee.";
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }
        }

        public List<GradeLevelFee> GetAllFees()
        {
            try { return _repo.GetAllFees(); }
            catch { return new List<GradeLevelFee>(); }
        }

        public string SaveFee(GradeLevelFee fee)
        {
            if (string.IsNullOrWhiteSpace(fee.GradeLevel)) return "Please select a Grade Level.";
            if (string.IsNullOrWhiteSpace(fee.SchoolYear) || !Regex.IsMatch(fee.SchoolYear.Trim(), @"^\d{4}-\d{4}$"))
                return "Please enter a valid School Year (YYYY-YYYY).";
            if (fee.TuitionFee < 0 || fee.MiscFee < 0) return "Fees cannot be negative.";

            try
            {
                fee.SchoolYear = fee.SchoolYear.Trim();
                return _repo.SaveFee(fee) ? "Success" : "Could not save fee.";
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }
        }

        public List<Discount> GetAllDiscounts()
        {
            try { return _repo.GetAllDiscounts(); }
            catch { return new List<Discount>(); }
        }

        public string SaveDiscount(Discount discount)
        {
            if (string.IsNullOrWhiteSpace(discount.DiscountName)) return "Discount Name is required.";
            if (discount.DiscountPercent < 0 || discount.DiscountPercent > 100)
                return "Discount Percent must be between 0 and 100.";

            try
            {
                discount.DiscountName = discount.DiscountName.Trim();
                return _repo.SaveDiscount(discount) ? "Success" : "Could not save discount.";
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }
        }
    }
}