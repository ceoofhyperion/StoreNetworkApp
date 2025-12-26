namespace StoreNetworkApp.Models;

public sealed class SaleItem
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Revenue { get; set; }
}
