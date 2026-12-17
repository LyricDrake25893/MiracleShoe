using MiracleShoe.Models;
using MiracleShoe.Services;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.ListItems;

public class OrderListItem
{
    public OrderListItem(CustomerOrder order)
    {
        OrderId = order.OrderId;
        OrderDate = order.OrderDate;
        ClientFullName = Services.TextFormatter.FullName(
            order.ClientUser.LastName, order.ClientUser.FirstName, order.ClientUser.MiddleName);
        Total = order.OrderItems.Sum(item => item.UnitPrice * item.Quantity);
    }

    public int OrderId { get; }

    public DateOnly OrderDate { get; }

    public string ClientFullName { get; }

    public decimal Total { get; }

    public string OrderDateText => Services.TextFormatter.Date(OrderDate);

    public string TotalText => Services.TextFormatter.Money(Total);
}