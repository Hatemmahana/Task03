using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TASKK.DATA.Models;

namespace TASKK.DATA.Configrations
{
    internal class LibrariesConfigration : IEntityTypeConfiguration<Libraries>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Libraries> builder)
        {
           builder.HasKey(l => l.LibrarieId);
            builder.Property(l => l.Name).IsRequired().HasMaxLength(200);
            builder.Property(l => l.Location).IsRequired().HasMaxLength(200);
        }
    }
}
