using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class WarehouseStockItem : EntityBase
{
    public Guid ProductId { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal Quantity { get; set; }
}
