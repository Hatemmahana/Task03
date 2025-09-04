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
    internal class ExamsConfigration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
         //   builder.HasCheckConstraint("CK_Exam_Type", "[Type] IN ('Midterm','Final')");

            builder.Property(e => e.ExamDate).HasColumnType("DateTime").IsRequired(true);

            builder.HasOne(e => e.course)
                .WithMany(e => e.Exams)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
