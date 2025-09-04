using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{
    internal class ClassroomsConfigration : IEntityTypeConfiguration<ClassRooms>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ClassRooms> builder)
        {
            builder.Property(c => c.Building).IsRequired(true)
                 .HasMaxLength(100);
            builder.Property(c => c.RoomNumber).IsRequired(true).HasMaxLength(100);
            builder.Property(c => c.Capacity).IsRequired(true);
         //   builder.HasCheckConstraint("ck_constrain capicity", "[Capacity]>0");
        }
    }
}
