using MiracleShoe.Services;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.ListItems;

public class SizeOption
{
    public SizeOption(int stockItemId, decimal sizeValue, int stockQuantity)
    {
        StockItemId = stockItemId;
        SizeValue = sizeValue;
        StockQuantity = stockQuantity;
    }

    public int StockItemId { get; }

    public decimal SizeValue { get; }

    public int StockQuantity { get; }

    public string Display => $"{Services.TextFormatter.Size(SizeValue)} (в наличии: {StockQuantity})";
}