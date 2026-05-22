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
    public class memberconfiguration: gymuserconfiguration<member>,IEntityTypeConfiguration<member>
    {
        public new void Configure(EntityTypeBuilder<member> builder)
        {
            builder.Property(n => n.CreatedAt).HasColumnName("joindate").HasDefaultValueSql("getdate()");



            base.Configure(builder);
        }
    }
}
