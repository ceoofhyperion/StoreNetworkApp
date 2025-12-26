using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using StoreNetworkApp.Models;
using StoreNetworkApp.Models.Enums;

namespace StoreNetworkApp.Forms.Editors;

public sealed class SellerEditForm : Form
{
    private readonly Seller _model;
    private readonly List<Store> _stores;
    private readonly List<Department> _departments;

    private readonly ComboBox _cbStore;
    private readonly ComboBox _cbDepartment;

    private readonly TextBox _tbLastName;
    private readonly TextBox _tbFirstName;
    private readonly TextBox _tbPatronymic;

    private readonly ComboBox _cbGender;
    private readonly NumericUpDown _numAge;

    private readonly TextBox _tbRegion;
    private readonly TextBox _tbCity;
    private readonly TextBox _tbStreet;
    private readonly TextBox _tbHouse;
    private readonly TextBox _tbApartment;

    private readonly NumericUpDown _numExperience;
    private readonly ComboBox _cbQualification;

    public SellerEditForm(Seller model, List<Store> stores, List<Department> departments)
    {
        _model = model;
        _stores = stores;
        _departments = departments;

        Text = "Продавец";
        Width = 760;
        Height = 540;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        int l1 = 20, l2 = 210;
        int top = 20, step = 30;

        _cbStore = FormLayout.MakeComboBox(l2, top, 500);
        _cbStore.DataSource = stores;
        _cbStore.DisplayMember = nameof(Store.Name);
        Controls.Add(FormLayout.MakeLabel("Магазин:", l1, top, 180));
        Controls.Add(_cbStore);
        top += step;

        _cbDepartment = FormLayout.MakeComboBox(l2, top, 500);
        Controls.Add(FormLayout.MakeLabel("Отдел:", l1, top, 180));
        Controls.Add(_cbDepartment);
        top += step + 5;

        _tbLastName = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Фамилия:", l1, top, 180)); Controls.Add(_tbLastName); top += step;
        _tbFirstName = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Имя:", l1, top, 180)); Controls.Add(_tbFirstName); top += step;
        _tbPatronymic = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Отчество:", l1, top, 180)); Controls.Add(_tbPatronymic); top += step;

        _cbGender = FormLayout.MakeComboBox(l2, top, 240);
        _cbGender.DataSource = Enum.GetValues(typeof(Gender));
        _numAge = FormLayout.MakeNumber(l2 + 260, top, 14, 120, 120, 0);

        Controls.Add(FormLayout.MakeLabel("Пол / Возраст:", l1, top, 180));
        Controls.Add(_cbGender);
        Controls.Add(_numAge);
        top += step + 5;

        Controls.Add(new Label { Text = "Адрес", Left = l1, Top = top, Width = 200, Font = new Font(Font, FontStyle.Bold) });
        top += step;

        _tbRegion = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Регион:", l1, top, 180)); Controls.Add(_tbRegion); top += step;
        _tbCity = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Город:", l1, top, 180)); Controls.Add(_tbCity); top += step;
        _tbStreet = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Улица:", l1, top, 180)); Controls.Add(_tbStreet); top += step;
        _tbHouse = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Дом:", l1, top, 180)); Controls.Add(_tbHouse); top += step;
        _tbApartment = FormLayout.MakeTextBox(l2, top, 500); Controls.Add(FormLayout.MakeLabel("Квартира:", l1, top, 180)); Controls.Add(_tbApartment); top += step + 5;

        _numExperience = FormLayout.MakeNumber(l2, top, 0, 80, 120, 0);
        _cbQualification = FormLayout.MakeComboBox(l2 + 140, top, 360);
        _cbQualification.DataSource = Enum.GetValues(typeof(Qualification));

        Controls.Add(FormLayout.MakeLabel("Стаж / Квалификация:", l1, top, 180));
        Controls.Add(_numExperience);
        Controls.Add(_cbQualification);
        top += step + 20;

        var ok = FormLayout.MakeOkButton(l2, top);
        var cancel = FormLayout.MakeCancelButton(l2, top);
        AcceptButton = ok;
        CancelButton = cancel;

        Controls.Add(ok);
        Controls.Add(cancel);

        _cbStore.SelectedIndexChanged += (_, _) => RebindDepartments();

        if (_model.StoreId != Guid.Empty)
        {
            var st = stores.FirstOrDefault(s => s.Id == _model.StoreId);
            if (st is not null) _cbStore.SelectedItem = st;
        }
        RebindDepartments();

        if (_model.DepartmentId != Guid.Empty)
        {
            var dep = FilteredDepartments().FirstOrDefault(d => d.Id == _model.DepartmentId);
            if (dep is not null) _cbDepartment.SelectedItem = dep;
        }

        _tbLastName.Text = _model.LastName;
        _tbFirstName.Text = _model.FirstName;
        _tbPatronymic.Text = _model.Patronymic;

        _cbGender.SelectedItem = _model.Gender;
        _numAge.Value = Math.Clamp(_model.Age, 14, 120);

        _tbRegion.Text = _model.Address.Region;
        _tbCity.Text = _model.Address.City;
        _tbStreet.Text = _model.Address.Street;
        _tbHouse.Text = _model.Address.House;
        _tbApartment.Text = _model.Address.Apartment;

        _numExperience.Value = Math.Clamp(_model.WorkExperienceYears, 0, 80);
        _cbQualification.SelectedItem = _model.Qualification;

        ok.Click += (_, _) => Apply();
    }

    private IEnumerable<Department> FilteredDepartments()
    {
        if (_cbStore.SelectedItem is not Store st) return Enumerable.Empty<Department>();
        return _departments.Where(d => d.StoreId == st.Id).ToList();
    }

    private void RebindDepartments()
    {
        var list = FilteredDepartments().ToList();
        _cbDepartment.DataSource = list;
        _cbDepartment.DisplayMember = nameof(Department.Name);
        if (list.Count > 0 && _cbDepartment.SelectedItem is null)
            _cbDepartment.SelectedIndex = 0;
    }

    private void Apply()
    {
        if (_cbStore.SelectedItem is Store st)
            _model.StoreId = st.Id;

        if (_cbDepartment.SelectedItem is Department dep)
            _model.DepartmentId = dep.Id;

        _model.LastName = _tbLastName.Text.Trim();
        _model.FirstName = _tbFirstName.Text.Trim();
        _model.Patronymic = _tbPatronymic.Text.Trim();

        _model.Gender = (Gender)(_cbGender.SelectedItem ?? Gender.Female);
        _model.Age = (int)_numAge.Value;

        _model.Address.Region = _tbRegion.Text.Trim();
        _model.Address.City = _tbCity.Text.Trim();
        _model.Address.Street = _tbStreet.Text.Trim();
        _model.Address.House = _tbHouse.Text.Trim();
        _model.Address.Apartment = _tbApartment.Text.Trim();

        _model.WorkExperienceYears = (int)_numExperience.Value;
        _model.Qualification = (Qualification)(_cbQualification.SelectedItem ?? Qualification.Seller);
    }
}
