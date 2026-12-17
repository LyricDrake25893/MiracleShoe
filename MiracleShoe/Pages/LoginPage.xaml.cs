using System.Windows;
using System.Windows.Controls;
using MiracleShoe.Models;
using MiracleShoe.Services;
using Microsoft.EntityFrameworkCore;

namespace MiracleShoe.Pages;

public partial class LoginPage : Page
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        LoginTextBox.Focus();
    }

    private void SignInButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();

        if (login.Length == 0)
        {
            MessageService.ShowWarning(
                "Логин не указан. Введите логин из списка пользователей системы и нажмите «Войти».",
                "Логин не указан");
            LoginTextBox.Focus();
            return;
        }

        AppUser? user;

        try
        {
            using ShoeStoreContext context = new ShoeStoreContext();
            user = context.AppUsers
                .Include(appUser => appUser.Role)
                .FirstOrDefault(appUser => appUser.UserLogin == login);
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
            return;
        }

        if (user == null)
        {
            MessageService.ShowError(
                $"Пользователь с логином «{login}» не найден. "
                + "Проверьте, что логин введён без пробелов и ошибок, и повторите ввод.",
                "Ошибка входа");
            LoginTextBox.SelectAll();
            LoginTextBox.Focus();
            return;
        }

        CurrentSession.SignIn(user);
        MainWindow.ShowPage(new CatalogPage(), true);
    }

    private void GuestButton_Click(object sender, RoutedEventArgs e)
    {
        CurrentSession.SignOut();
        MainWindow.ShowPage(new CatalogPage(), true);
    }
}