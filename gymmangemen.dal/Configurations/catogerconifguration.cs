using gymmangemen.dal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmangemen.dal.Configurations
{
    internal class catogerconifguration : IEntityTypeConfiguration<catogery>
    {
        public void Configure(EntityTypeBuilder<catogery> builder)
        {
           builder.Property(c => c.categoryname).HasMaxLength(50);
            builder.Property(c=>c.CreatedAt).HasDefaultValueSql("getdate()");
            builder.HasData(
                new catogery { Id = 1, categoryname = "cardio" },
                   new catogery { Id = 2, categoryname = "strength" },
                   new catogery { Id = 3, categoryname = "flexibility" },
                   new catogery { Id = 4, categoryname = "balance" });

        }
    }
}
