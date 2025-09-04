using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class CourseScheduel
    {
       
        public int ScheduleId { get; set; }
        public string DaysOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public Course Course { get; set; }
        public int CourseId { get; set; }

        public Instructor Instructor { get; set; }
        public int InstructorId { get; set; }

        public ClassRoom ClassRooms { get; set; }
        public int ClassroomId { get; set; }
    }
}
