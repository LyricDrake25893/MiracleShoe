using Microsoft.EntityFrameworkCore;
using MiracleShoe.ListItems;
using MiracleShoe.Models;
using MiracleShoe.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.Pages;

public partial class OrderDetailsPage : Page
{
    private readonly int orderId;

    public OrderDetailsPage(int orderId)
    {
        InitializeComponent();
        this.orderId = orderId;
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        if (!CurrentSession.IsStaff)
        {
            MessageService.ShowWarning(
                "Состав заказа доступен только менеджеру и администратору.",
                "Доступ запрещён");
            return;
        }

        EditDatePanel.Visibility = CurrentSession.IsAdministrator ? Visibility.Visible : Visibility.Collapsed;
        DeleteItemButton.Visibility = CurrentSession.IsAdministrator ? Visibility.Visible : Visibility.Collapsed;
        OrderDatePicker.DisplayDateEnd = DateTime.Today;

        LoadOrder();
    }

    private void LoadOrder()
    {
        try
        {
            using ShoeStoreContext context = new ShoeStoreContext();

            CustomerOrder? order = context.CustomerOrders
                .Include(item => item.ClientUser)
                .Include(item => item.OrderItems)
                .ThenInclude(orderItem => orderItem.StockItem)
                .ThenInclude(stockItem => stockItem.Product)
                .ThenInclude(product => product.Manufacturer)
                .Include(item => item.OrderItems)
                .ThenInclude(orderItem => orderItem.StockItem)
                .ThenInclude(stockItem => stockItem.Size)
                .AsNoTracking()
                .FirstOrDefault(item => item.OrderId == orderId);

            if (order == null)
            {
                MessageService.ShowWarning(
                    "Заказ не найден: возможно, он уже удалён. Вернитесь к списку заказов и обновите его.",
                    "Заказ не найден");
                GoBackIfPossible();
                return;
            }

            OrderTitleTextBlock.Text = $"Заказ №{order.OrderId} от {Services.TextFormatter.Date(order.OrderDate)}";
            ClientTextBlock.Text = "Клиент: " + Services.TextFormatter.FullName(
                order.ClientUser.LastName, order.ClientUser.FirstName, order.ClientUser.MiddleName);
            OrderDatePicker.SelectedDate = order.OrderDate.ToDateTime(TimeOnly.MinValue);

            List<OrderLineItem> lines = order.OrderItems
                .Select(orderItem => new OrderLineItem(orderItem))
                .ToList();

            OrderItemsDataGrid.ItemsSource = lines;
            TotalTextBlock.Text = $"Итого: {Services.TextFormatter.Money(lines.Sum(line => line.Total))}";
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }
    }

    private void GoBackIfPossible()
    {
        if (NavigationService != null && NavigationService.CanGoBack)
        {
            NavigationService.GoBack();
        }
    }

    private void SaveDateButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrderDatePicker.SelectedDate == null)
        {
            MessageService.ShowWarning(
                "Дата указана неверно. Выберите дату в календаре или введите её в формате ДД.ММ.ГГГГ.",
                "Неверная дата");
            return;
        }

        DateOnly newDate = DateOnly.FromDateTime(OrderDatePicker.SelectedDate.Value);

        if (newDate > DateOnly.FromDateTime(DateTime.Today))
        {
            MessageService.ShowWarning(
                "Дата заказа не может быть в будущем. Выберите сегодняшнюю или более раннюю дату.",
                "Неверная дата");
            return;
        }

        try
        {
            OrderService.UpdateOrderDate(orderId, newDate);
            MessageService.ShowInformation("Дата заказа изменена.", "Дата изменена");
        }
        catch (OrderException exception)
        {
            MessageService.ShowWarning(exception.Message, "Дата не изменена");
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }

        LoadOrder();
    }

    private void DeleteItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrderItemsDataGrid.SelectedItem is not OrderLineItem selectedLine)
        {
            MessageService.ShowWarning(
                "Позиция не выбрана. Выберите строку в таблице и повторите удаление.",
                "Не выбрана позиция");
            return;
        }

        bool isConfirmed = MessageService.ConfirmIrreversible(
            $"Удалить из заказа «{selectedLine.ProductTitle}», размер {selectedLine.SizeText}? "
            + "Это действие нельзя отменить. Товар вернётся в остатки каталога.",
            "Удаление позиции заказа");

        if (!isConfirmed)
        {
            return;
        }

        try
        {
            OrderService.DeleteOrderItem(selectedLine.OrderItemId);
        }
        catch (OrderException exception)
        {
            MessageService.ShowWarning(exception.Message, "Позиция не удалена");
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }

        LoadOrder();
    }
}