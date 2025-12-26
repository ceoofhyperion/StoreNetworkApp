using System.Drawing;
using System.Windows.Forms;

namespace StoreNetworkApp.Forms.Editors;

public static class FormLayout
{
    public static Label MakeLabel(string text, int left, int top, int width = 140)
        => new() { Text = text, Left = left, Top = top + 4, Width = width };

    public static TextBox MakeTextBox(int left, int top, int width = 260)
        => new() { Left = left, Top = top, Width = width };

    public static ComboBox MakeComboBox(int left, int top, int width = 260)
        => new() { Left = left, Top = top, Width = width, DropDownStyle = ComboBoxStyle.DropDownList };

    public static DateTimePicker MakeDate(int left, int top, int width = 260)
        => new() { Left = left, Top = top, Width = width, Format = DateTimePickerFormat.Short };

    public static NumericUpDown MakeNumber(int left, int top, decimal min, decimal max, int width = 120, int decimals = 2)
        => new()
        {
            Left = left, Top = top, Width = width,
            Minimum = min, Maximum = max,
            DecimalPlaces = decimals,
            ThousandsSeparator = true
        };

    public static Button MakeOkButton(int left, int top)
        => new() { Text = "OK", Left = left, Top = top, Width = 100, DialogResult = DialogResult.OK };

    public static Button MakeCancelButton(int left, int top)
        => new() { Text = "Отмена", Left = left + 110, Top = top, Width = 100, DialogResult = DialogResult.Cancel };
}
