using System.Windows.Forms;
using StoreNetworkApp.Models;

namespace StoreNetworkApp.Forms.Editors;

public sealed class StoreEditForm : Form
{
    private readonly Store _model;

    private readonly TextBox _tbName;

    private readonly TextBox _tbRegion;
    private readonly TextBox _tbCity;
    private readonly TextBox _tbStreet;
    private readonly TextBox _tbHouse;
    private readonly TextBox _tbApartment;

    public StoreEditForm(Store model)
    {
        _model = model;

        Text = "Магазин";
        Width = 600;
        Height = 360;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        int l1 = 20, l2 = 170;
        int top = 20, step = 30;

        _tbName = FormLayout.MakeTextBox(l2, top, 360);
        Controls.Add(FormLayout.MakeLabel("Название:", l1, top));
        Controls.Add(_tbName);
        top += step + 5;

        Controls.Add(new Label { Text = "Адрес", Left = l1, Top = top, Width = 200, Font = new Font(Font, FontStyle.Bold) });
        top += step;

        _tbRegion = FormLayout.MakeTextBox(l2, top, 360); Controls.Add(FormLayout.MakeLabel("Регион:", l1, top)); Controls.Add(_tbRegion); top += step;
        _tbCity = FormLayout.MakeTextBox(l2, top, 360); Controls.Add(FormLayout.MakeLabel("Город:", l1, top)); Controls.Add(_tbCity); top += step;
        _tbStreet = FormLayout.MakeTextBox(l2, top, 360); Controls.Add(FormLayout.MakeLabel("Улица:", l1, top)); Controls.Add(_tbStreet); top += step;
        _tbHouse = FormLayout.MakeTextBox(l2, top, 360); Controls.Add(FormLayout.MakeLabel("Дом:", l1, top)); Controls.Add(_tbHouse); top += step;
        _tbApartment = FormLayout.MakeTextBox(l2, top, 360); Controls.Add(FormLayout.MakeLabel("Квартира:", l1, top)); Controls.Add(_tbApartment); top += step;

        var ok = FormLayout.MakeOkButton(l2, top + 10);
        var cancel = FormLayout.MakeCancelButton(l2, top + 10);

        AcceptButton = ok;
        CancelButton = cancel;

        Controls.Add(ok);
        Controls.Add(cancel);

        _tbName.Text = _model.Name;
        _tbRegion.Text = _model.Address.Region;
        _tbCity.Text = _model.Address.City;
        _tbStreet.Text = _model.Address.Street;
        _tbHouse.Text = _model.Address.House;
        _tbApartment.Text = _model.Address.Apartment;

        ok.Click += (_, _) => Apply();
    }

    private void Apply()
    {
        _model.Name = _tbName.Text.Trim();

        _model.Address.Region = _tbRegion.Text.Trim();
        _model.Address.City = _tbCity.Text.Trim();
        _model.Address.Street = _tbStreet.Text.Trim();
        _model.Address.House = _tbHouse.Text.Trim();
        _model.Address.Apartment = _tbApartment.Text.Trim();
    }
}
