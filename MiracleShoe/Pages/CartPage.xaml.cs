using MiracleShoe.ListItems;
using MiracleShoe.Models;
using MiracleShoe.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.Pages;

public partial class CartPage : Page
{
    public CartPage()
    {
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        if (!CurrentSession.IsAuthorized)
        {
            MessageService.ShowWarning(
                "Оформить заказ может только авторизованный пользователь. Войдите в систему под своим логином.",
                "Требуется вход");
            return;
        }

        ClientPanel.Visibility = CurrentSession.IsStaff ? Visibility.Visible : Visibility.Collapsed;

        if (CurrentSession.IsStaff && ClientComboBox.ItemsSource == null)
        {
            LoadClients();
        }

        ShowCart();
    }

    private void LoadClients()
    {
        try
        {
            using ShoeStoreContext context = new ShoeStoreContext();

            List<UserOption> clients = context.AppUsers
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .AsEnumerable()
                .Select(user => new UserOption(
                    user.UserId, Services.TextFormatter.FullName(user.LastName, user.FirstName, user.MiddleName)))
                .ToList();

            ClientComboBox.ItemsSource = clients;
            ClientComboBox.SelectedItem = clients.FirstOrDefault(client => client.UserId == CurrentSession.User?.UserId);
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }
    }

    private void ShowCart()
    {
        CartListBox.ItemsSource = null;
        CartListBox.ItemsSource = CurrentSession.Cart;

        decimal total = CurrentSession.Cart.Sum(line => line.Total);
        TotalTextBlock.Text = $"Итого: {Services.TextFormatter.Money(total)}";
        EmptyTextBlock.Visibility = CurrentSession.Cart.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void IncreaseButton_Click(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is not CartLine line)
        {
            return;
        }

        if (line.Quantity >= line.AvailableQuantity)
        {
            MessageService.ShowWarning(
                $"Больше {line.AvailableQuantity} пар этого размера в наличии нет. Выберите другой размер в карточке товара.",
                "Недостаточно товара");
            return;
        }

        line.Quantity++;
        ShowCart();
    }

    private void DecreaseButton_Click(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is not CartLine line)
        {
            return;
        }

        if (line.Quantity <= 1)
        {
            MessageService.ShowWarning(
                "Минимальное количество — 1 пара. Чтобы убрать позицию из заказа, нажмите «Удалить».",
                "Минимальное количество");
            return;
        }

        line.Quantity--;
        ShowCart();
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is not CartLine line)
        {
            return;
        }

        bool isConfirmed = MessageService.Confirm(
            $"Убрать из заказа «{line.Title}» ({line.SizeText.ToLower()})?",
            "Удаление позиции");

        if (!isConfirmed)
        {
            return;
        }

        CurrentSession.Cart.Remove(line);
        ShowCart();
    }

    private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentSession.Cart.Count > 0)
        {
            bool isConfirmed = MessageService.ConfirmIrreversible(
                "Все выбранные позиции будут удалены из заказа, вернуть их нельзя. Отказаться от заказа?",
                "Отказ от заказа");

            if (!isConfirmed)
            {
                return;
            }
        }

        CurrentSession.Cart.Clear();
        OpenStartPage();
    }

    private void ConfirmOrderButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentSession.Cart.Count == 0)
        {
            MessageService.ShowWarning(
                "В заказе нет товаров. Добавьте хотя бы одну позицию в карточке товара.",
                "Пустой заказ");
            return;
        }

        int clientUserId = CurrentSession.User!.UserId;

        if (CurrentSession.IsStaff)
        {
            if (ClientComboBox.SelectedItem is not UserOption selectedClient)
            {
                MessageService.ShowWarning(
                    "Клиент не выбран. Выберите клиента в списке и повторите подтверждение заказа.",
                    "Не выбран клиент");
                return;
            }

            clientUserId = selectedClient.UserId;
        }

        decimal total = CurrentSession.Cart.Sum(line => line.Total);
        bool isConfirmed = MessageService.Confirm(
            $"Подтвердить заказ на сумму {Services.TextFormatter.Money(total)}?",
            "Подтверждение заказа");

        if (!isConfirmed)
        {
            return;
        }

        try
        {
            int orderId = OrderService.CreateOrder(clientUserId, CurrentSession.Cart);
            CurrentSession.Cart.Clear();

            MessageService.ShowInformation($"Заказ №{orderId} оформлен.", "Заказ оформлен");
            OpenStartPage();
        }
        catch (OrderException exception)
        {
            MessageService.ShowWarning(exception.Message, "Заказ не оформлен");
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }
    }

    private void OpenStartPage()
    {
        if (CurrentSession.IsStaff)
        {
            MainWindow.ShowPage(new OrdersPage(), true);
        }
        else
        {
            MainWindow.ShowPage(new CatalogPage(), true);
        }
    }
}