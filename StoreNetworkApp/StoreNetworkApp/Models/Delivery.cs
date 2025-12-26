using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class Delivery : EntityBase
{
    public Guid SupplierId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;

    public List<DeliveryItem> Items { get; set; } = new();
}
