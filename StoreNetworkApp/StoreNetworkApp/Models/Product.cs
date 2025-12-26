using StoreNetworkApp.Models.Base;
using StoreNetworkApp.Models.Enums;

namespace StoreNetworkApp.Models;

public sealed class Product : EntityBase
{
    public string Name { get; set; } = "";
    public UnitOfMeasure Unit { get; set; } = UnitOfMeasure.Piece;

    public override string ToString() => Name;
}
