using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{
    internal class BookLoansConfigration : IEntityTypeConfiguration<BookLoans>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<BookLoans> builder)
        {
            builder.HasKey(bl => bl.LoanId);
            builder.HasKey(bl => new { bl.BookId, bl.StudentId });

            builder.Property(b => b.LoanDate)
                .HasColumnType("date").IsRequired(true);
            builder.Property(b => b.ReturnDate)
               .HasColumnType("date").IsRequired(true);

            builder.HasOne(bl => bl.Book)
          .WithMany(b => b.BookLoans)
          .HasForeignKey(bl => bl.BookId)
          .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bl => bl.Student).
                     WithMany(s => s.bookLoans)
                     .HasForeignKey(bl => bl.StudentId)
                     .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
