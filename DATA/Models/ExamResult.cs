using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class ExamResult
    {
        public int ExamResultId { get; set; }
        public int Score { get; set; }

        public Exam Exam { get; set; }
        public int ExamId { get; set; }

        public Student Student { get; set; }
        public int StudentId { get; set; }

    }
}
