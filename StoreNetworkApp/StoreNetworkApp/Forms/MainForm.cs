using System.ComponentModel;
using System.Windows.Forms;
using StoreNetworkApp.Models;
using StoreNetworkApp.Services;
using StoreNetworkApp.Forms.Ui;
using StoreNetworkApp.Forms.Editors;

namespace StoreNetworkApp.Forms;

public sealed class MainForm : Form
{
    private readonly JsonDataStore _dataStore;
    private readonly DomainService _domain;

    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly MenuStrip _menu = new();

    private readonly DataGridView _gridProducts = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView _gridSuppliers = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView _gridStores = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView _gridDepartments = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView _gridSellers = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView _gridDeliveries = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView _gridRequests = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly DataGridView _gridRevenue = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };

    private BindingList<Product> _products = new();
    private BindingList<Supplier> _suppliers = new();
    private BindingList<Store> _stores = new();
    private BindingList<Department> _departments = new();
    private BindingList<Seller> _sellers = new();
    private BindingList<Delivery> _deliveries = new();
    private BindingList<StoreRequest> _requests = new();
    private BindingList<RevenueReport> _revenue = new();

    public MainForm(JsonDataStore dataStore)
    {
        _dataStore = dataStore;
        _domain = new DomainService(_dataStore);

        Text = "Сеть магазинов";
        Width = 1200;
        Height = 750;
        StartPosition = FormStartPosition.CenterScreen;

        BuildMenu();
        BuildTabs();

        Controls.Add(_tabs);
        Controls.Add(_menu);
        MainMenuStrip = _menu;

        ReloadBindings();
    }

    private void BuildMenu()
    {
        var file = new ToolStripMenuItem("Файл");
        var open = new ToolStripMenuItem("Открыть...", null, (_, _) => OnOpen());
        var save = new ToolStripMenuItem("Сохранить", null, (_, _) => OnSave());
        var saveAs = new ToolStripMenuItem("Сохранить как...", null, (_, _) => OnSaveAs());
        var exit = new ToolStripMenuItem("Выход", null, (_, _) => Close());

        file.DropDownItems.Add(open);
        file.DropDownItems.Add(save);
        file.DropDownItems.Add(saveAs);
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add(exit);

        _menu.Items.Add(file);
    }

    private void BuildTabs()
    {
        _tabs.TabPages.Add(BuildEntityTab("Товары", _gridProducts,
            onAdd: () => EditProduct(null),
            onEdit: () => EditProduct(GetSelected<Product>(_gridProducts)),
            onDelete: () => DeleteProduct(GetSelected<Product>(_gridProducts))));

        _tabs.TabPages.Add(BuildEntityTab("Поставщики", _gridSuppliers,
            onAdd: () => EditSupplier(null),
            onEdit: () => EditSupplier(GetSelected<Supplier>(_gridSuppliers)),
            onDelete: () => DeleteSupplier(GetSelected<Supplier>(_gridSuppliers))));

        _tabs.TabPages.Add(BuildEntityTab("Магазины", _gridStores,
            onAdd: () => EditStore(null),
            onEdit: () => EditStore(GetSelected<Store>(_gridStores)),
            onDelete: () => DeleteStore(GetSelected<Store>(_gridStores))));

        _tabs.TabPages.Add(BuildEntityTab("Отделы", _gridDepartments,
            onAdd: () => EditDepartment(null),
            onEdit: () => EditDepartment(GetSelected<Department>(_gridDepartments)),
            onDelete: () => DeleteDepartment(GetSelected<Department>(_gridDepartments))));

        _tabs.TabPages.Add(BuildEntityTab("Продавцы", _gridSellers,
            onAdd: () => EditSeller(null),
            onEdit: () => EditSeller(GetSelected<Seller>(_gridSellers)),
            onDelete: () => DeleteSeller(GetSelected<Seller>(_gridSellers))));

        _tabs.TabPages.Add(BuildEntityTab("Поставки", _gridDeliveries,
            onAdd: () => EditDelivery(null),
            onEdit: () => EditDelivery(GetSelected<Delivery>(_gridDeliveries)),
            onDelete: () => DeleteDelivery(GetSelected<Delivery>(_gridDeliveries))));

        _tabs.TabPages.Add(BuildEntityTab("Заявки", _gridRequests,
            onAdd: () => EditRequest(null),
            onEdit: () => EditRequest(GetSelected<StoreRequest>(_gridRequests)),
            onDelete: () => DeleteRequest(GetSelected<StoreRequest>(_gridRequests))));

        _tabs.TabPages.Add(BuildEntityTab("Выручка", _gridRevenue,
            onAdd: () => EditRevenue(null),
            onEdit: () => EditRevenue(GetSelected<RevenueReport>(_gridRevenue)),
            onDelete: () => DeleteRevenue(GetSelected<RevenueReport>(_gridRevenue))));
    }

    private TabPage BuildEntityTab(string title, DataGridView grid, Action onAdd, Action onEdit, Action onDelete)
    {
        var page = new TabPage(title);

        var panel = new Panel { Dock = DockStyle.Top, Height = 45 };

        var btnAdd = new Button { Text = "Добавить", Width = 110, Left = 10, Top = 8 };
        var btnEdit = new Button { Text = "Изменить", Width = 110, Left = 130, Top = 8 };
        var btnDel = new Button { Text = "Удалить", Width = 110, Left = 250, Top = 8 };
        var btnRefresh = new Button { Text = "Обновить", Width = 110, Left = 370, Top = 8 };

        btnAdd.Click += (_, _) => onAdd();
        btnEdit.Click += (_, _) => onEdit();
        btnDel.Click += (_, _) => onDelete();
        btnRefresh.Click += (_, _) => ReloadBindings();

        panel.Controls.AddRange([btnAdd, btnEdit, btnDel, btnRefresh]);

        page.Controls.Add(grid);
        page.Controls.Add(panel);

        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        return page;
    }

    private void ReloadBindings()
    {
        var ctx = _dataStore.Context;

        _products = new BindingList<Product>(ctx.Products);
        _suppliers = new BindingList<Supplier>(ctx.Suppliers);
        _stores = new BindingList<Store>(ctx.Stores);
        _departments = new BindingList<Department>(ctx.Departments);
        _sellers = new BindingList<Seller>(ctx.Sellers);
        _deliveries = new BindingList<Delivery>(ctx.Deliveries);
        _requests = new BindingList<StoreRequest>(ctx.Requests);
        _revenue = new BindingList<RevenueReport>(ctx.RevenueReports);

        _gridProducts.DataSource = _products;
        _gridSuppliers.DataSource = _suppliers;
        _gridStores.DataSource = _stores;
        _gridDepartments.DataSource = _departments;
        _gridSellers.DataSource = _sellers;
        _gridDeliveries.DataSource = _deliveries;
        _gridRequests.DataSource = _requests;
        _gridRevenue.DataSource = _revenue;

        HideColumn(_gridSuppliers, "Id");
        HideColumn(_gridStores, "Id");
        HideColumn(_gridDepartments, "Id");
        HideColumn(_gridProducts, "Id");
        HideColumn(_gridSellers, "Id");
        HideColumn(_gridDeliveries, "Id");
        HideColumn(_gridRequests, "Id");
        HideColumn(_gridRevenue, "Id");
    }

    private static void HideColumn(DataGridView grid, string columnName)
    {
        if (grid.Columns.Contains(columnName))
            grid.Columns[columnName].Visible = false;
    }

    private static T? GetSelected<T>(DataGridView grid) where T : class
    {
        if (grid.CurrentRow?.DataBoundItem is T item)
            return item;
        return null;
    }

    private void OnOpen()
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*",
            Title = "Открыть данные"
        };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _dataStore.Load(ofd.FileName);
            ReloadBindings();
            MessageBoxHelper.Info("Данные загружены.");
        }
        catch (Exception ex)
        {
            MessageBoxHelper.Error("Не удалось загрузить JSON: " + ex.Message);
        }
    }

    private void OnSave()
    {
        try
        {
            _dataStore.Save(_dataStore.DataFilePath);
            MessageBoxHelper.Info("Сохранено: " + _dataStore.DataFilePath);
        }
        catch (Exception ex)
        {
            MessageBoxHelper.Error("Не удалось сохранить: " + ex.Message);
        }
    }

    private void OnSaveAs()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*",
            Title = "Сохранить данные как"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _dataStore.Save(sfd.FileName);
            MessageBoxHelper.Info("Сохранено: " + sfd.FileName);
        }
        catch (Exception ex)
        {
            MessageBoxHelper.Error("Не удалось сохранить: " + ex.Message);
        }
    }

    private void EditProduct(Product? product)
    {
        var isNew = product is null;
        var draft = isNew ? new Product() : Clone(product!);

        using var f = new ProductEditForm(draft);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            MessageBoxHelper.Error("Название товара не может быть пустым.");
            return;
        }

        if (isNew) _dataStore.Context.Products.Add(draft);
        else CopyTo(draft, product!);

        ReloadBindings();
    }

    private void DeleteProduct(Product? product)
    {
        if (product is null) return;

        var err = _domain.CanDeleteProduct(product.Id);
        if (err is not null)
        {
            MessageBoxHelper.Error(err);
            return;
        }

        if (!MessageBoxHelper.Confirm($"Удалить товар {product.Name}?")) return;

        _dataStore.Context.Products.RemoveAll(p => p.Id == product.Id);
        ReloadBindings();
    }

    private void EditSupplier(Supplier? supplier)
    {
        var isNew = supplier is null;
        var draft = isNew ? new Supplier() : Clone(supplier!);

        using var f = new SupplierEditForm(draft);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            MessageBoxHelper.Error("Название поставщика не может быть пустым.");
            return;
        }

        if (isNew) _dataStore.Context.Suppliers.Add(draft);
        else CopyTo(draft, supplier!);

        ReloadBindings();
    }

    private void DeleteSupplier(Supplier? supplier)
    {
        if (supplier is null) return;

        var err = _domain.CanDeleteSupplier(supplier.Id);
        if (err is not null)
        {
            MessageBoxHelper.Error(err);
            return;
        }

        if (!MessageBoxHelper.Confirm($"Удалить поставщика {supplier.Name} ?")) return;

        _dataStore.Context.Suppliers.RemoveAll(s => s.Id == supplier.Id);
        ReloadBindings();
    }

    private void EditStore(Store? store)
    {
        var isNew = store is null;
        var draft = isNew ? new Store() : Clone(store!);

        using var f = new StoreEditForm(draft);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            MessageBoxHelper.Error("Название магазина не может быть пустым.");
            return;
        }

        if (isNew) _dataStore.Context.Stores.Add(draft);
        else CopyTo(draft, store!);

        ReloadBindings();
    }

    private void DeleteStore(Store? store)
    {
        if (store is null) return;

        var err = _domain.CanDeleteStore(store.Id);
        if (err is not null)
        {
            MessageBoxHelper.Error(err);
            return;
        }

        if (!MessageBoxHelper.Confirm($"Удалить магазин {store.Name}?")) return;

        _dataStore.Context.Stores.RemoveAll(s => s.Id == store.Id);
        ReloadBindings();
    }

    private void EditDepartment(Department? department)
    {
        var isNew = department is null;
        var draft = isNew ? new Department() : Clone(department!);

        using var f = new DepartmentEditForm(draft, _dataStore.Context.Stores);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (draft.StoreId == Guid.Empty)
        {
            MessageBoxHelper.Error("Выберите магазин для отдела.");
            return;
        }
        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            MessageBoxHelper.Error("Название отдела не может быть пустым.");
            return;
        }

        if (isNew) _dataStore.Context.Departments.Add(draft);
        else CopyTo(draft, department!);

        ReloadBindings();
    }

    private void DeleteDepartment(Department? department)
    {
        if (department is null) return;

        var err = _domain.CanDeleteDepartment(department.Id);
        if (err is not null)
        {
            MessageBoxHelper.Error(err);
            return;
        }

        if (!MessageBoxHelper.Confirm($"Удалить отдел {department.Name}?")) return;

        _dataStore.Context.Departments.RemoveAll(d => d.Id == department.Id);
        ReloadBindings();
    }

    private void EditSeller(Seller? seller)
    {
        var isNew = seller is null;
        var draft = isNew ? new Seller() : Clone(seller!);

        using var f = new SellerEditForm(draft, _dataStore.Context.Stores, _dataStore.Context.Departments);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (draft.StoreId == Guid.Empty)
        {
            MessageBoxHelper.Error("Выберите магазин.");
            return;
        }
        if (draft.DepartmentId == Guid.Empty)
        {
            MessageBoxHelper.Error("Выберите отдел.");
            return;
        }
        if (string.IsNullOrWhiteSpace(draft.LastName) || string.IsNullOrWhiteSpace(draft.FirstName))
        {
            MessageBoxHelper.Error("Заполните Фамилию и Имя продавца.");
            return;
        }

        if (isNew) _dataStore.Context.Sellers.Add(draft);
        else CopyTo(draft, seller!);

        ReloadBindings();
    }

    private void DeleteSeller(Seller? seller)
    {
        if (seller is null) return;

        var err = _domain.CanDeleteSeller(seller.Id);
        if (err is not null)
        {
            MessageBoxHelper.Error(err);
            return;
        }

        if (!MessageBoxHelper.Confirm($"Удалить продавца {seller.FullName}?")) return;

        _dataStore.Context.Sellers.RemoveAll(s => s.Id == seller.Id);
        ReloadBindings();
    }

    private void EditDelivery(Delivery? delivery)
    {
        var isNew = delivery is null;
        var draft = isNew ? new Delivery() : Clone(delivery!);

        using var f = new DeliveryEditForm(draft, _dataStore.Context.Suppliers, _dataStore.Context.Products);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (draft.SupplierId == Guid.Empty)
        {
            MessageBoxHelper.Error("Выберите поставщика.");
            return;
        }
        if (draft.Items.Count == 0)
        {
            MessageBoxHelper.Error("В поставке должна быть минимум 1 позиция.");
            return;
        }

        if (isNew)
        {
            _dataStore.Context.Deliveries.Add(draft);
            _domain.ApplyDeliveryToWarehouseStock(draft);
        }
        else
        {
            CopyTo(draft, delivery!);
        }

        ReloadBindings();
    }

    private void DeleteDelivery(Delivery? delivery)
    {
        if (delivery is null) return;
        if (!MessageBoxHelper.Confirm("Удалить поставку?")) return;

        _dataStore.Context.Deliveries.RemoveAll(d => d.Id == delivery.Id);
        ReloadBindings();
    }

    private void EditRequest(StoreRequest? req)
    {
        var isNew = req is null;
        var draft = isNew ? new StoreRequest() : Clone(req!);

        using var f = new StoreRequestEditForm(draft, _dataStore.Context.Stores, _dataStore.Context.Products);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (draft.StoreId == Guid.Empty)
        {
            MessageBoxHelper.Error("Выберите магазин.");
            return;
        }
        if (draft.Items.Count == 0)
        {
            MessageBoxHelper.Error("В заявке должна быть минимум 1 позиция.");
            return;
        }

        if (isNew) _dataStore.Context.Requests.Add(draft);
        else CopyTo(draft, req!);

        ReloadBindings();
    }

    private void DeleteRequest(StoreRequest? req)
    {
        if (req is null) return;
        if (!MessageBoxHelper.Confirm("Удалить заявку?")) return;

        _dataStore.Context.Requests.RemoveAll(r => r.Id == req.Id);
        ReloadBindings();
    }

    private void EditRevenue(RevenueReport? report)
    {
        var isNew = report is null;
        var draft = isNew ? new RevenueReport() : Clone(report!);

        using var f = new RevenueReportEditForm(draft, _dataStore.Context.Sellers, _dataStore.Context.Products);
        if (f.ShowDialog(this) != DialogResult.OK) return;

        if (draft.SellerId == Guid.Empty)
        {
            MessageBoxHelper.Error("Выберите продавца.");
            return;
        }
        if (draft.Items.Count == 0)
        {
            MessageBoxHelper.Error("В отчете должна быть минимум 1 позиция.");
            return;
        }

        if (isNew) _dataStore.Context.RevenueReports.Add(draft);
        else CopyTo(draft, report!);

        ReloadBindings();
    }

    private void DeleteRevenue(RevenueReport? report)
    {
        if (report is null) return;
        if (!MessageBoxHelper.Confirm("Удалить отчет выручки?")) return;

        _dataStore.Context.RevenueReports.RemoveAll(r => r.Id == report.Id);
        ReloadBindings();
    }

    private static Product Clone(Product x) => new() { Id = x.Id, Name = x.Name, Unit = x.Unit };
    private static void CopyTo(Product src, Product dst) { dst.Name = src.Name; dst.Unit = src.Unit; }

    private static Supplier Clone(Supplier x) => new()
    {
        Id = x.Id, Name = x.Name, DirectorFullName = x.DirectorFullName, Phone = x.Phone, Bank = x.Bank,
        AccountNumber = x.AccountNumber, Inn = x.Inn,
        Address = new() { Region = x.Address.Region, City = x.Address.City, Street = x.Address.Street, House = x.Address.House, Apartment = x.Address.Apartment }
    };
    private static void CopyTo(Supplier src, Supplier dst)
    {
        dst.Name = src.Name; dst.DirectorFullName = src.DirectorFullName; dst.Phone = src.Phone;
        dst.Bank = src.Bank; dst.AccountNumber = src.AccountNumber; dst.Inn = src.Inn;
        dst.Address.Region = src.Address.Region; dst.Address.City = src.Address.City; dst.Address.Street = src.Address.Street;
        dst.Address.House = src.Address.House; dst.Address.Apartment = src.Address.Apartment;
    }

    private static Store Clone(Store x) => new()
    {
        Id = x.Id, Name = x.Name,
        Address = new() { Region = x.Address.Region, City = x.Address.City, Street = x.Address.Street, House = x.Address.House, Apartment = x.Address.Apartment }
    };
    private static void CopyTo(Store src, Store dst)
    {
        dst.Name = src.Name;
        dst.Address.Region = src.Address.Region; dst.Address.City = src.Address.City; dst.Address.Street = src.Address.Street;
        dst.Address.House = src.Address.House; dst.Address.Apartment = src.Address.Apartment;
    }

    private static Department Clone(Department x) => new() { Id = x.Id, StoreId = x.StoreId, Name = x.Name };
    private static void CopyTo(Department src, Department dst) { dst.StoreId = src.StoreId; dst.Name = src.Name; }

    private static Seller Clone(Seller x) => new()
    {
        Id = x.Id, StoreId = x.StoreId, DepartmentId = x.DepartmentId,
        LastName = x.LastName, FirstName = x.FirstName, Patronymic = x.Patronymic,
        Gender = x.Gender, Age = x.Age,
        Address = new() { Region = x.Address.Region, City = x.Address.City, Street = x.Address.Street, House = x.Address.House, Apartment = x.Address.Apartment },
        WorkExperienceYears = x.WorkExperienceYears, Qualification = x.Qualification
    };
    private static void CopyTo(Seller src, Seller dst)
    {
        dst.StoreId = src.StoreId; dst.DepartmentId = src.DepartmentId;
        dst.LastName = src.LastName; dst.FirstName = src.FirstName; dst.Patronymic = src.Patronymic;
        dst.Gender = src.Gender; dst.Age = src.Age;
        dst.Address.Region = src.Address.Region; dst.Address.City = src.Address.City; dst.Address.Street = src.Address.Street;
        dst.Address.House = src.Address.House; dst.Address.Apartment = src.Address.Apartment;
        dst.WorkExperienceYears = src.WorkExperienceYears; dst.Qualification = src.Qualification;
    }

    private static Delivery Clone(Delivery x) => new()
    {
        Id = x.Id, SupplierId = x.SupplierId, Date = x.Date,
        Items = x.Items.Select(i => new DeliveryItem { ProductId = i.ProductId, Quantity = i.Quantity, PurchasePrice = i.PurchasePrice }).ToList()
    };
    private static void CopyTo(Delivery src, Delivery dst)
    {
        dst.SupplierId = src.SupplierId; dst.Date = src.Date;
        dst.Items = src.Items.Select(i => new DeliveryItem { ProductId = i.ProductId, Quantity = i.Quantity, PurchasePrice = i.PurchasePrice }).ToList();
    }

    private static StoreRequest Clone(StoreRequest x) => new()
    {
        Id = x.Id, StoreId = x.StoreId, Date = x.Date, Status = x.Status,
        Items = x.Items.Select(i => new StoreRequestItem { ProductId = i.ProductId, Quantity = i.Quantity }).ToList()
    };
    private static void CopyTo(StoreRequest src, StoreRequest dst)
    {
        dst.StoreId = src.StoreId; dst.Date = src.Date; dst.Status = src.Status;
        dst.Items = src.Items.Select(i => new StoreRequestItem { ProductId = i.ProductId, Quantity = i.Quantity }).ToList();
    }

    private static RevenueReport Clone(RevenueReport x) => new()
    {
        Id = x.Id, SellerId = x.SellerId, Date = x.Date,
        Items = x.Items.Select(i => new SaleItem { ProductId = i.ProductId, Quantity = i.Quantity, Revenue = i.Revenue }).ToList()
    };
    private static void CopyTo(RevenueReport src, RevenueReport dst)
    {
        dst.SellerId = src.SellerId; dst.Date = src.Date;
        dst.Items = src.Items.Select(i => new SaleItem { ProductId = i.ProductId, Quantity = i.Quantity, Revenue = i.Revenue }).ToList();
    }
}
