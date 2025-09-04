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
    public class ExamConfigration: IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.HasKey(e => e.ExamId);
            builder.Property(e => e.ExamDate).IsRequired().HasColumnType("datetime");

            builder.Property(e => e.Type).IsRequired().HasMaxLength(20);
            builder.HasCheckConstraint("CK_Exam_Type", "[Type] IN ('Midterm','Final')");


            builder.HasOne(e => e.Course)
                   .WithMany(c => c.Exams)
                   .HasForeignKey(e => e.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);
        }

       
    }
   
}
