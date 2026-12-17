using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using MiracleShoe.Pages;
using MiracleShoe.Services;

namespace MiracleShoe
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigated += MainFrame_Navigated;
            MainFrame.Navigate(new LoginPage());
        }
        public static void ShowPage(Page page, bool clearHistory)
        {
            MainWindow mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo(page, clearHistory);
        }

        private void NavigateTo(Page page, bool clearHistory)
        {
            if (clearHistory)
            {
                MainFrame.Navigated += ClearHistoryAfterNavigation;
            }

            MainFrame.Navigate(page);
        }

        private void ClearHistoryAfterNavigation(object? sender, NavigationEventArgs e)
        {
            MainFrame.Navigated -= ClearHistoryAfterNavigation;

            while (MainFrame.CanGoBack)
            {
                MainFrame.RemoveBackEntry();
            }

            UpdateHeader();
        }

        private void MainFrame_Navigated(object? sender, NavigationEventArgs e)
        {
            UpdateHeader();
        }

        private void UpdateHeader()
        {
            BackButton.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;

            if (MainFrame.Content is Page page)
            {
                Title = $"Чудо Обувь — {page.Title}";
                PageTitleTextBlock.Text = page.Title;
            }

            UserPanel.Visibility = MainFrame.Content is LoginPage ? Visibility.Collapsed : Visibility.Visible;

            if (CurrentSession.IsAuthorized)
            {
                UserNameTextBlock.Text = $"{CurrentSession.FullName} ({CurrentSession.RoleName})";
                SignButton.Content = "Выйти";
            }
            else
            {
                UserNameTextBlock.Text = "Гость";
                SignButton.Content = "Войти";
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void SignButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentSession.IsAuthorized && CurrentSession.Cart.Count > 0)
            {
                bool isConfirmed = MessageService.ConfirmIrreversible(
                    "У вас есть неоформленный заказ. При выходе он будет потерян. Выйти из системы?",
                    "Выход из системы");

                if (!isConfirmed)
                {
                    return;
                }
            }

            CurrentSession.SignOut();
            NavigateTo(new LoginPage(), true);
        }
    }
}
