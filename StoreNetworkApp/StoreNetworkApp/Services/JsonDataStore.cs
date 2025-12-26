using System.Text.Json;
using System.Text.Json.Serialization;
using StoreNetworkApp.Models;
using StoreNetworkApp.Models.Enums;

namespace StoreNetworkApp.Services;

public sealed class JsonDataStore
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public DataContext Context { get; private set; } = new();

    public string DataFilePath { get; private set; } = Path.Combine(AppContext.BaseDirectory, "data.json");

    public void LoadOrCreateDefault()
    {
        if (File.Exists(DataFilePath))
        {
            Load(DataFilePath);
            return;
        }

        Context = CreateDefaultContext();
        Save(DataFilePath);
    }

    public void Load(string path)
    {
        var json = File.ReadAllText(path);
        var ctx = JsonSerializer.Deserialize<DataContext>(json, _jsonOptions);
        Context = ctx ?? new DataContext();
        DataFilePath = path;
    }

    public void Save(string path)
    {
        var json = JsonSerializer.Serialize(Context, _jsonOptions);
        File.WriteAllText(path, json);
        DataFilePath = path;
    }

    private static DataContext CreateDefaultContext()
    {
        var ctx = new DataContext();

        ctx.Network.Name = "Сеть магазинов";
        ctx.Warehouse.Name = "Центральный склад";
        ctx.Network.CentralWarehouseId = ctx.Warehouse.Id;

        // Несколько товаров
        var milk = new Product { Name = "Молоко 2.5%", Unit = UnitOfMeasure.Liter };
        var bread = new Product { Name = "Хлеб", Unit = UnitOfMeasure.Piece };
        var sugar = new Product { Name = "Сахар", Unit = UnitOfMeasure.Kilogram };
        ctx.Products.AddRange([milk, bread, sugar]);

        // Поставщик
        var sup = new Supplier
        {
            Name = "ООО Сибпродукт+",
            DirectorFullName = "Иванов И.И.",
            Phone = "+7 900 000-00-00",
            Bank = "Сбербанк",
            AccountNumber = "40702810XXXXXXXXXXXX",
            Inn = "7700000000",
            Address = new Address { Region = "Новосиб. обл.", City = "Новосибирск", Street = "Красный Проспект", House = "123" }
        };
        ctx.Suppliers.Add(sup);

        // Магазины
        var store1 = new Store
        {
            Name = "Магазин №1",
            Address = new Address { Region = "Новосиб. обл.", City = "Новосибирск", Street = "Геодезическая", House = "3" }
        };
        var store2 = new Store
        {
            Name = "Магазин №2",
            Address = new Address { Region = "Новосиб. обл.", City = "Новосибирск", Street = "Гоголя", House = "34" }
        };
        ctx.Stores.AddRange([store1, store2]);

        // Отделы
        var dep1 = new Department { StoreId = store1.Id, Name = "Продукты" };
        var dep2 = new Department { StoreId = store2.Id, Name = "Продукты" };
        ctx.Departments.AddRange([dep1, dep2]);

        // Продавец
        ctx.Sellers.Add(new Seller
        {
            StoreId = store1.Id,
            DepartmentId = dep1.Id,
            LastName = "Петрова",
            FirstName = "Анна",
            Patronymic = "Сергеевна",
            Gender = Gender.Female,
            Age = 24,
            Address = new Address { Region = "Новосиб. обл.", City = "Новосибирск", Street = "Блюхера", House = "71", Apartment = "123" },
            WorkExperienceYears = 2,
            Qualification = Qualification.Seller
        });

        // Стартовые остатки на складе
        ctx.WarehouseStock.Add(new WarehouseStockItem { ProductId = milk.Id, PurchasePrice = 55, Quantity = 200 });
        ctx.WarehouseStock.Add(new WarehouseStockItem { ProductId = bread.Id, PurchasePrice = 20, Quantity = 500 });
        ctx.WarehouseStock.Add(new WarehouseStockItem { ProductId = sugar.Id, PurchasePrice = 48, Quantity = 150 });

        return ctx;
    }
}
