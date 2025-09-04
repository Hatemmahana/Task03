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
    internal class SubmissionsConfigration : IEntityTypeConfiguration<Submission>
    {
        public void Configure(EntityTypeBuilder<Submission> builder)
        {
            builder.HasKey(s => s.SubmissionId);
            builder.HasKey(s => new { s.StudentId, s.AssignmentId });
            builder.Property(e => e.Grade)
        .HasColumnType("decimal(5,2)")
        .IsRequired(false);

            builder.HasOne(s => s.Student)
                .WithMany(s => s.submissions)
                .HasForeignKey(s=>s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.assignment)
                .WithMany(s => s.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                  .OnDelete(DeleteBehavior.Restrict); 

        }
    }
}
