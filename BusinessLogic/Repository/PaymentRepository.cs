using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Model;
using System.Data;
using System.Configuration;

namespace BusinessLogic.Repository
{
    public class PaymentRepository
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["EnrollmentDB"].ConnectionString;

        public bool IsStudentActive(string studentId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM Students WHERE StudentId = @StudentId AND Status = 'Active'", conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public Assessment GetStudentAssessment(string studentId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT TOP 1 AssessmentId, SchoolYear, GradeLevel, SectionCode, TotalAssessment,
                                 PaymentPlan, EnrollmentFee, InstallmentCount, InstallmentAmount, Status
                    FROM Assessments
                    WHERE StudentId = @StudentId AND Status IN ('Unpaid', 'Partial')
                    ORDER BY AssessmentDate DESC", conn);

                cmd.Parameters.AddWithValue("@StudentId", studentId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Assessment
                        {
                            AssessmentId = (int)reader["AssessmentId"],
                            SchoolYear = reader["SchoolYear"].ToString(),
                            GradeLevel = reader["GradeLevel"] != DBNull.Value ? reader["GradeLevel"].ToString() : "",
                            SectionCode = reader["SectionCode"] != DBNull.Value ? reader["SectionCode"].ToString() : "",
                            TotalAssessment = (decimal)reader["TotalAssessment"],
                            PaymentPlan = reader["PaymentPlan"] != DBNull.Value ? reader["PaymentPlan"].ToString() : "Full Payment",
                            EnrollmentFee = reader["EnrollmentFee"] != DBNull.Value ? Convert.ToDecimal(reader["EnrollmentFee"]) : 0m,
                            InstallmentCount = reader["InstallmentCount"] != DBNull.Value ? Convert.ToInt32(reader["InstallmentCount"]) : 0,
                            InstallmentAmount = reader["InstallmentAmount"] != DBNull.Value ? Convert.ToDecimal(reader["InstallmentAmount"]) : 0m,
                            Status = reader["Status"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public Assessment GetLatestAssessment(string studentId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT TOP 1 AssessmentId, SchoolYear, GradeLevel, SectionCode, TotalAssessment,
                                 PaymentPlan, EnrollmentFee, InstallmentCount, InstallmentAmount, Status
                    FROM Assessments
                    WHERE StudentId = @StudentId AND Status <> 'Voided'
                    ORDER BY AssessmentDate DESC", conn);

                cmd.Parameters.AddWithValue("@StudentId", studentId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Assessment
                        {
                            AssessmentId = (int)reader["AssessmentId"],
                            SchoolYear = reader["SchoolYear"].ToString(),
                            GradeLevel = reader["GradeLevel"] != DBNull.Value ? reader["GradeLevel"].ToString() : "",
                            SectionCode = reader["SectionCode"] != DBNull.Value ? reader["SectionCode"].ToString() : "",
                            TotalAssessment = (decimal)reader["TotalAssessment"],
                            PaymentPlan = reader["PaymentPlan"] != DBNull.Value ? reader["PaymentPlan"].ToString() : "Full Payment",
                            EnrollmentFee = reader["EnrollmentFee"] != DBNull.Value ? Convert.ToDecimal(reader["EnrollmentFee"]) : 0m,
                            InstallmentCount = reader["InstallmentCount"] != DBNull.Value ? Convert.ToInt32(reader["InstallmentCount"]) : 0,
                            InstallmentAmount = reader["InstallmentAmount"] != DBNull.Value ? Convert.ToDecimal(reader["InstallmentAmount"]) : 0m,
                            Status = reader["Status"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public decimal GetTotalPaid(string studentId, int? assessmentId = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd;
                if (assessmentId.HasValue && assessmentId.Value > 0)
                {
                    cmd = new SqlCommand("SELECT ISNULL(SUM(AmountPaid), 0) FROM Payments WHERE AssessmentId = @AssessmentId AND ISNULL(Status, 'Active') = 'Active'", conn);
                    cmd.Parameters.AddWithValue("@AssessmentId", assessmentId.Value);
                }
                else
                {
                    cmd = new SqlCommand("SELECT ISNULL(SUM(AmountPaid), 0) FROM Payments WHERE StudentId = @StudentId AND ISNULL(Status, 'Active') = 'Active'", conn);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                }
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public int ProcessPayment(Payment payment, int assessmentId = 0)
        {
            int targetAssessmentId = assessmentId > 0 ? assessmentId : (payment.AssessmentId ?? 0);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (targetAssessmentId > 0)
                        {
                            using (var balCmd = new SqlCommand(@"
                                SELECT a.TotalAssessment - ISNULL((SELECT SUM(p.AmountPaid) FROM Payments p WHERE p.AssessmentId = a.AssessmentId AND ISNULL(p.Status, 'Active') = 'Active'), 0)
                                FROM Assessments a WITH (UPDLOCK, HOLDLOCK)
                                WHERE a.AssessmentId = @AssessmentId
                                  AND a.StudentId = @StudentId
                                  AND a.Status <> 'Voided'", conn, tx))
                            {
                                balCmd.Parameters.AddWithValue("@AssessmentId", targetAssessmentId);
                                balCmd.Parameters.AddWithValue("@StudentId", payment.StudentId);
                                var val = balCmd.ExecuteScalar();
                                if (val == null || val == DBNull.Value)
                                    throw new InvalidOperationException("Assessment does not belong to this student, is no longer active, or has been voided.");

                                decimal liveBalance = Convert.ToDecimal(val);
                                if (payment.AmountPaid > liveBalance)
                                    throw new InvalidOperationException($"Payment of ₱{payment.AmountPaid:N2} exceeds the live remaining balance of ₱{liveBalance:N2}.");
                            }
                        }

                        var cmd = new SqlCommand(@"
                            INSERT INTO Payments (StudentId, AssessmentId, AmountPaid, AmountTendered, ChangeAmount, PaymentMethod, ProcessedBy, PaymentDate, Status)
                            OUTPUT INSERTED.ReceiptId
                            VALUES (@StudentId, @AssessmentId, @AmountPaid, @AmountTendered, @ChangeAmount, @PaymentMethod, @ProcessedBy, GETDATE(), 'Active')", conn, tx);

                        cmd.Parameters.AddWithValue("@StudentId", payment.StudentId);
                        cmd.Parameters.AddWithValue("@AssessmentId", targetAssessmentId > 0 ? (object)targetAssessmentId : DBNull.Value);
                        cmd.Parameters.AddWithValue("@AmountPaid", payment.AmountPaid);
                        cmd.Parameters.AddWithValue("@AmountTendered", payment.AmountTendered > 0 ? payment.AmountTendered : payment.AmountPaid);
                        cmd.Parameters.AddWithValue("@ChangeAmount", payment.ChangeAmount);
                        cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);
                        cmd.Parameters.AddWithValue("@ProcessedBy", payment.ProcessedBy);

                        var result = cmd.ExecuteScalar();
                        int receiptId = result != null ? Convert.ToInt32(result) : 0;

                        if (receiptId > 0 && targetAssessmentId > 0)
                            RecalculateAssessmentStatus(conn, tx, targetAssessmentId);

                        tx.Commit();
                        return receiptId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public (bool Success, string Message) VoidPayment(int receiptId, string reason)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int assessmentId = 0;
                        string currentStatus = "";
                        using (var checkCmd = new SqlCommand("SELECT ISNULL(AssessmentId, 0) AS AssessmentId, ISNULL(Status, 'Active') AS Status FROM Payments WITH (UPDLOCK, HOLDLOCK) WHERE ReceiptId = @ReceiptId", conn, tx))
                        {
                            checkCmd.Parameters.AddWithValue("@ReceiptId", receiptId);
                            using (var r = checkCmd.ExecuteReader())
                            {
                                if (!r.Read())
                                {
                                    tx.Rollback();
                                    return (false, "Receipt not found.");
                                }
                                assessmentId = Convert.ToInt32(r["AssessmentId"]);
                                currentStatus = r["Status"].ToString();
                            }
                        }

                        if (currentStatus == "Voided")
                        {
                            tx.Rollback();
                            return (false, $"Receipt #{receiptId} has already been voided.");
                        }

                        using (var voidCmd = new SqlCommand("UPDATE Payments SET Status = 'Voided', VoidReason = @Reason WHERE ReceiptId = @ReceiptId", conn, tx))
                        {
                            voidCmd.Parameters.AddWithValue("@Reason", reason);
                            voidCmd.Parameters.AddWithValue("@ReceiptId", receiptId);
                            voidCmd.ExecuteNonQuery();
                        }

                        if (assessmentId > 0)
                            RecalculateAssessmentStatus(conn, tx, assessmentId);

                        tx.Commit();
                        return (true, $"Payment Receipt #{receiptId} has been voided and the student's balance was recalculated.");
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        return (false, "Database error while voiding payment: " + ex.Message);
                    }
                }
            }
        }

        private void RecalculateAssessmentStatus(SqlConnection conn, SqlTransaction tx, int assessmentId)
        {
            var updateCmd = new SqlCommand(@"
                DECLARE @TotalPaid DECIMAL(18,2) = (SELECT ISNULL(SUM(AmountPaid), 0) FROM Payments WHERE AssessmentId = @AssessmentId AND ISNULL(Status, 'Active') = 'Active');
                UPDATE Assessments
                SET Status = CASE
                    WHEN @TotalPaid >= TotalAssessment THEN 'Paid'
                    WHEN @TotalPaid > 0 THEN 'Partial'
                    ELSE 'Unpaid'
                END
                WHERE AssessmentId = @AssessmentId AND Status <> 'Voided';", conn, tx);
            updateCmd.Parameters.AddWithValue("@AssessmentId", assessmentId);
            updateCmd.ExecuteNonQuery();
        }

        public InvoiceData GetInvoiceDetails(int receiptId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT
                        p.ReceiptId, p.PaymentDate, p.StudentId,
                        s.FirstName + ' ' + ISNULL(s.MiddleName + ' ', '') + s.LastName AS StudentName,
                        ISNULL(a.SchoolYear, 'N/A') AS SchoolYear,
                        ISNULL(a.GradeLevel, ISNULL(sec.GradeLevel, 'N/A')) AS GradeLevel,
                        ISNULL(sec.SectionName, 'N/A') AS Section,
                        p.PaymentMethod, p.AmountPaid,
                        ISNULL(p.AmountTendered, p.AmountPaid) AS AmountTendered,
                        ISNULL(p.ChangeAmount, 0) AS ChangeAmount,
                        ISNULL(p.Status, 'Active') AS Status,
                        ISNULL(p.VoidReason, '') AS VoidReason,
                        ISNULL(a.TotalAssessment, p.AmountPaid) AS TotalAssessment,
                        ISNULL((SELECT SUM(p2.AmountPaid) FROM Payments p2 WHERE p2.AssessmentId = p.AssessmentId AND p2.ReceiptId <= p.ReceiptId AND ISNULL(p2.Status, 'Active') = 'Active'), 0) AS TotalPaidToDate,
                        p.ProcessedBy
                    FROM Payments p
                    INNER JOIN Students s ON p.StudentId = s.StudentId
                    LEFT JOIN Assessments a ON p.AssessmentId = a.AssessmentId
                    LEFT JOIN Sections sec ON a.SectionCode = sec.SectionCode
                    WHERE p.ReceiptId = @ReceiptId";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReceiptId", receiptId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            return new InvoiceData
                            {
                                ReceiptId = Convert.ToInt32(r["ReceiptId"]),
                                PaymentDate = Convert.ToDateTime(r["PaymentDate"]),
                                StudentId = r["StudentId"].ToString(),
                                StudentName = r["StudentName"].ToString(),
                                SchoolYear = r["SchoolYear"].ToString(),
                                GradeLevel = r["GradeLevel"].ToString(),
                                Section = r["Section"].ToString(),
                                PaymentMethod = r["PaymentMethod"].ToString(),
                                AmountPaid = Convert.ToDecimal(r["AmountPaid"]),
                                AmountTendered = Convert.ToDecimal(r["AmountTendered"]),
                                ChangeAmount = Convert.ToDecimal(r["ChangeAmount"]),
                                Status = r["Status"].ToString(),
                                VoidReason = r["VoidReason"].ToString(),
                                TotalAssessment = Convert.ToDecimal(r["TotalAssessment"]),
                                TotalPaidToDate = Convert.ToDecimal(r["TotalPaidToDate"]),
                                ProcessedBy = r["ProcessedBy"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<SoaPaymentLine> GetPaymentsForAssessment(string studentId, int assessmentId)
        {
            var list = new List<SoaPaymentLine>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = assessmentId > 0
                    ? "SELECT ReceiptId, PaymentDate, PaymentMethod, ProcessedBy, AmountPaid, ISNULL(Status, 'Active') AS Status FROM Payments WHERE AssessmentId = @AssessmentId ORDER BY PaymentDate ASC, ReceiptId ASC"
                    : "SELECT ReceiptId, PaymentDate, PaymentMethod, ProcessedBy, AmountPaid, ISNULL(Status, 'Active') AS Status FROM Payments WHERE StudentId = @StudentId ORDER BY PaymentDate ASC, ReceiptId ASC";

                using (var cmd = new SqlCommand(query, conn))
                {
                    if (assessmentId > 0) cmd.Parameters.AddWithValue("@AssessmentId", assessmentId);
                    else cmd.Parameters.AddWithValue("@StudentId", studentId);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new SoaPaymentLine
                            {
                                ReceiptId = Convert.ToInt32(r["ReceiptId"]),
                                PaymentDate = Convert.ToDateTime(r["PaymentDate"]),
                                PaymentMethod = r["PaymentMethod"].ToString(),
                                ProcessedBy = r["ProcessedBy"].ToString(),
                                AmountPaid = Convert.ToDecimal(r["AmountPaid"]),
                                Status = r["Status"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public DataTable GetPaymentHistory(string studentId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT PaymentDate, PaymentMethod, AmountPaid, ReceiptId, ISNULL(Status, 'Active') AS Status FROM Payments WHERE StudentId = @StudentId ORDER BY PaymentDate DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable SearchPaymentHistory(string studentId, string receiptId, DateTime dateFrom, DateTime dateTo)
        {
            int? parsedReceiptId = null;
            if (!string.IsNullOrWhiteSpace(receiptId))
            {
                string cleaned = receiptId.Trim();
                if (cleaned.StartsWith("INV-", StringComparison.OrdinalIgnoreCase))
                    cleaned = cleaned.Substring(4);

                if (int.TryParse(cleaned, out int validId) && validId > 0)
                    parsedReceiptId = validId;
                else
                    return new DataTable();
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SearchPaymentHistory", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DateFrom", dateFrom.Date);
                    cmd.Parameters.AddWithValue("@DateTo", dateTo.Date);
                    cmd.Parameters.AddWithValue("@StudentId", string.IsNullOrWhiteSpace(studentId) ? (object)DBNull.Value : studentId.Trim());
                    cmd.Parameters.AddWithValue("@ReceiptId", parsedReceiptId.HasValue ? (object)parsedReceiptId.Value : DBNull.Value);

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}