namespace StoreNetworkApp.Models;

public sealed class StoreRequestItem
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
}
