using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class StoreNetwork : EntityBase
{
    public string Name { get; set; } = "Сеть магазинов";
    public Guid CentralWarehouseId { get; set; }
}
