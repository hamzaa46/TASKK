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
    public class LibrariesConfigration : IEntityTypeConfiguration<Library>
    {
        public void Configure(EntityTypeBuilder<Library> builder)
        {
            builder.HasKey(l => l.LibrariesId);

            builder.Property(l => l.Name).IsRequired().HasMaxLength(200);
            builder.Property(l => l.Location).IsRequired().HasMaxLength(200);



        }
    }
}
