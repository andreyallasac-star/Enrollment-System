using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Model;
using System.Configuration;

namespace BusinessLogic.Repository
{
    public class AssessmentRepository
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["EnrollmentDB"].ConnectionString;

        public List<Discount> GetActiveDiscounts()
        {
            var discounts = new List<Discount>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT DiscountId, DiscountName, DiscountPercent, IsActive FROM Discounts WHERE IsActive = 1 ORDER BY DiscountPercent ASC, DiscountName ASC", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        discounts.Add(new Discount
                        {
                            DiscountId = Convert.ToInt32(reader["DiscountId"]),
                            DiscountName = reader["DiscountName"].ToString(),
                            DiscountPercent = Convert.ToDecimal(reader["DiscountPercent"]),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return discounts;
        }

        public (decimal TuitionFee, decimal MiscFee) GetGradeFees(string gradeLevel, string schoolYear)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT TuitionFee, ISNULL(MiscFee, 2500.00) AS MiscFee FROM GradeLevelFees WHERE GradeLevel = @GradeLevel AND SchoolYear = @SchoolYear", conn);
                cmd.Parameters.AddWithValue("@GradeLevel", gradeLevel);
                cmd.Parameters.AddWithValue("@SchoolYear", schoolYear);

                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return (Convert.ToDecimal(r["TuitionFee"]), Convert.ToDecimal(r["MiscFee"]));
                }

                var fallbackCmd = new SqlCommand(
                    "SELECT TOP 1 TuitionFee, ISNULL(MiscFee, 2500.00) AS MiscFee FROM GradeLevelFees WHERE GradeLevel = @GradeLevel ORDER BY SchoolYear DESC, FeeId DESC", conn);
                fallbackCmd.Parameters.AddWithValue("@GradeLevel", gradeLevel);

                using (var fr = fallbackCmd.ExecuteReader())
                {
                    if (fr.Read())
                        return (Convert.ToDecimal(fr["TuitionFee"]), Convert.ToDecimal(fr["MiscFee"]));
                }
            }
            return (0.00m, 2500.00m);
        }

        public decimal GetTuitionFee(string gradeLevel, string schoolYear) => GetGradeFees(gradeLevel, schoolYear).TuitionFee;

        public bool SaveAssessment(Assessment assessment)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO Assessments (
                        StudentId, SchoolYear, GradeLevel, SectionCode, TuitionFee, OtherFee,
                        DiscountName, DiscountAmount, TotalAssessment,
                        PaymentPlan, EnrollmentFee, InstallmentCount, InstallmentAmount, PromotionStatus, Status
                    )
                    VALUES (
                        @StudentId, @SchoolYear, @GradeLevel, @SectionCode, @TuitionFee, @OtherFee,
                        @DiscountName, @DiscountAmount, @TotalAssessment,
                        @PaymentPlan, @EnrollmentFee, @InstallmentCount, @InstallmentAmount, @PromotionStatus, @Status
                    )", conn);

                string initialStatus = assessment.TotalAssessment <= 0 ? "Paid" : "Unpaid";

                cmd.Parameters.AddWithValue("@StudentId", assessment.StudentId);
                cmd.Parameters.AddWithValue("@SchoolYear", assessment.SchoolYear);
                cmd.Parameters.AddWithValue("@GradeLevel", string.IsNullOrWhiteSpace(assessment.GradeLevel) ? (object)DBNull.Value : assessment.GradeLevel);
                cmd.Parameters.AddWithValue("@SectionCode", string.IsNullOrWhiteSpace(assessment.SectionCode) ? (object)DBNull.Value : assessment.SectionCode);
                cmd.Parameters.AddWithValue("@TuitionFee", assessment.TuitionFee);
                cmd.Parameters.AddWithValue("@OtherFee", assessment.OtherFee);
                cmd.Parameters.AddWithValue("@DiscountName", string.IsNullOrWhiteSpace(assessment.DiscountName) ? "None" : assessment.DiscountName);
                cmd.Parameters.AddWithValue("@DiscountAmount", assessment.DiscountAmount);
                cmd.Parameters.AddWithValue("@TotalAssessment", assessment.TotalAssessment);
                cmd.Parameters.AddWithValue("@PaymentPlan", string.IsNullOrWhiteSpace(assessment.PaymentPlan) ? "Full Payment" : assessment.PaymentPlan);
                cmd.Parameters.AddWithValue("@EnrollmentFee", assessment.EnrollmentFee);
                cmd.Parameters.AddWithValue("@InstallmentCount", assessment.InstallmentCount);
                cmd.Parameters.AddWithValue("@InstallmentAmount", assessment.InstallmentAmount);
                cmd.Parameters.AddWithValue("@PromotionStatus", string.IsNullOrWhiteSpace(assessment.PromotionStatus) ? "Eligible" : assessment.PromotionStatus);
                cmd.Parameters.AddWithValue("@Status", initialStatus);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CheckAssessmentExists(string studentId, string schoolYear)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT COUNT(1) FROM Assessments WHERE StudentId = @StudentId AND SchoolYear = @SchoolYear AND Status <> 'Voided'", conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@SchoolYear", schoolYear);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool IsStudentActive(string studentId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(1) FROM Students WHERE StudentId = @StudentId AND Status = 'Active'", conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public (bool IsFull, int CurrentCount, int Capacity) CheckSectionCapacityIncludingAssessments(string sectionCode)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT s.Capacity,
                           (SELECT COUNT(DISTINCT StudentId) FROM (
                               SELECT StudentId FROM Enrollments WHERE SectionCode = s.SectionCode AND Status = 'Enrolled'
                               UNION
                               SELECT StudentId FROM Assessments WHERE SectionCode = s.SectionCode AND Status <> 'Voided'
                           ) combined) AS CurrentCount
                    FROM Sections s
                    WHERE s.SectionCode = @SectionCode";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SectionCode", sectionCode);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            int cap = Convert.ToInt32(r["Capacity"]);
                            int cnt = Convert.ToInt32(r["CurrentCount"]);
                            return (cnt >= cap, cnt, cap);
                        }
                    }
                }
            }
            return (false, 0, 0);
        }
    }
}