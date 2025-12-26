using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class StoreRequest : EntityBase
{
    public Guid StoreId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Создана";

    public List<StoreRequestItem> Items { get; set; } = new();
}
