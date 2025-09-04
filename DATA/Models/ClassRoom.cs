using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class ClassRoom
    {
      
        public int ClassRoomId { get; set; }
        public string Building { get; set; }
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }

        public ICollection<CourseScheduel> CourseScheduels { get; set; } = new HashSet<CourseScheduel>();
    }
}
