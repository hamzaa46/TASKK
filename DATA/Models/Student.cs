using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public DateOnly BirthDate { get; set; }

        public string Address { get; set; }

        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();

        public ICollection<Submission> Submissions { get; set; } = new HashSet<Submission>();

        public ICollection<BookLoan> BookLoans { get; set; } = new HashSet<BookLoan>();
        
        public ICollection<ExamResult> ExamResults { get; set; } = new HashSet<ExamResult>();


    }
}
