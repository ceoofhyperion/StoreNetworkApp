using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class StoreStockItem : EntityBase
{
    public Guid StoreId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
}
