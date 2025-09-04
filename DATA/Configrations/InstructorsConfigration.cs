using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{
    internal class InstructorsConfigration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Instructor> builder)
        {
           builder.Property(i=>i.FullName).IsRequired().HasMaxLength(200);
            builder.Property(i=>i.Email).IsRequired().HasMaxLength(150)
                .HasColumnType("Email");
           builder.HasIndex(i=>i.Email).IsUnique();

            builder.Property(i=>i.Phone).HasMaxLength(20).IsRequired(false);
            builder.Property(i=>i.HireDate).IsRequired().HasColumnType("date");

            //builder.HasOne(i => i.Department)
            //    .WithMany(d => d.Instructors)

            //    .HasForeignKey(i => i.DepartmentId)
            //    .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(i => i.Department)
              .WithMany(d => d.Instructors)
              .HasForeignKey(i => i.DepartmentId)
              .OnDelete(DeleteBehavior.Restrict);
        }

    }
    
}
