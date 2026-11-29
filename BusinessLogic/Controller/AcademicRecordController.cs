using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLogic.Repository;
using Model;

namespace BusinessLogic.Controller
{
    public class AcademicRecordController
    {
        private readonly AcademicRecordRepository _repo = new AcademicRecordRepository();

        public List<Subject> GetSubjectsByGrade(string gradeLevel)
        {
            try { return _repo.GetSubjectsByGrade(gradeLevel); }
            catch { return new List<Subject>(); }
        }

        public List<StudentGrade> GetGradesForStudent(string studentId, string gradeLevel, string schoolYear)
        {
            try { return _repo.GetGradesForStudent(studentId, gradeLevel, schoolYear); }
            catch { return new List<StudentGrade>(); }
        }

        public AcademicStandingDTO EvaluateGrades(List<StudentGrade> grades, string gradeCompleted, string schoolYear)
        {
            var result = new AcademicStandingDTO
            {
                LastGradeLevel = gradeCompleted ?? "",
                LastSchoolYear = schoolYear ?? ""
            };

            if (grades == null || grades.Count == 0 || grades.All(g => g.FinalRating <= 0))
            {
                result.HasRecords = false;
                result.PromotionStatus = "No Records";
                return result;
            }

            result.HasRecords = true;
            var rated = grades.Where(g => g.FinalRating > 0).ToList();
            result.GeneralAverage = rated.Count > 0 ? Math.Round(rated.Average(g => g.EffectiveRating), 2) : 0m;

            var failed = rated.Where(g => g.EffectiveRating < 75m).ToList();
            result.FailedCount = failed.Count;
            result.FailedSubjects = failed.Select(f => $"{f.SubjectCode} - {f.SubjectName} ({f.EffectiveRating:0.##})").ToList();

            if (failed.Count == 0)
            {
                if (gradeCompleted == "Grade 10")
                {
                    result.PromotionStatus = "Graduate";
                    result.EligibleGradeLevel = "Completed JHS";
                }
                else
                {
                    result.PromotionStatus = "Promoted";
                    result.EligibleGradeLevel = GetNextGrade(gradeCompleted);
                }
            }
            else if (failed.Count <= 2)
            {
                result.PromotionStatus = "For Remedial";
                result.EligibleGradeLevel = "";
            }
            else
            {
                result.PromotionStatus = "Retained";
                result.EligibleGradeLevel = gradeCompleted;
            }

            return result;
        }

        public AcademicStandingDTO GetLatestAcademicStanding(string studentId)
        {
            try
            {
                var latest = _repo.GetLatestCompletedGradeSet(studentId);
                if (latest == null || latest.Count == 0)
                    return new AcademicStandingDTO { HasRecords = false, PromotionStatus = "No Records" };

                return EvaluateGrades(latest, latest[0].GradeLevel, latest[0].SchoolYear);
            }
            catch
            {
                return new AcademicStandingDTO { HasRecords = false, PromotionStatus = "No Records" };
            }
        }

        public string SaveStudentGrades(string studentId, string schoolYear, List<StudentGrade> grades)
        {
            if (string.IsNullOrWhiteSpace(studentId)) return "Please search for a student first.";
            if (string.IsNullOrWhiteSpace(schoolYear)) return "Please select a School Year.";
            if (grades == null || grades.Count == 0) return "Please load subjects before saving.";

            foreach (var g in grades)
            {
                if (g.FinalRating < 60 || g.FinalRating > 100)
                    return $"Invalid Final Rating for {g.SubjectName}. Grades must be between 60 and 100.";

                if (g.RemedialRating.HasValue && (g.RemedialRating.Value < 60 || g.RemedialRating.Value > 100))
                    return $"Invalid Remedial Rating for {g.SubjectName}. Grades must be between 60 and 100.";

                if (g.RemedialRating.HasValue && g.FinalRating >= 75m)
                    return $"Remedial Rating is not allowed for {g.SubjectName} because the student already passed (Final Rating: {g.FinalRating:0.##}).";

                g.Remarks = g.EffectiveRating >= 75m ? "Passed" : "Failed";
            }

            try
            {
                return _repo.SaveStudentGrades(studentId.Trim(), schoolYear.Trim(), grades)
                    ? "Success"
                    : "Database error: Could not save grades.";
            }
            catch (Exception ex)
            {
                return "Database error while saving grades: " + ex.Message;
            }
        }

        private string GetNextGrade(string grade)
        {
            return grade switch
            {
                "Grade 7" => "Grade 8",
                "Grade 8" => "Grade 9",
                "Grade 9" => "Grade 10",
                _ => "Grade 7"
            };
        }
    }
}