using dit.database.net.Entitities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace dit.database.net.Configurations.SqLite;

public class DitCmdInfoSqConfiguration : IEntityTypeConfiguration<DitcmsInfo>
{
    public void Configure(EntityTypeBuilder<DitcmsInfo> builder)
    {
        builder.HasKey(e => e.Id).HasName("PRIMARY");

        builder.ToTable("ditcms_info");

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd()
            .HasColumnName("id");
        builder.Property(e => e.Type)
            .HasMaxLength(250)
            .HasDefaultValue("")
            .HasColumnName("type");
        builder.Property(e => e.Value)
            .HasMaxLength(250)
            .HasDefaultValue("")
            .HasColumnName("value");
    }
}

