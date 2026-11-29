using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class AcademicRecordRepository
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["EnrollmentDB"].ConnectionString;

        public List<Subject> GetSubjectsByGrade(string gradeLevel)
        {
            var list = new List<Subject>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT SubjectId, SubjectCode, SubjectName, GradeLevel FROM Subjects WHERE GradeLevel = @GradeLevel ORDER BY SubjectId ASC", conn))
                {
                    cmd.Parameters.AddWithValue("@GradeLevel", gradeLevel);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Subject
                            {
                                SubjectId = Convert.ToInt32(r["SubjectId"]),
                                SubjectCode = r["SubjectCode"].ToString(),
                                SubjectName = r["SubjectName"].ToString(),
                                GradeLevel = r["GradeLevel"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public List<StudentGrade> GetGradesForStudent(string studentId, string gradeLevel, string schoolYear)
        {
            var list = new List<StudentGrade>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT s.SubjectId, s.SubjectCode, s.SubjectName, s.GradeLevel,
                           ISNULL(g.GradeRecordId, 0) AS GradeRecordId,
                           ISNULL(g.FinalRating, 0) AS FinalRating,
                           g.RemedialRating,
                           ISNULL(g.Remarks, '') AS Remarks
                    FROM Subjects s
                    LEFT JOIN StudentGrades g
                      ON g.SubjectId = s.SubjectId AND g.StudentId = @StudentId AND g.SchoolYear = @SchoolYear
                    WHERE s.GradeLevel = @GradeLevel
                    ORDER BY s.SubjectId ASC";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@GradeLevel", gradeLevel);
                    cmd.Parameters.AddWithValue("@SchoolYear", schoolYear);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new StudentGrade
                            {
                                GradeRecordId = Convert.ToInt32(r["GradeRecordId"]),
                                StudentId = studentId,
                                SubjectId = Convert.ToInt32(r["SubjectId"]),
                                SubjectCode = r["SubjectCode"].ToString(),
                                SubjectName = r["SubjectName"].ToString(),
                                GradeLevel = r["GradeLevel"].ToString(),
                                SchoolYear = schoolYear,
                                FinalRating = Convert.ToDecimal(r["FinalRating"]),
                                RemedialRating = r["RemedialRating"] != DBNull.Value ? Convert.ToDecimal(r["RemedialRating"]) : (decimal?)null,
                                Remarks = r["Remarks"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public bool SaveStudentGrades(string studentId, string schoolYear, List<StudentGrade> grades)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var g in grades)
                        {
                            string sql = @"
                                IF EXISTS (SELECT 1 FROM StudentGrades WHERE StudentId = @StudentId AND SubjectId = @SubjectId AND SchoolYear = @SchoolYear)
                                    UPDATE StudentGrades
                                    SET FinalRating = @FinalRating, RemedialRating = @RemedialRating, Remarks = @Remarks, DateRecorded = GETDATE()
                                    WHERE StudentId = @StudentId AND SubjectId = @SubjectId AND SchoolYear = @SchoolYear
                                ELSE
                                    INSERT INTO StudentGrades (StudentId, SubjectId, SchoolYear, FinalRating, RemedialRating, Remarks)
                                    VALUES (@StudentId, @SubjectId, @SchoolYear, @FinalRating, @RemedialRating, @Remarks)";

                            using (var cmd = new SqlCommand(sql, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@StudentId", studentId);
                                cmd.Parameters.AddWithValue("@SubjectId", g.SubjectId);
                                cmd.Parameters.AddWithValue("@SchoolYear", schoolYear);
                                cmd.Parameters.AddWithValue("@FinalRating", g.FinalRating);
                                cmd.Parameters.AddWithValue("@RemedialRating", g.RemedialRating.HasValue ? (object)g.RemedialRating.Value : DBNull.Value);
                                cmd.Parameters.AddWithValue("@Remarks", g.Remarks);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<StudentGrade> GetLatestCompletedGradeSet(string studentId)
        {
            var list = new List<StudentGrade>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string findLatest = @"
                    SELECT TOP 1 g.SchoolYear, s.GradeLevel
                    FROM StudentGrades g
                    INNER JOIN Subjects s ON s.SubjectId = g.SubjectId
                    WHERE g.StudentId = @StudentId
                    ORDER BY g.SchoolYear DESC,
                             CASE s.GradeLevel WHEN 'Grade 10' THEN 10 WHEN 'Grade 9' THEN 9 WHEN 'Grade 8' THEN 8 ELSE 7 END DESC";

                string latestSY = null;
                string latestGrade = null;
                using (var cmd = new SqlCommand(findLatest, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            latestSY = r["SchoolYear"].ToString();
                            latestGrade = r["GradeLevel"].ToString();
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(latestSY) || string.IsNullOrWhiteSpace(latestGrade))
                    return list;

                return GetGradesForStudent(studentId, latestGrade, latestSY);
            }
        }
    }
}