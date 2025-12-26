using System;
using System.Windows.Forms;
using StoreNetworkApp.Forms;
using StoreNetworkApp.Services;

namespace StoreNetworkApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dataStore = new JsonDataStore();
        dataStore.LoadOrCreateDefault();

        Application.Run(new MainForm(dataStore));
    }
}
