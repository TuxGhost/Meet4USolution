using dit.database.net.Entitities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dit.database.net.Configurations;

public class UsergroupSqConfiguration : IEntityTypeConfiguration<Usergroup>
{
    public void Configure(EntityTypeBuilder<Usergroup> builder)
    {
        const string tableName = "usergroup";
        builder.HasKey(e => e.Id).HasName("PRIMARY");

        builder.ToTable(tableName);

        builder.HasIndex(e => e.System, $"{tableName}_system");

        builder.Property(e => e.Id)
            //.HasColumnType("int(11)")
            .HasColumnName("id");
        builder.Property(e => e.Name)
            .HasMaxLength(255)
            //.HasDefaultValueSql("''''''")
            .HasColumnName("name");
        builder.Property(e => e.System).HasColumnName("system");
    }
}
