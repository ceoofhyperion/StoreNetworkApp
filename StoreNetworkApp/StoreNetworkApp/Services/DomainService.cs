using StoreNetworkApp.Models;

namespace StoreNetworkApp.Services;

public sealed class DomainService
{
    private readonly JsonDataStore _store;

    public DomainService(JsonDataStore store) => _store = store;

    public string? CanDeleteProduct(Guid productId)
    {
        var ctx = _store.Context;

        bool used =
            ctx.WarehouseStock.Any(x => x.ProductId == productId) ||
            ctx.StoreStock.Any(x => x.ProductId == productId) ||
            ctx.Deliveries.Any(d => d.Items.Any(i => i.ProductId == productId)) ||
            ctx.Requests.Any(r => r.Items.Any(i => i.ProductId == productId)) ||
            ctx.RevenueReports.Any(r => r.Items.Any(i => i.ProductId == productId));

        return used ? "Нельзя удалить товар: он используется в остатках или документах." : null;
    }

    public string? CanDeleteStore(Guid storeId)
    {
        var ctx = _store.Context;

        bool used =
            ctx.Departments.Any(d => d.StoreId == storeId) ||
            ctx.Sellers.Any(s => s.StoreId == storeId) ||
            ctx.StoreStock.Any(x => x.StoreId == storeId) ||
            ctx.Requests.Any(r => r.StoreId == storeId);

        return used ? "Нельзя удалить магазин: есть связанные отделы/продавцы/остатки/заявки." : null;
    }

    public string? CanDeleteSupplier(Guid supplierId)
    {
        var used = _store.Context.Deliveries.Any(d => d.SupplierId == supplierId);
        return used ? "Нельзя удалить поставщика: есть поставки." : null;
    }

    public string? CanDeleteDepartment(Guid departmentId)
    {
        var used = _store.Context.Sellers.Any(s => s.DepartmentId == departmentId);
        return used ? "Нельзя удалить отдел: есть продавцы." : null;
    }

    public string? CanDeleteSeller(Guid sellerId)
    {
        var used = _store.Context.RevenueReports.Any(r => r.SellerId == sellerId);
        return used ? "Нельзя удалить продавца: есть отчеты выручки." : null;
    }

    public void ApplyDeliveryToWarehouseStock(Delivery delivery)
    {
        // Упрощённая логика: для каждого товара увеличиваем остаток; цену берём как последнюю закупочную.
        var stock = _store.Context.WarehouseStock;

        foreach (var item in delivery.Items)
        {
            var row = stock.FirstOrDefault(s => s.ProductId == item.ProductId);
            if (row is null)
            {
                stock.Add(new WarehouseStockItem
                {
                    ProductId = item.ProductId,
                    PurchasePrice = item.PurchasePrice,
                    Quantity = item.Quantity
                });
            }
            else
            {
                row.PurchasePrice = item.PurchasePrice;
                row.Quantity += item.Quantity;
            }
        }
    }
}
