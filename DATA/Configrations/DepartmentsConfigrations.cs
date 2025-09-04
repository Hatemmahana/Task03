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
    internal class DepartmentsConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.DepartmentId);

            builder.Property(d => d.Name).IsRequired().HasMaxLength(200);
            builder.HasIndex(d => d.Name).IsUnique();
            builder.Property(d => d.OfficeLocation).HasMaxLength(100);

            //// علاقة الطلاب والأقسام
            //builder.HasMany(d => d.Students)
            //       .WithOne(s => s.Department)
            //       .HasForeignKey(s => s.DepartmentId)
            //       .OnDelete(DeleteBehavior.Restrict);

            //// علاقة الدكاترة والأقسام
            //builder.HasMany(d => d.Instructors)
            //       .WithOne(i => i.Department)
            //       .HasForeignKey(i => i.DepartmentId)
            //       .OnDelete(DeleteBehavior.Restrict);

            //// علاقة رئيس القسم
            //builder.HasOne(d => d.Head)
            //       .WithMany() // مهم: ما نديش Navigation عكسية هنا
            //       .HasForeignKey(d => d.HeadOfDepartmentId)
            //       .OnDelete(DeleteBehavior.Restrict);
           builder.HasKey(d => d.DepartmentId);
            builder.HasOne(d => d.Head)
                   .WithOne(i => i.HeadedDepartment)
                   .HasForeignKey<Department>(d => d.HeadOfDepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);
        
    }

    }

}
    

