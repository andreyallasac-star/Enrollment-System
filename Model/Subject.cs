using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public string GradeLevel { get; set; } = "";
    }
}