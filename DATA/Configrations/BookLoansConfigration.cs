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
    public class BookLoansConfigration : IEntityTypeConfiguration<BookLoan>
    {
        public void Configure(EntityTypeBuilder<BookLoan> builder)
        {
            
            builder.HasKey(bl => new { bl.BookId, bl.StudentId, bl.LoanId });

            builder.Property(bl => bl.LoanDate).IsRequired().HasColumnType("datetime");
            builder.Property(bl => bl.ReturnDate).IsRequired().HasColumnType("datetime");

            builder.HasOne(bl => bl.Book)
                   .WithMany(b => b.BookLoans)
                   .HasForeignKey(bl => bl.BookId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bl => bl.Student).
                     WithMany(s => s.BookLoans)
                     .HasForeignKey(bl => bl.StudentId)
                     .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
