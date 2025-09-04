using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{public class DepartmentConfigration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.DepartmentId);

            builder.Property(d => d.Name).IsRequired().HasMaxLength(200);
            builder.HasIndex(d => d.Name).IsUnique();
            builder.Property(d => d.OfficeLocation).HasMaxLength(100).IsRequired(false);


            builder.HasMany(d => d.Students)
                   .WithOne(s => s.Department)
                   .HasForeignKey(s => s.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(d => d.Instructors)
                   .WithOne(i => i.Department)
                   .HasForeignKey(i => i.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(d => d.Head)
                 .WithOne(i => i.HeadOfDepartment)
                  .HasPrincipalKey<Department>(i => i.HeadOfDepartmentId)
                  .OnDelete(DeleteBehavior.SetNull).IsRequired(false);




        }

    }
    
}
