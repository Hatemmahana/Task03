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
    internal class AssignmentsConfigration : IEntityTypeConfiguration<Assignment>

    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
           builder.HasKey(a => a.AssignmentId);
            builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Description).IsRequired(true).HasColumnType("nvarchar(max)");
            builder.Property(a => a.DueDate).HasColumnType("DateTime").IsRequired();

            builder.HasOne(a => a.Course)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            
        }
    }
}
