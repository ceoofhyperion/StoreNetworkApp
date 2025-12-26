using System;
using System.Windows.Forms;
using StoreNetworkApp.Models;
using StoreNetworkApp.Models.Enums;

namespace StoreNetworkApp.Forms.Editors;

public sealed class ProductEditForm : Form
{
    private readonly Product _model;

    private readonly TextBox _tbName;
    private readonly ComboBox _cbUnit;

    public ProductEditForm(Product model)
    {
        _model = model;

        Text = "Товар";
        Width = 450;
        Height = 200;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        _tbName = FormLayout.MakeTextBox(170, 20);
        _cbUnit = FormLayout.MakeComboBox(170, 55);
        _cbUnit.DataSource = Enum.GetValues(typeof(UnitOfMeasure));

        Controls.Add(FormLayout.MakeLabel("Название:", 20, 20));
        Controls.Add(_tbName);

        Controls.Add(FormLayout.MakeLabel("Ед. изм.:", 20, 55));
        Controls.Add(_cbUnit);

        var ok = FormLayout.MakeOkButton(170, 100);
        var cancel = FormLayout.MakeCancelButton(170, 100);

        AcceptButton = ok;
        CancelButton = cancel;

        Controls.Add(ok);
        Controls.Add(cancel);

        _tbName.Text = _model.Name;
        _cbUnit.SelectedItem = _model.Unit;

        ok.Click += (_, _) => Apply();
    }

    private void Apply()
    {
        _model.Name = _tbName.Text.Trim();
        _model.Unit = (UnitOfMeasure)(_cbUnit.SelectedItem ?? UnitOfMeasure.Piece);
    }
}
