using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using StoreNetworkApp.Models;
using StoreNetworkApp.Forms.Editors.ItemRows;

namespace StoreNetworkApp.Forms.Editors;

public sealed class StoreRequestEditForm : Form
{
    private readonly StoreRequest _model;
    private readonly BindingList<RequestItemRow> _rows = new();

    private readonly ComboBox _cbStore;
    private readonly DateTimePicker _dtDate;
    private readonly TextBox _tbStatus;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, AutoGenerateColumns = false };

    public StoreRequestEditForm(StoreRequest model, List<Store> stores, List<Product> products)
    {
        _model = model;

        Text = "Заявка магазина";
        Width = 900;
        Height = 540;
        StartPosition = FormStartPosition.CenterParent;

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 90 };
        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 55 };

        _cbStore = FormLayout.MakeComboBox(120, 15, 450);
        _cbStore.DataSource = stores;
        _cbStore.DisplayMember = nameof(Store.Name);

        _dtDate = FormLayout.MakeDate(120, 40, 200);
        _tbStatus = FormLayout.MakeTextBox(120, 65, 450);

        topPanel.Controls.Add(FormLayout.MakeLabel("Магазин:", 20, 15, 90));
        topPanel.Controls.Add(_cbStore);

        topPanel.Controls.Add(FormLayout.MakeLabel("Дата:", 20, 40, 90));
        topPanel.Controls.Add(_dtDate);

        topPanel.Controls.Add(FormLayout.MakeLabel("Статус:", 20, 65, 90));
        topPanel.Controls.Add(_tbStatus);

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
            DataPropertyName = nameof(RequestItemRow.ProductId),
            DataSource = products,
            DisplayMember = nameof(Product.Name),
            ValueMember = nameof(Product.Id),
            Width = 420
        };
        var colQty = new DataGridViewTextBoxColumn { HeaderText = "Кол-во", DataPropertyName = nameof(RequestItemRow.Quantity), Width = 120 };

        _grid.Columns.AddRange(colProduct, colQty);
        _grid.DataSource = _rows;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        if (_model.StoreId != Guid.Empty)
        {
            var st = stores.FirstOrDefault(s => s.Id == _model.StoreId);
            if (st is not null) _cbStore.SelectedItem = st;
        }
        _dtDate.Value = _model.Date == default ? DateTime.Today : _model.Date;
        _tbStatus.Text = _model.Status;

        foreach (var i in _model.Items)
            _rows.Add(new RequestItemRow { ProductId = i.ProductId, Quantity = i.Quantity });

        btnAdd.Click += (_, _) =>
        {
            if (products.Count == 0) return;
            _rows.Add(new RequestItemRow { ProductId = products[0].Id, Quantity = 1 });
        };
        btnRemove.Click += (_, _) =>
        {
            if (_grid.CurrentRow?.DataBoundItem is RequestItemRow row)
                _rows.Remove(row);
        };

        ok.Click += (_, _) => Apply();
    }

    private void Apply()
    {
        if (_cbStore.SelectedItem is Store st)
            _model.StoreId = st.Id;

        _model.Date = _dtDate.Value.Date;
        _model.Status = _tbStatus.Text.Trim();

        _model.Items = _rows.Select(r => new StoreRequestItem
        {
            ProductId = r.ProductId,
            Quantity = r.Quantity
        }).ToList();
    }
}
