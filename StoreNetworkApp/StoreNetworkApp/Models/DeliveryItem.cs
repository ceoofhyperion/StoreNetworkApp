namespace StoreNetworkApp.Models;

public sealed class DeliveryItem
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal PurchasePrice { get; set; }
}
