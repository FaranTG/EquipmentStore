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

        User admin = SeedUsers();
        Dictionary<string, Country> countries = SeedCountries();
        Dictionary<string, EquipmentType> types = SeedEquipmentTypes(admin);
        Dictionary<string, EquipmentManufacturer> manufacturers = SeedEquipmentManufacturers(admin);
        SeedEquipments(admin, types, manufacturers, countries);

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

    private User SeedUsers()
    {
        User admin = new()
        {
            Name = "Алексей Смирнов",
            Phone = "+79001112233",
            Email = "admin@store.ru",
            PasswordHash = _passwordHasher.Hash("Admin123!"),
            Role = UserRole.Admin,
            IsApproved = true
        };

        User activeEditor = new()
        {
            Name = "Мария Иванова",
            Phone = "+79002223344",
            Email = "maria@store.ru",
            PasswordHash = _passwordHasher.Hash("Editor123!"),
            Role = UserRole.Editor,
            IsApproved = true
        };

        User pendingEditor = new()
        {
            Name = "Дмитрий Козлов",
            Phone = "+79003334455",
            Email = "dmitry@store.ru",
            PasswordHash = _passwordHasher.Hash("Editor123!"),
            Role = UserRole.Editor,
            IsApproved = false
        };

        _context.Users.AddRange(admin, activeEditor, pendingEditor);
        return admin;
    }

    private Dictionary<string, Country> SeedCountries()
    {
        string[] countryNames =
        [
            "Китай", "Южная Корея", "Япония", "США", "Германия",
            "Тайвань", "Вьетнам", "Малайзия", "Индия", "Россия",
            "Финляндия", "Нидерланды", "Чехия", "Польша", "Таиланд"
        ];

        Country[] countries = countryNames
            .Select(name => new Country { Name = name })
            .ToArray();

        _context.Countries.AddRange(countries);
        return countries.ToDictionary(country => country.Name);
    }

    private Dictionary<string, EquipmentType> SeedEquipmentTypes(User admin)
    {
        (string Name, string Description)[] items =
        [
            ("Смартфон", "Мобильные телефоны с сенсорным экраном и поддержкой современных сетей связи"),
            ("Ноутбук", "Портативные персональные компьютеры для работы, учебы и игр"),
            ("Телевизор", "Современные LED, OLED и QLED панели с поддержкой Smart TV"),
            ("Планшет", "Компактные сенсорные устройства для мультимедиа и мобильной работы"),
            ("Монитор", "Дисплеи для настольных ПК с высоким разрешением и частотой обновления"),
            ("Умные часы", "Носимая электроника для отслеживания активности и уведомлений"),
            ("Наушники", "Беспроводные и проводные аудиоустройства с шумоподавлением"),
            ("Игровая консоль", "Стационарные и портативные игровые приставки"),
            ("Фотоаппарат", "Зеркальные и беззеркальные цифровые камеры для фото- и видеосъемки"),
            ("Принтер", "Лазерные и струйные устройства для печати документов и фотографий"),
            ("Роутер", "Сетевое оборудование для организации беспроводного доступа Wi-Fi"),
            ("Внешний накопитель", "Портативные SSD и жесткие диски для резервного копирования данных")
        ];

        EquipmentType[] types = items
            .Select(item => new EquipmentType
            {
                Name = item.Name,
                Description = item.Description,
                CreatedBy = admin
            })
            .ToArray();

        _context.EquipmentTypes.AddRange(types);
        return types.ToDictionary(type => type.Name);
    }

    private Dictionary<string, EquipmentManufacturer> SeedEquipmentManufacturers(User admin)
    {
        (string Name, string Description)[] items =
        [
            ("Samsung", "Южнокорейский технологический гигант, производитель смартфонов, ТВ и бытовой техники"),
            ("Apple", "Американская корпорация, разработчик iPhone, MacBook, iPad и аксессуаров"),
            ("Sony", "Японский производитель электроники, игровых консолей PlayStation и фототехники"),
            ("LG", "Южнокорейский бренд, специализирующийся на OLED-телевизорах и мониторах"),
            ("Xiaomi", "Китайская технологическая компания, выпускающая смартфоны и умные устройства"),
            ("ASUS", "Тайваньский производитель ноутбуков, мониторов и сетевого оборудования"),
            ("Lenovo", "Крупнейший мировой поставщик персональных компьютеров и ноутбуков ThinkPad"),
            ("HP", "Американская компания, лидер в сегменте офисных ноутбуков и печатной техники"),
            ("Dell", "Производитель корпоративных и игровых ноутбуков, а также профессиональных мониторов"),
            ("Huawei", "Китайский производитель телекоммуникационного оборудования, смартфонов и ноутбуков"),
            ("Canon", "Японский лидер в области оптических систем, фотоаппаратов и принтеров"),
            ("TP-Link", "Международный производитель сетевого оборудования и Wi-Fi роутеров")
        ];

        EquipmentManufacturer[] manufacturers = items
            .Select(item => new EquipmentManufacturer
            {
                Name = item.Name,
                Description = item.Description,
                CreatedBy = admin
            })
            .ToArray();

        _context.EquipmentManufacturers.AddRange(manufacturers);
        return manufacturers.ToDictionary(manufacturer => manufacturer.Name);
    }

    private void SeedEquipments(
        User admin,
        Dictionary<string, EquipmentType> types,
        Dictionary<string, EquipmentManufacturer> manufacturers,
        Dictionary<string, Country> countries)
    {
        (string Type, string Brand, string Model, string Country, decimal Price)[] catalog =
        [
            ("Смартфон", "Samsung", "Galaxy S24 Ultra 512GB", "Вьетнам", 119990),
            ("Смартфон", "Samsung", "Galaxy A55 5G 256GB", "Индия", 38990),
            ("Смартфон", "Apple", "iPhone 16 Pro Max 256GB", "Китай", 149990),
            ("Смартфон", "Apple", "iPhone 15 128GB", "Индия", 79990),
            ("Смартфон", "Xiaomi", "14 Ultra 512GB", "Китай", 104990),
            ("Смартфон", "Huawei", "Pura 70 Pro", "Китай", 89990),
            ("Телевизор", "Samsung", "QE65S90D OLED 65\"", "Южная Корея", 189990),
            ("Телевизор", "LG", "OLED55C4RLA 55\"", "Польша", 139990),
            ("Телевизор", "Sony", "Bravia XR-65A80L", "Малайзия", 219990),
            ("Телевизор", "Xiaomi", "TV A Pro 55 2025", "Китай", 42990),
            ("Ноутбук", "Apple", "MacBook Air 13 M3 16/512GB", "Китай", 134990),
            ("Ноутбук", "Apple", "MacBook Pro 14 M4 Pro", "Китай", 229990),
            ("Ноутбук", "ASUS", "ROG Strix G16 G614", "Тайвань", 164990),
            ("Ноутбук", "Lenovo", "ThinkPad X1 Carbon Gen 12", "Китай", 184990),
            ("Ноутбук", "HP", "ProBook 450 G10", "Китай", 74990),
            ("Ноутбук", "Dell", "XPS 13 9340", "Тайвань", 159990),
            ("Ноутбук", "Huawei", "MateBook X Pro 2024", "Китай", 144990),
            ("Планшет", "Apple", "iPad Air 11 M2 256GB", "Китай", 76990),
            ("Планшет", "Samsung", "Galaxy Tab S9 FE+", "Вьетнам", 52990),
            ("Монитор", "LG", "UltraGear 27GR95QE-B OLED", "Южная Корея", 84990),
            ("Монитор", "ASUS", "ProArt Display PA278CV", "Тайвань", 41990),
            ("Монитор", "Dell", "UltraSharp U2723QE 4K", "Китай", 62990),
            ("Умные часы", "Apple", "Watch Series 10 46mm", "Китай", 46990),
            ("Умные часы", "Samsung", "Galaxy Watch7 44mm", "Вьетнам", 26990),
            ("Наушники", "Sony", "WH-1000XM5 Black", "Малайзия", 34990),
            ("Наушники", "Apple", "AirPods Pro 2 USB-C", "Вьетнам", 24990),
            ("Игровая консоль", "Sony", "PlayStation 5 Slim 1TB", "Япония", 56990),
            ("Фотоаппарат", "Canon", "EOS R6 Mark II Body", "Япония", 214990),
            ("Принтер", "HP", "LaserJet Pro M404dn", "Таиланд", 31990),
            ("Роутер", "TP-Link", "Archer AX73 Wi-Fi 6", "Китай", 8990)
        ];

        Equipment[] equipments = catalog
            .Select(item => new Equipment
            {
                EquipmentType = types[item.Type],
                EquipmentManufacturer = manufacturers[item.Brand],
                Model = item.Model,
                SupplyCountry = countries[item.Country],
                Price = item.Price,
                PhotoLink = null,
                CreatedBy = admin
            })
            .ToArray();

        _context.Equipments.AddRange(equipments);
    }
}