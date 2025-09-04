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
    internal class ExamResultsConfigration : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.HasKey(er => er.ExamResultId);
            builder.HasKey(er => new { er.ExamId, er.StudentId });
            builder.Property(er => er.Score).IsRequired(true).HasColumnType("decimal(5,2)");

            builder.HasOne(er => er.exam)
                   .WithMany(e => e.examResults)
                   .HasForeignKey(er => er.ExamId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(er => er.Student)
                .WithMany(er => er.ExamResults)
                .HasForeignKey(er => er.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
