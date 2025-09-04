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
    public class AssignmentConfigration : IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
            builder.HasKey(A => A.AssignmentId);
            builder.Property(A => A.Title).IsRequired().HasMaxLength(200);
            builder.Property(A => A.Description).HasColumnType("nvarchar(max)").IsRequired(false);

            builder.Property(A => A.DueDate).IsRequired().HasColumnType("datetime");

            builder.HasOne(A => A.Course)
                   .WithMany(c => c.Assignments)
                   .HasForeignKey(A => A.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
