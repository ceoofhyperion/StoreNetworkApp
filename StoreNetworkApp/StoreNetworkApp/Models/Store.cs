using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class Store : EntityBase
{
    public string Name { get; set; } = "";
    public Address Address { get; set; } = new();

    public override string ToString() => Name;
}
