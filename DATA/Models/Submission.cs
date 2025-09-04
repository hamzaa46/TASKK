using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Submission
    {
        public int SubmissionId { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string Grade { get; set; }

        public Assignment Assignment { get; set; }
        public int AssignmentId { get; set; }

        public Student Student { get; set; }
        public int StudentId { get; set; }
    }
}
