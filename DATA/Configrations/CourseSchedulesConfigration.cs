using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{
    internal class CourseSchedulesConfigration : IEntityTypeConfiguration<CourseScheduels>
    {
        public void Configure(EntityTypeBuilder<CourseScheduels> builder)
        {
            builder.HasKey(cs => cs.ScheduleId);
            builder.HasKey(cs => new { cs.CourseId, cs.InstructorId, cs.ClassroomId });
           
            builder.HasOne(cs => cs.course)
                   .WithMany(c => c.CourseScheduels)
                   .HasForeignKey(cs => cs.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);
           
            builder.HasOne(cs => cs.instructor)
                .WithMany(c=>c.courseScheduels)
                .HasForeignKey(cs => cs.InstructorId)
                .OnDelete(DeleteBehavior.Cascade);
           
            builder.HasOne(cs => cs.ClassRooms)
                .WithMany(c => c.CourseScheduels)
                .HasForeignKey(cs => cs.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.Property(cs => cs.DaysOfWeek).IsRequired(true).HasMaxLength(20);

            builder.Property(cs => cs.EndTime)
                .IsRequired(true)
                .HasColumnType("Time");
           
            builder.Property(cs => cs.StartTime)
                .IsRequired(true)
                .HasColumnType("Time");

        }




       
    }
}
