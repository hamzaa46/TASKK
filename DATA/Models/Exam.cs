using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Exam
    {
        public int ExamId { get; set; }
       
        public DateTime ExamDate { get; set; }
        public string Type { get; set; } 

        public Course Course { get; set; }
        public int CourseId { get; set; }

        public ICollection<ExamResult> ExamResults { get; set; } = new HashSet<ExamResult>();
    }
}
