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
    public class InstructorConfigration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.InstructorId);
            builder.HasIndex(i => i.Email).IsUnique();
                builder.Property(i => i.Email).IsRequired().HasMaxLength(150);

              builder.Property(i => i.FullName).IsRequired().HasMaxLength(200);

            builder.Property(i => i.Phone).HasMaxLength(20).IsRequired(false);
                
            builder.Property(i => i.HireDate).IsRequired().HasColumnType("date");

            builder.HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            



        }
    }
}
