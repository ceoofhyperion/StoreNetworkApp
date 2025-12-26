using System.Windows.Forms;

namespace StoreNetworkApp.Forms.Ui;

public static class MessageBoxHelper
{
    public static void Error(string message) =>
        MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void Info(string message) =>
        MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(string message) =>
        MessageBox.Show(message, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
