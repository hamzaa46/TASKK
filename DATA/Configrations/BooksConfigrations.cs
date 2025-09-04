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
    public class BooksConfigrations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
           builder.HasKey(b => b.BookId);
            builder.Property(b=>b.Author).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);

            builder.HasIndex(b=>b.ISBN).IsUnique();
            builder.Property(b => b.ISBN).IsRequired().HasMaxLength(20);

            builder.HasOne(b => b.Libraries)
                   .WithMany(l => l.Books)
                   .HasForeignKey(b => b.libraryId)
                   .OnDelete(DeleteBehavior.Restrict);




        }
    }
}
