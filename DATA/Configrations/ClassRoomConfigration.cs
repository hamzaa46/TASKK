using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{
    public class ClassRoomConfigration :IEntityTypeConfiguration<ClassRoom>
    {
        public void Configure(EntityTypeBuilder<ClassRoom> builder)
        {
            builder.HasKey(cl => cl.ClassRoomId);
            builder.Property(cl => cl.Building).IsRequired().HasMaxLength(100);
            builder.Property(cl=>cl.RoomNumber).IsRequired().HasMaxLength(50);

            builder.HasCheckConstraint("CK Limit Capacity", "Capacity>0");
        }
    }
    
}
