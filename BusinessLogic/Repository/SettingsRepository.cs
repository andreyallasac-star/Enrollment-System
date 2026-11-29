using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class SettingsRepository
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["EnrollmentDB"].ConnectionString;

        public string GetCurrentSchoolYear()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT SettingValue FROM SchoolSettings WHERE SettingKey = 'CurrentSchoolYear'", conn))
                    {
                        var val = cmd.ExecuteScalar();
                        if (val != null && val != DBNull.Value && !string.IsNullOrWhiteSpace(val.ToString()))
                            return val.ToString();
                    }
                }
            }
            catch { }
            return $"{DateTime.Now.Year}-{DateTime.Now.Year + 1}";
        }

        public bool SetCurrentSchoolYear(string schoolYear)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    IF EXISTS (SELECT 1 FROM SchoolSettings WHERE SettingKey = 'CurrentSchoolYear')
                        UPDATE SchoolSettings SET SettingValue = @SY WHERE SettingKey = 'CurrentSchoolYear'
                    ELSE
                        INSERT INTO SchoolSettings (SettingKey, SettingValue) VALUES ('CurrentSchoolYear', @SY)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SY", schoolYear);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public decimal GetStandardEnrollmentFee()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT SettingValue FROM SchoolSettings WHERE SettingKey = 'StandardEnrollmentFee'", conn))
                    {
                        var val = cmd.ExecuteScalar();
                        if (val != null && val != DBNull.Value &&
                            decimal.TryParse(val.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal fee) &&
                            fee > 0)
                        {
                            return fee;
                        }
                    }
                }
            }
            catch { }
            return 2000.00m;
        }

        public bool SetStandardEnrollmentFee(decimal amount)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    IF EXISTS (SELECT 1 FROM SchoolSettings WHERE SettingKey = 'StandardEnrollmentFee')
                        UPDATE SchoolSettings SET SettingValue = @Val WHERE SettingKey = 'StandardEnrollmentFee'
                    ELSE
                        INSERT INTO SchoolSettings (SettingKey, SettingValue) VALUES ('StandardEnrollmentFee', @Val)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Val", amount.ToString("F2", CultureInfo.InvariantCulture));
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<GradeLevelFee> GetAllFees()
        {
            var list = new List<GradeLevelFee>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT FeeId, GradeLevel, SchoolYear, TuitionFee, ISNULL(MiscFee, 2500.00) AS MiscFee FROM GradeLevelFees ORDER BY SchoolYear DESC, GradeLevel ASC", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new GradeLevelFee
                        {
                            FeeId = Convert.ToInt32(r["FeeId"]),
                            GradeLevel = r["GradeLevel"].ToString(),
                            SchoolYear = r["SchoolYear"].ToString(),
                            TuitionFee = Convert.ToDecimal(r["TuitionFee"]),
                            MiscFee = Convert.ToDecimal(r["MiscFee"])
                        });
                    }
                }
            }
            return list;
        }

        public bool SaveFee(GradeLevelFee fee)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    IF EXISTS (SELECT 1 FROM GradeLevelFees WHERE GradeLevel = @GradeLevel AND SchoolYear = @SchoolYear)
                        UPDATE GradeLevelFees SET TuitionFee = @TuitionFee, MiscFee = @MiscFee WHERE GradeLevel = @GradeLevel AND SchoolYear = @SchoolYear
                    ELSE
                        INSERT INTO GradeLevelFees (GradeLevel, SchoolYear, TuitionFee, MiscFee) VALUES (@GradeLevel, @SchoolYear, @TuitionFee, @MiscFee)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@GradeLevel", fee.GradeLevel);
                    cmd.Parameters.AddWithValue("@SchoolYear", fee.SchoolYear);
                    cmd.Parameters.AddWithValue("@TuitionFee", fee.TuitionFee);
                    cmd.Parameters.AddWithValue("@MiscFee", fee.MiscFee);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Discount> GetAllDiscounts()
        {
            var list = new List<Discount>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT DiscountId, DiscountName, DiscountPercent, IsActive FROM Discounts ORDER BY DiscountPercent ASC, DiscountName ASC", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Discount
                        {
                            DiscountId = Convert.ToInt32(r["DiscountId"]),
                            DiscountName = r["DiscountName"].ToString(),
                            DiscountPercent = Convert.ToDecimal(r["DiscountPercent"]),
                            IsActive = Convert.ToBoolean(r["IsActive"])
                        });
                    }
                }
            }
            return list;
        }

        public bool SaveDiscount(Discount discount)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = discount.DiscountId > 0
                    ? "UPDATE Discounts SET DiscountName = @Name, DiscountPercent = @Percent, IsActive = @Active WHERE DiscountId = @Id"
                    : @"IF EXISTS (SELECT 1 FROM Discounts WHERE DiscountName = @Name)
                            UPDATE Discounts SET DiscountPercent = @Percent, IsActive = @Active WHERE DiscountName = @Name
                        ELSE
                            INSERT INTO Discounts (DiscountName, DiscountPercent, IsActive) VALUES (@Name, @Percent, @Active)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (discount.DiscountId > 0) cmd.Parameters.AddWithValue("@Id", discount.DiscountId);
                    cmd.Parameters.AddWithValue("@Name", discount.DiscountName);
                    cmd.Parameters.AddWithValue("@Percent", discount.DiscountPercent);
                    cmd.Parameters.AddWithValue("@Active", discount.IsActive);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}