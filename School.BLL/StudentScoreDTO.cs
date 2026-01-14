using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.BLL
{
    public class StudentScoreDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public double? ScoreValue { get; set; }
    }
}
