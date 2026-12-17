using System.Windows;

namespace MiracleShoe.Services
{
    public static class MessageService
    {
        public static void ShowInformation(string text, string title)
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void ShowWarning(string text, string title)
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void ShowError(string text, string title)
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void ShowDatabaseError(Exception exception)
        {
            string text = "Не удалось выполнить операцию с базой данных. "
                + "Проверьте, что SQL Server запущен, а строка подключения в методе OnConfiguring файла Models/ShoeStoreContext.cs указана верно, "
                + "затем повторите действие.\n\nПодробности: " + exception.Message;
            ShowError(text, "Ошибка базы данных");
        }

        public static bool Confirm(string text, string title)
        {
            MessageBoxResult result = MessageBox.Show(text, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }

        public static bool ConfirmIrreversible(string text, string title)
        {
            MessageBoxResult result = MessageBox.Show(
                text, title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
            return result == MessageBoxResult.Yes;
        }
    }
}
