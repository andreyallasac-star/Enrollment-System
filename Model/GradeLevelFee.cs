using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class GradeLevelFee
    {
        public int FeeId { get; set; }
        public string GradeLevel { get; set; } = "";
        public string SchoolYear { get; set; } = "";
        public decimal TuitionFee { get; set; }
        public decimal MiscFee { get; set; } = 2500.00m;
    }
}