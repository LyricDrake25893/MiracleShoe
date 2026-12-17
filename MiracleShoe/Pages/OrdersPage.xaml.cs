using System.Windows;
using System.Windows.Controls;
using MiracleShoe.ListItems;
using MiracleShoe.Models;
using MiracleShoe.Services;
using Microsoft.EntityFrameworkCore;

namespace MiracleShoe.Pages;

public partial class OrdersPage : Page
{
    public OrdersPage()
    {
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        if (!CurrentSession.IsStaff)
        {
            MessageService.ShowWarning(
                "Список заказов доступен только менеджеру и администратору.",
                "Доступ запрещён");
            return;
        }

        LoadOrders();
    }

    private void LoadOrders()
    {
        try
        {
            using ShoeStoreContext context = new ShoeStoreContext();

            List<OrderListItem> orders = context.CustomerOrders
                .Include(order => order.ClientUser)
                .Include(order => order.OrderItems)
                .AsNoTracking()
                .OrderByDescending(order => order.OrderDate)
                .ThenByDescending(order => order.OrderId)
                .AsEnumerable()
                .Select(order => new OrderListItem(order))
                .ToList();

            OrdersDataGrid.ItemsSource = orders;
            EmptyTextBlock.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }
    }

    private OrderListItem? GetSelectedOrder()
    {
        if (OrdersDataGrid.SelectedItem is OrderListItem selectedOrder)
        {
            return selectedOrder;
        }

        MessageService.ShowWarning("Заказ не выбран. Выберите заказ в списке и повторите действие.", "Не выбран заказ");
        return null;
    }

    private void AddOrderButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new CatalogPage());
    }

    private void CatalogButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new CatalogPage());
    }

    private void OrderDetailsButton_Click(object sender, RoutedEventArgs e)
    {
        OrderListItem? selectedOrder = GetSelectedOrder();

        if (selectedOrder != null)
        {
            NavigationService.Navigate(new OrderDetailsPage(selectedOrder.OrderId));
        }
    }

    private void OrdersDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (OrdersDataGrid.SelectedItem is OrderListItem selectedOrder)
        {
            NavigationService.Navigate(new OrderDetailsPage(selectedOrder.OrderId));
        }
    }

    private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
    {
        OrderListItem? selectedOrder = GetSelectedOrder();

        if (selectedOrder == null)
        {
            return;
        }

        bool isConfirmed = MessageService.ConfirmIrreversible(
            $"Удалить заказ №{selectedOrder.OrderId} от {selectedOrder.OrderDateText} "
            + $"(клиент: {selectedOrder.ClientFullName})? Это действие нельзя отменить. "
            + "Товары из заказа вернутся в остатки каталога.",
            "Удаление заказа");

        if (!isConfirmed)
        {
            return;
        }

        try
        {
            OrderService.DeleteOrder(selectedOrder.OrderId);
        }
        catch (OrderException exception)
        {
            MessageService.ShowWarning(exception.Message, "Заказ не удалён");
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }

        LoadOrders();
    }
}