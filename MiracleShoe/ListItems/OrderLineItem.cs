using MiracleShoe.Models;
using MiracleShoe.Services;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.ListItems;

public class OrderLineItem
{
    public OrderLineItem(OrderItem orderItem)
    {
        OrderItemId = orderItem.OrderItemId;
        ProductTitle = $"{orderItem.StockItem.Product.Manufacturer.ManufacturerName} | "
            + orderItem.StockItem.Product.ProductName;
        SizeText = Services.TextFormatter.Size(orderItem.StockItem.Size.SizeValue);
        Quantity = orderItem.Quantity;
        UnitPrice = orderItem.UnitPrice;
    }

    public int OrderItemId { get; }

    public string ProductTitle { get; }

    public string SizeText { get; }

    public int Quantity { get; }

    public decimal UnitPrice { get; }

    public decimal Total => UnitPrice * Quantity;

    public string UnitPriceText => Services.TextFormatter.Money(UnitPrice);

    public string TotalText => Services.TextFormatter.Money(Total);
}