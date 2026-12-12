using EquipmentStore.Core.Entities;
using EquipmentStore.Infrastructure.Data.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EquipmentStore.Infrastructure.Data.Configurations;

public class EquipmentConfiguration : AuditableEntityConfiguration<Equipment>
{
    public override void Configure(EntityTypeBuilder<Equipment> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.PhotoLink)
            .HasMaxLength(500);

        builder.Property(x => x.Model)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(x => x.EquipmentType)
            .WithMany(x => x.Equipments)
            .HasForeignKey(x => x.EquipmentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.EquipmentManufacturer)
            .WithMany(x => x.Equipments)
            .HasForeignKey(x => x.EquipmentManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SupplyCountry)
            .WithMany()
            .HasForeignKey(x => x.SupplyCountryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}