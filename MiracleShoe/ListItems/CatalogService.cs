using MiracleShoe.Models;
using MiracleShoe.Services;
using Microsoft.EntityFrameworkCore;

namespace MiracleShoe.ListItems;

public static class CatalogService
{
    public static List<CatalogItem> LoadCatalog()
    {
        using ShoeStoreContext context = new ShoeStoreContext();

        HashSet<int> productIdsWithOrders =
            DiscountCalculator.GetProductIdsWithOrdersInPreviousMonth(context, DateTime.Today);

        List<Product> products = context.Products
            .Include(product => product.Category)
            .Include(product => product.Manufacturer)
            .Include(product => product.StockItems)
            .AsNoTracking()
            .ToList();

        List<CatalogItem> items = new List<CatalogItem>();

        foreach (Product product in products)
        {
            bool hasOrders = productIdsWithOrders.Contains(product.ProductId);
            decimal finalPrice = DiscountCalculator.CalculateFinalPrice(product.Price, hasOrders);
            items.Add(new CatalogItem(product, finalPrice));
        }

        return items;
    }
}