using System;
using System.Linq;
using System.Windows.Forms;
using StoreNetworkApp.Models;

namespace StoreNetworkApp.Forms.Editors;

public sealed class DepartmentEditForm : Form
{
    private readonly Department _model;

    private readonly ComboBox _cbStore;
    private readonly TextBox _tbName;

    public DepartmentEditForm(Department model, List<Store> stores)
    {
        _model = model;

        Text = "Отдел";
        Width = 520;
        Height = 210;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        _cbStore = FormLayout.MakeComboBox(170, 20, 300);
        _cbStore.DataSource = stores;
        _cbStore.DisplayMember = nameof(Store.Name);

        _tbName = FormLayout.MakeTextBox(170, 55, 300);

        Controls.Add(FormLayout.MakeLabel("Магазин:", 20, 20));
        Controls.Add(_cbStore);

        Controls.Add(FormLayout.MakeLabel("Название:", 20, 55));
        Controls.Add(_tbName);

        var ok = FormLayout.MakeOkButton(170, 110);
        var cancel = FormLayout.MakeCancelButton(170, 110);
        AcceptButton = ok;
        CancelButton = cancel;

        Controls.Add(ok);
        Controls.Add(cancel);

        if (_model.StoreId != Guid.Empty)
        {
            var st = stores.FirstOrDefault(s => s.Id == _model.StoreId);
            if (st is not null) _cbStore.SelectedItem = st;
        }
        _tbName.Text = _model.Name;

        ok.Click += (_, _) => Apply();
    }

    private void Apply()
    {
        if (_cbStore.SelectedItem is Store st)
            _model.StoreId = st.Id;

        _model.Name = _tbName.Text.Trim();
    }
}
