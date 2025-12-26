using System;

namespace StoreNetworkApp.Models.Base;

public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
}
