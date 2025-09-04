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
    public class StudentConfigrations : IEntityTypeConfiguration<Student>
    {
       
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasIndex(s=>s.StudentId).IsUnique(true);

            builder.Property(s => s.FullName).IsRequired().HasMaxLength(200);

            builder.HasIndex(s => s.Email).IsUnique(true);
            
            builder.Property(s => s.Email).IsRequired().HasMaxLength(150).HasColumnType("Email");
            builder.Property(s => s.Phone).IsRequired(false).HasMaxLength(15).HasColumnType("Phone");

            builder.Property(s => s.BirthDate).IsRequired().HasColumnType("Date");


            builder.Property(s => s.Address).IsRequired(false).HasMaxLength(300);

            builder.HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
