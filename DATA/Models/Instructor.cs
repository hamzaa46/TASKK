using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly HireDate { get; set; }
        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public Department? HeadOfDepartment { get; set; }

        public ICollection<CourseScheduel> CourseScheduels { get; set; } = new HashSet<CourseScheduel>();
    }
}
