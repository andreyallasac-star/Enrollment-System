using System;
using System.Collections.Generic;

namespace Model
{
    public class StudentGrade
    {
        public int GradeRecordId { get; set; }
        public string StudentId { get; set; } = "";
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public string GradeLevel { get; set; } = "";
        public string SchoolYear { get; set; } = "";
        public decimal FinalRating { get; set; }
        public decimal? RemedialRating { get; set; }
        public string Remarks { get; set; } = "";

        public decimal EffectiveRating => RemedialRating.HasValue
            ? Math.Max(FinalRating, RemedialRating.Value)
            : FinalRating;
    }

    public class AcademicStandingDTO
    {
        public bool HasRecords { get; set; }
        public string LastSchoolYear { get; set; } = "";
        public string LastGradeLevel { get; set; } = "";
        public decimal GeneralAverage { get; set; }
        public int FailedCount { get; set; }
        public string PromotionStatus { get; set; } = "No Records";
        public string EligibleGradeLevel { get; set; } = "";
        public List<string> FailedSubjects { get; set; } = new List<string>();
    }
}
