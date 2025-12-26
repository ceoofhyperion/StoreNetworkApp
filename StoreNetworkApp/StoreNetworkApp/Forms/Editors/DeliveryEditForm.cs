using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using StoreNetworkApp.Models;
using StoreNetworkApp.Forms.Editors.ItemRows;

namespace StoreNetworkApp.Forms.Editors;

public sealed class DeliveryEditForm : Form
{
    private readonly Delivery _model;
    private readonly BindingList<DeliveryItemRow> _rows = new();

    private readonly ComboBox _cbSupplier;
    private readonly DateTimePicker _dtDate;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, AutoGenerateColumns = false };

    public DeliveryEditForm(Delivery model, List<Supplier> suppliers, List<Product> products)
    {
        _model = model;

        Text = "Поставка";
        Width = 900;
        Height = 520;
        StartPosition = FormStartPosition.CenterParent;

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 70 };
        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 55 };

        _cbSupplier = FormLayout.MakeComboBox(120, 15, 450);
        _cbSupplier.DataSource = suppliers;
        _cbSupplier.DisplayMember = nameof(Supplier.Name);

        _dtDate = FormLayout.MakeDate(120, 40, 200);

        topPanel.Controls.Add(FormLayout.MakeLabel("Поставщик:", 20, 15, 90));
        topPanel.Controls.Add(_cbSupplier);

        topPanel.Controls.Add(FormLayout.MakeLabel("Дата:", 20, 40, 90));
        topPanel.Controls.Add(_dtDate);

        var btnAdd = new Button { Text = "Добавить позицию", Left = 600, Top = 15, Width = 140 };
        var btnRemove = new Button { Text = "Удалить позицию", Left = 750, Top = 15, Width = 140 };
        topPanel.Controls.Add(btnAdd);
        topPanel.Controls.Add(btnRemove);

        var ok = FormLayout.MakeOkButton(650, 10);
        var cancel = FormLayout.MakeCancelButton(650, 10);
        bottomPanel.Controls.Add(ok);
        bottomPanel.Controls.Add(cancel);

        AcceptButton = ok;
        CancelButton = cancel;

        Controls.Add(_grid);
        Controls.Add(bottomPanel);
        Controls.Add(topPanel);

        var colProduct = new DataGridViewComboBoxColumn
        {
            HeaderText = "Товар",
            DataPropertyName = nameof(DeliveryItemRow.ProductId),
            DataSource = products,
            DisplayMember = nameof(Product.Name),
            ValueMember = nameof(Product.Id),
            Width = 420
        };
        var colQty = new DataGridViewTextBoxColumn { HeaderText = "Кол-во", DataPropertyName = nameof(DeliveryItemRow.Quantity), Width = 120 };
        var colPrice = new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = nameof(DeliveryItemRow.PurchasePrice), Width = 120 };

        _grid.Columns.AddRange(colProduct, colQty, colPrice);
        _grid.DataSource = _rows;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        if (_model.SupplierId != Guid.Empty)
        {
            var sup = suppliers.FirstOrDefault(s => s.Id == _model.SupplierId);
            if (sup is not null) _cbSupplier.SelectedItem = sup;
        }
        _dtDate.Value = _model.Date == default ? DateTime.Today : _model.Date;

        foreach (var i in _model.Items)
            _rows.Add(new DeliveryItemRow { ProductId = i.ProductId, Quantity = i.Quantity, PurchasePrice = i.PurchasePrice });

        btnAdd.Click += (_, _) =>
        {
            if (products.Count == 0) return;
            _rows.Add(new DeliveryItemRow { ProductId = products[0].Id, Quantity = 1, PurchasePrice = 0 });
        };
        btnRemove.Click += (_, _) =>
        {
            if (_grid.CurrentRow?.DataBoundItem is DeliveryItemRow row)
                _rows.Remove(row);
        };

        ok.Click += (_, _) => Apply();
    }

    private void Apply()
    {
        if (_cbSupplier.SelectedItem is Supplier sup)
            _model.SupplierId = sup.Id;

        _model.Date = _dtDate.Value.Date;

        _model.Items = _rows.Select(r => new DeliveryItem
        {
            ProductId = r.ProductId,
            Quantity = r.Quantity,
            PurchasePrice = r.PurchasePrice
        }).ToList();
    }
}
