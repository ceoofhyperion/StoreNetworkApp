using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using StoreNetworkApp.Models;
using StoreNetworkApp.Forms.Editors.ItemRows;

namespace StoreNetworkApp.Forms.Editors;

public sealed class RevenueReportEditForm : Form
{
    private readonly RevenueReport _model;
    private readonly BindingList<SaleItemRow> _rows = new();

    private readonly ComboBox _cbSeller;
    private readonly DateTimePicker _dtDate;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, AutoGenerateColumns = false };

    public RevenueReportEditForm(RevenueReport model, List<Seller> sellers, List<Product> products)
    {
        _model = model;

        Text = "Отчет выручки продавца";
        Width = 900;
        Height = 520;
        StartPosition = FormStartPosition.CenterParent;

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 70 };
        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 55 };

        _cbSeller = FormLayout.MakeComboBox(120, 15, 450);
        _cbSeller.DataSource = sellers;
        _cbSeller.DisplayMember = nameof(Seller.FullName);

        _dtDate = FormLayout.MakeDate(120, 40, 200);

        topPanel.Controls.Add(FormLayout.MakeLabel("Продавец:", 20, 15, 90));
        topPanel.Controls.Add(_cbSeller);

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
            DataPropertyName = nameof(SaleItemRow.ProductId),
            DataSource = products,
            DisplayMember = nameof(Product.Name),
            ValueMember = nameof(Product.Id),
            Width = 420
        };
        var colQty = new DataGridViewTextBoxColumn { HeaderText = "Кол-во", DataPropertyName = nameof(SaleItemRow.Quantity), Width = 120 };
        var colRev = new DataGridViewTextBoxColumn { HeaderText = "Выручка", DataPropertyName = nameof(SaleItemRow.Revenue), Width = 120 };

        _grid.Columns.AddRange(colProduct, colQty, colRev);
        _grid.DataSource = _rows;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        if (_model.SellerId != Guid.Empty)
        {
            var sel = sellers.FirstOrDefault(s => s.Id == _model.SellerId);
            if (sel is not null) _cbSeller.SelectedItem = sel;
        }
        _dtDate.Value = _model.Date == default ? DateTime.Today : _model.Date;

        foreach (var i in _model.Items)
            _rows.Add(new SaleItemRow { ProductId = i.ProductId, Quantity = i.Quantity, Revenue = i.Revenue });

        btnAdd.Click += (_, _) =>
        {
            if (products.Count == 0) return;
            _rows.Add(new SaleItemRow { ProductId = products[0].Id, Quantity = 1, Revenue = 0 });
        };
        btnRemove.Click += (_, _) =>
        {
            if (_grid.CurrentRow?.DataBoundItem is SaleItemRow row)
                _rows.Remove(row);
        };

        ok.Click += (_, _) => Apply();
    }

    private void Apply()
    {
        if (_cbSeller.SelectedItem is Seller sel)
            _model.SellerId = sel.Id;

        _model.Date = _dtDate.Value.Date;

        _model.Items = _rows.Select(r => new SaleItem
        {
            ProductId = r.ProductId,
            Quantity = r.Quantity,
            Revenue = r.Revenue
        }).ToList();
    }
}
