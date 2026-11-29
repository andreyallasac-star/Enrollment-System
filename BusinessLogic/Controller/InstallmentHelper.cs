using System;
using System.Collections.Generic;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public static class InstallmentHelper
    {
        public static decimal StandardEnrollmentFee
        {
            get
            {
                try { return new SettingsRepository().GetStandardEnrollmentFee(); }
                catch { return 2000.00m; }
            }
        }

        public static (decimal EnrollmentFee, int InstallmentCount, decimal InstallmentAmount, string SummaryText) ComputePlan(decimal totalAssessment, string paymentPlan)
        {
            if (totalAssessment <= 0)
                return (0m, 0, 0m, "Fully Covered by Discount (₱0.00 due)");

            decimal stdDown = StandardEnrollmentFee;

            if (paymentPlan == "Installment - Quarterly")
            {
                decimal down = Math.Min(stdDown, totalAssessment);
                decimal remaining = Math.Max(0m, totalAssessment - down);
                decimal perQuarter = Math.Round(remaining / 4m, 2);
                return (down, 4, perQuarter, $"Enrollment Fee: ₱{down:N2}\n                          4 Quarterly: ₱{perQuarter:N2}/qtr");
            }

            if (paymentPlan == "Installment - Monthly")
            {
                decimal down = Math.Min(stdDown, totalAssessment);
                decimal remaining = Math.Max(0m, totalAssessment - down);
                decimal perMonth = Math.Round(remaining / 10m, 2);
                return (down, 10, perMonth, $"Enrollment Fee: ₱{down:N2}\n                          10 Monthly: ₱{perMonth:N2}/mo");
            }

            return (totalAssessment, 1, totalAssessment, $"Full Payment Due Upon Enrollment: ₱{totalAssessment:N2}");
        }

        public static List<InstallmentScheduleItem> BuildSchedule(string schoolYear, decimal totalAssessment, string paymentPlan, decimal enrollmentFee, int installmentCount, decimal installmentAmount)
        {
            var items = new List<InstallmentScheduleItem>();
            if (totalAssessment <= 0) return items;

            int startYear = DateTime.Now.Year;
            if (!string.IsNullOrWhiteSpace(schoolYear) && schoolYear.Contains("-"))
            {
                int.TryParse(schoolYear.Split('-')[0], out startYear);
                if (startYear < 2000) startYear = DateTime.Now.Year;
            }

            if (paymentPlan == "Installment - Quarterly" && installmentCount > 0)
            {
                items.Add(new InstallmentScheduleItem { Label = "Enrollment / Downpayment Fee", DueDate = "Upon Enrollment", Amount = enrollmentFee });
                string[] dates = { $"Aug 15, {startYear}", $"Oct 15, {startYear}", $"Jan 15, {startYear + 1}", $"Mar 15, {startYear + 1}" };
                decimal running = enrollmentFee;
                for (int i = 0; i < 4; i++)
                {
                    decimal amt = (i == 3) ? Math.Max(0m, totalAssessment - running) : installmentAmount;
                    running += amt;
                    items.Add(new InstallmentScheduleItem { Label = $"Quarter {i + 1} Payment", DueDate = dates[i], Amount = amt });
                }
            }
            else if (paymentPlan == "Installment - Monthly" && installmentCount > 0)
            {
                items.Add(new InstallmentScheduleItem { Label = "Enrollment / Downpayment Fee", DueDate = "Upon Enrollment", Amount = enrollmentFee });
                DateTime firstMonth = new DateTime(startYear, 6, 15);
                decimal running = enrollmentFee;
                for (int i = 0; i < 10; i++)
                {
                    decimal amt = (i == 9) ? Math.Max(0m, totalAssessment - running) : installmentAmount;
                    running += amt;
                    items.Add(new InstallmentScheduleItem { Label = $"Month {i + 1} Payment", DueDate = firstMonth.AddMonths(i).ToString("MMM dd, yyyy"), Amount = amt });
                }
            }
            else
            {
                items.Add(new InstallmentScheduleItem { Label = "Full Tuition & Misc Payment", DueDate = "Upon Enrollment", Amount = totalAssessment });
            }

            return items;
        }
    }
}