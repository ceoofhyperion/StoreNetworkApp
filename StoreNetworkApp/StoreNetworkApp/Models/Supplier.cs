using StoreNetworkApp.Models.Base;

namespace StoreNetworkApp.Models;

public sealed class Supplier : EntityBase
{
    public string Name { get; set; } = "";
    public string DirectorFullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Bank { get; set; } = "";
    public string AccountNumber { get; set; } = "";
    public string Inn { get; set; } = "";

    public Address Address { get; set; } = new();

    public override string ToString() => Name;
}
