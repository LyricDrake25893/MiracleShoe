using MiracleShoe.Models;
using MiracleShoe.Services;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.ListItems;

// Модель обуви в том виде, в котором она показывается в каталоге
public class CatalogItem
{
    private const int ManyPairsLimit = 5;

    private const int LowStockLimit = 3;

    public CatalogItem(Product product, decimal finalPrice)
    {
        ProductId = product.ProductId;
        ProductName = product.ProductName;
        Description = product.Description;
        CategoryName = product.Category.CategoryName;
        ManufacturerName = product.Manufacturer.ManufacturerName;
        Composition = product.Composition;
        FinalPrice = finalPrice;
        TotalQuantity = product.StockItems.Sum(stockItem => stockItem.Quantity);
        Image = ImageLoader.Load(product.ImageFileName);
    }

    public int ProductId { get; }

    public string ProductName { get; }

    public string Description { get; }

    public string CategoryName { get; }

    public string ManufacturerName { get; }

    public string Composition { get; }

    public decimal FinalPrice { get; }

    public int TotalQuantity { get; }

    public BitmapImage Image { get; }

    public string Title => $"{ManufacturerName} | {ProductName}";

    public string QuantityText => TotalQuantity > ManyPairsLimit ? "много" : "мало";
    public bool IsLowStock => TotalQuantity <= LowStockLimit;

    public string FinalPriceText => Services.TextFormatter.Money(FinalPrice);
}