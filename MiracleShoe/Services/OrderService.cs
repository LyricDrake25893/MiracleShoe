using MiracleShoe.ListItems;
using MiracleShoe.Models;
using Microsoft.EntityFrameworkCore;

namespace MiracleShoe.Services;

public static class OrderService
{
    public static int CreateOrder(int clientUserId, IReadOnlyList<CartLine> lines)
    {
        using ShoeStoreContext context = new ShoeStoreContext();

        CustomerOrder order = new CustomerOrder
        {
            OrderDate = DateOnly.FromDateTime(DateTime.Today),
            ClientUserId = clientUserId
        };

        foreach (CartLine line in lines)
        {
            StockItem? stockItem = context.StockItems.FirstOrDefault(item => item.StockItemId == line.StockItemId);
            int availableQuantity = stockItem?.Quantity ?? 0;

            if (stockItem == null || availableQuantity < line.Quantity)
            {
                throw new OrderException(
                    $"Товара «{line.Title}» ({line.SizeText.ToLower()}) осталось {availableQuantity} пар, "
                    + $"а в заказе указано {line.Quantity}. Уменьшите количество или удалите позицию из заказа.");
            }

            stockItem.Quantity -= line.Quantity;

            order.OrderItems.Add(new OrderItem
            {
                StockItemId = line.StockItemId,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice
            });
        }

        context.CustomerOrders.Add(order);
        context.SaveChanges();

        return order.OrderId;
    }

    public static void DeleteOrder(int orderId)
    {
        using ShoeStoreContext context = new ShoeStoreContext();

        CustomerOrder? order = context.CustomerOrders
            .Include(item => item.OrderItems)
            .ThenInclude(orderItem => orderItem.StockItem)
            .FirstOrDefault(item => item.OrderId == orderId);

        if (order == null)
        {
            throw new OrderException("Заказ не найден: возможно, он уже был удалён. Обновите список заказов.");
        }

        foreach (OrderItem orderItem in order.OrderItems)
        {
            orderItem.StockItem.Quantity += orderItem.Quantity;
        }

        context.CustomerOrders.Remove(order);
        context.SaveChanges();
    }

    public static void DeleteOrderItem(int orderItemId)
    {
        using ShoeStoreContext context = new ShoeStoreContext();

        OrderItem? orderItem = context.OrderItems
            .Include(item => item.StockItem)
            .FirstOrDefault(item => item.OrderItemId == orderItemId);

        if (orderItem == null)
        {
            throw new OrderException("Позиция не найдена: возможно, она уже была удалена. Обновите страницу.");
        }

        int itemsCount = context.OrderItems.Count(item => item.OrderId == orderItem.OrderId);

        if (itemsCount == 1)
        {
            throw new OrderException(
                "В заказе должна остаться хотя бы одна позиция. "
                + "Чтобы убрать заказ целиком, удалите его в списке заказов.");
        }

        orderItem.StockItem.Quantity += orderItem.Quantity;
        context.OrderItems.Remove(orderItem);
        context.SaveChanges();
    }

    public static void UpdateOrderDate(int orderId, DateOnly newDate)
    {
        using ShoeStoreContext context = new ShoeStoreContext();

        CustomerOrder? order = context.CustomerOrders.FirstOrDefault(item => item.OrderId == orderId);

        if (order == null)
        {
            throw new OrderException("Заказ не найден: возможно, он уже был удалён. Обновите список заказов.");
        }

        order.OrderDate = newDate;
        context.SaveChanges();
    }
}