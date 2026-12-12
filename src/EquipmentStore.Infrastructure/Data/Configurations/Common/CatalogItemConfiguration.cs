using EquipmentStore.Core.Entities.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EquipmentStore.Infrastructure.Data.Configurations.Common;

public abstract class CatalogItemConfiguration<T> : AuditableEntityConfiguration<T>
    where T : CatalogItem
{
    public override void Configure(EntityTypeBuilder<T> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasMaxLength(500);
    }
}