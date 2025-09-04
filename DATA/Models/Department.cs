using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string OfficeLocation { get; set; }

        public int? HeadOfDepartmentId { get; set; }
        public ICollection<Student> Students { get; set; } = new HashSet<Student> () ;
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
        public Student Student { get; set; }
        public Instructor? Head { get; set; }




    }
}
