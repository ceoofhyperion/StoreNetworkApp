using StoreNetworkApp.Models;

namespace StoreNetworkApp.Services;

public sealed class DataContext
{
    public StoreNetwork Network { get; set; } = new();
    public CentralWarehouse Warehouse { get; set; } = new();

    public List<Product> Products { get; set; } = new();
    public List<Supplier> Suppliers { get; set; } = new();
    public List<Store> Stores { get; set; } = new();
    public List<Department> Departments { get; set; } = new();
    public List<Seller> Sellers { get; set; } = new();

    public List<WarehouseStockItem> WarehouseStock { get; set; } = new();
    public List<StoreStockItem> StoreStock { get; set; } = new();

    public List<Delivery> Deliveries { get; set; } = new();
    public List<StoreRequest> Requests { get; set; } = new();
    public List<RevenueReport> RevenueReports { get; set; } = new();
}
