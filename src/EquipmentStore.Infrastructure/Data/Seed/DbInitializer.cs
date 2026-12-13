using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Infrastructure.Data.Context;
using EquipmentStore.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace EquipmentStore.Infrastructure.Data.Seed;

public class DbInitializer
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public DbInitializer(AppDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await TryMigrateDatabaseAsync(ct);

        if (await _context.Users.AnyAsync(ct))
        {
            return;
        }

        User admin = SeedAdminUser();
        SeedCountries();
        SeedEquipmentTypes(admin);
        SeedEquipmentManufacturers(admin);

        await _context.SaveChangesAsync(ct);
    }

    private async Task TryMigrateDatabaseAsync(CancellationToken ct)
    {
        IEnumerable<string> pendingMigrations = await _context.Database.GetPendingMigrationsAsync(ct);
        if (pendingMigrations.Any())
        {
            await _context.Database.MigrateAsync(ct);
        }
    }

    private User SeedAdminUser()
    {
        User admin = new()
        {
            Name = "Администратор",
            Phone = "+79000000000",
            Email = "admin@equipment.local",
            PasswordHash = _passwordHasher.Hash("Admin123!"),
            Role = UserRole.Admin,
            IsApproved = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(admin);
        return admin;
    }

    private void SeedCountries()
    {
        Country[] defaultCountries =
        [
            new() { Name = "Россия" },
            new() { Name = "Китай" },
            new() { Name = "Германия" },
            new() { Name = "Япония" },
            new() { Name = "Южная Корея" },
            new() { Name = "США" }
        ];

        _context.Countries.AddRange(defaultCountries);
    }

    private void SeedEquipmentTypes(User admin)
    {
        EquipmentType[] defaultTypes =
        [
            new()
            {
                Name = "Ноутбук",
                Description = "Портативные персональные компьютеры",
                CreatedBy = admin
            },
            new()
            {
                Name = "Монитор",
                Description = "Устройства вывода визуальной информации",
                CreatedBy = admin
            },
            new()
            {
                Name = "Принтер",
                Description = "Устройства для печати документов",
                CreatedBy = admin
            },
            new()
            {
                Name = "Сервер",
                Description = "Вычислительное оборудование для хранения и обработки данных",
                CreatedBy = admin
            },
            new()
            {
                Name = "Маршрутизатор",
                Description = "Сетевое оборудование для маршрутизации трафика",
                CreatedBy = admin
            }
        ];

        _context.EquipmentTypes.AddRange(defaultTypes);
    }

    private void SeedEquipmentManufacturers(User admin)
    {
        EquipmentManufacturer[] defaultManufacturers =
        [
            new()
            {
                Name = "ASUS",
                Description = "Тайваньский производитель компьютерной техники",
                CreatedBy = admin
            },
            new()
            {
                Name = "Lenovo",
                Description = "Производитель ноутбуков, серверов и периферии",
                CreatedBy = admin
            },
            new()
            {
                Name = "HP",
                Description = "Производитель компьютерной и печатной техники",
                CreatedBy = admin
            },
            new()
            {
                Name = "Samsung",
                Description = "Южнокорейский производитель электроники и дисплеев",
                CreatedBy = admin
            },
            new()
            {
                Name = "Cisco",
                Description = "Производитель профессионального сетевого оборудования",
                CreatedBy = admin
            }
        ];

        _context.EquipmentManufacturers.AddRange(defaultManufacturers);
    }
}