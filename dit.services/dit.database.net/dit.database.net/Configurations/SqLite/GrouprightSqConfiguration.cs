using dit.database.net.Entitities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dit.database.net.Configurations.SqLite;

public class GrouprightSqConfiguration : IEntityTypeConfiguration<Groupright>
{
    public void Configure(EntityTypeBuilder<Groupright> builder)
    {
        builder.HasKey(e => e.Id).HasName("PRIMARY");

        builder.ToTable("groupright");

        builder.HasIndex(e => e.Groupid, "groupid");

        builder.Property(e => e.Id)
            //.HasColumnType("int(11)")
            .HasColumnName("id");
        builder.Property(e => e.Access)
            //.HasColumnType("int(2)")
            .HasColumnName("access");
        builder.Property(e => e.Groupid)
            //.HasColumnType("int(11)")
            .HasColumnName("groupid");
        builder.Property(e => e.Name)
            .HasMaxLength(255)
            //.HasDefaultValueSql("''''''")
            .HasColumnName("name");
    }
}
