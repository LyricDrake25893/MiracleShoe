using MiracleShoe.Services;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.ListItems;

public class CartLine
{
    public CartLine(
        int stockItemId,
        string productName,
        string manufacturerName,
        decimal sizeValue,
        int quantity,
        decimal unitPrice,
        int availableQuantity)
    {
        StockItemId = stockItemId;
        ProductName = productName;
        ManufacturerName = manufacturerName;
        SizeValue = sizeValue;
        Quantity = quantity;
        UnitPrice = unitPrice;
        AvailableQuantity = availableQuantity;
    }

    public int StockItemId { get; }

    public string ProductName { get; }

    public string ManufacturerName { get; }

    public decimal SizeValue { get; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; }

    public int AvailableQuantity { get; }

    public string Title => $"{ManufacturerName} | {ProductName}";

    public string SizeText => $"Размер: {Services.TextFormatter.Size(SizeValue)}";

    public string UnitPriceText => Services.TextFormatter.Money(UnitPrice);

    public decimal Total => UnitPrice * Quantity;

    public string TotalText => Services.TextFormatter.Money(Total);
}