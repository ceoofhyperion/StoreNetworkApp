using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class RevenueReport : EntityBase
{
    public Guid SellerId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;

    public List<SaleItem> Items { get; set; } = new();
}
