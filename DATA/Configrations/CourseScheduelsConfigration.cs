using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{
    public class CourseScheduelsConfigration : IEntityTypeConfiguration<CourseScheduel>
    {
        public void Configure(EntityTypeBuilder<CourseScheduel> builder)
        {
           
            builder.HasKey( cs=>cs.ScheduleId );

            builder.Property(cs => cs.DaysOfWeek).IsRequired().HasMaxLength(20);
            builder.Property(cs => cs.StartTime).IsRequired().HasColumnType("Time");
            builder.Property(cs => cs.EndTime).IsRequired().HasColumnType("Time");

            builder.HasOne(cs=>cs.Course)
                .WithMany(c=>c.CourseScheduels)
                .HasForeignKey(cs=>cs.CourseId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(cs => cs.Instructor)
                .WithMany(c => c.CourseScheduels)
                .HasForeignKey(cs => cs.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs => cs.ClassRooms)
                .WithMany(c => c.CourseScheduels)
                .HasForeignKey(cs => cs.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }

}
