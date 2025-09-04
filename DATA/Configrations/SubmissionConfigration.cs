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
    public class SubmissionConfigration : IEntityTypeConfiguration<Submission>
    {
        public void Configure(EntityTypeBuilder<Submission> builder)
        {
            
            builder.HasKey(su => su.SubmissionId);
            builder.Property(su => su.SubmissionDate).IsRequired().HasColumnType("datetime");
            builder.Property(su => su.Grade).IsRequired(false);
            builder.Property(su => su.Grade).HasColumnType("decimal(5,2)").IsRequired(false);

            builder.HasOne(su => su.Assignment)
                   .WithMany(a => a.Submissions)
                   .HasForeignKey(su => su.AssignmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(su => su .Student)
                     .WithMany(st => st.Submissions)
                     .HasForeignKey(su => su.StudentId)
                     .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
