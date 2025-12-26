using System.Windows.Forms;
using StoreNetworkApp.Models;

namespace StoreNetworkApp.Forms.Editors;

public sealed class SupplierEditForm : Form
{
    private readonly Supplier _model;

    private readonly TextBox _tbName;
    private readonly TextBox _tbDirector;
    private readonly TextBox _tbPhone;
    private readonly TextBox _tbBank;
    private readonly TextBox _tbAccount;
    private readonly TextBox _tbInn;

    private readonly TextBox _tbRegion;
    private readonly TextBox _tbCity;
    private readonly TextBox _tbStreet;
    private readonly TextBox _tbHouse;
    private readonly TextBox _tbApartment;

    public SupplierEditForm(Supplier model)
    {
        _model = model;

        Text = "Поставщик";
        Width = 650;
        Height = 430;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        int l1 = 20, l2 = 190;
        int top = 20, step = 30;

        _tbName = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Название:", l1, top)); Controls.Add(_tbName); top += step;
        _tbDirector = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Руководитель (ФИО):", l1, top)); Controls.Add(_tbDirector); top += step;
        _tbPhone = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Телефон:", l1, top)); Controls.Add(_tbPhone); top += step;
        _tbBank = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Банк:", l1, top)); Controls.Add(_tbBank); top += step;
        _tbAccount = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Расчётный счёт:", l1, top)); Controls.Add(_tbAccount); top += step;
        _tbInn = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("ИНН:", l1, top)); Controls.Add(_tbInn); top += step + 10;

        Controls.Add(new Label { Text = "Адрес", Left = l1, Top = top, Width = 200, Font = new Font(Font, FontStyle.Bold) });
        top += step;

        _tbRegion = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Регион:", l1, top)); Controls.Add(_tbRegion); top += step;
        _tbCity = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Город:", l1, top)); Controls.Add(_tbCity); top += step;
        _tbStreet = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Улица:", l1, top)); Controls.Add(_tbStreet); top += step;
        _tbHouse = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Дом:", l1, top)); Controls.Add(_tbHouse); top += step;
        _tbApartment = FormLayout.MakeTextBox(l2, top); Controls.Add(FormLayout.MakeLabel("Квартира:", l1, top)); Controls.Add(_tbApartment); top += step;

        var ok = FormLayout.MakeOkButton(l2, top + 10);
        var cancel = FormLayout.MakeCancelButton(l2, top + 10);

        AcceptButton = ok;
        CancelButton = cancel;

        Controls.Add(ok);
        Controls.Add(cancel);

        // bind
        _tbName.Text = _model.Name;
        _tbDirector.Text = _model.DirectorFullName;
        _tbPhone.Text = _model.Phone;
        _tbBank.Text = _model.Bank;
        _tbAccount.Text = _model.AccountNumber;
        _tbInn.Text = _model.Inn;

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
        _model.DirectorFullName = _tbDirector.Text.Trim();
        _model.Phone = _tbPhone.Text.Trim();
        _model.Bank = _tbBank.Text.Trim();
        _model.AccountNumber = _tbAccount.Text.Trim();
        _model.Inn = _tbInn.Text.Trim();

        _model.Address.Region = _tbRegion.Text.Trim();
        _model.Address.City = _tbCity.Text.Trim();
        _model.Address.Street = _tbStreet.Text.Trim();
        _model.Address.House = _tbHouse.Text.Trim();
        _model.Address.Apartment = _tbApartment.Text.Trim();
    }
}
