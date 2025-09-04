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
    public class ExamResults : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            
            builder.HasKey(er=> er.ExamResultId );
            builder.Property(er => er.Score).IsRequired().HasColumnType("decimal(5,2)");

            builder.HasOne(er => er.Exam)
                   .WithMany(e => e.ExamResults)
                   .HasForeignKey(er => er.ExamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(er => er.Student)
                .WithMany(er=> er.ExamResults)
                .HasForeignKey(er => er.StudentId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
