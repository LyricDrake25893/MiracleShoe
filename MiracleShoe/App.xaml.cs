using System.Windows;
using System.Windows.Threading;
using MiracleShoe.Services;

namespace MiracleShoe
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageService.ShowError(
                "В программе произошла непредвиденная ошибка. Повторите действие. "
                + "Если ошибка повторяется, сообщите о ней администратору.\n\nПодробности: " + e.Exception.Message,
                "Непредвиденная ошибка");
            e.Handled = true;
        }
    }

}
