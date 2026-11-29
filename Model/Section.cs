using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Section
    {
        public string SectionCode { get; set; } = "";
        public string SectionName { get; set; } = "";
        public string GradeLevel { get; set; } = "";
        public string SchoolYear { get; set; } = "";
        public int Capacity { get; set; } = 40;
        public string AdviserName { get; set; } = "TBA";
        public string Status { get; set; } = "Active";
    }
}