using System.Reflection;
using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EquipmentStore.Infrastructure.Data.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) 
    : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<EquipmentType> EquipmentTypes => Set<EquipmentType>();
    public DbSet<EquipmentManufacturer> EquipmentManufacturers => Set<EquipmentManufacturer>();
    public DbSet<Equipment> Equipments => Set<Equipment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}