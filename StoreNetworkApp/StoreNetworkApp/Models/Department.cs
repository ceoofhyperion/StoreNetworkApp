using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class Department : EntityBase
{
    public Guid StoreId { get; set; }
    public string Name { get; set; } = "";

    public override string ToString() => Name;
}
