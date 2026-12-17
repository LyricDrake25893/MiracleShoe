using MiracleShoe.Models;

namespace MiracleShoe.Services;

public static class DiscountCalculator
{
    public const decimal DiscountRate = 0.25m;

     public static HashSet<int> GetProductIdsWithOrdersInPreviousMonth(
        ShoeStoreContext context, DateTime calculationDate)
    {
        DateTime firstDayOfCurrentMonth = new DateTime(calculationDate.Year, calculationDate.Month, 1);
        DateOnly periodStart = DateOnly.FromDateTime(firstDayOfCurrentMonth.AddMonths(-1));
        DateOnly periodEnd = DateOnly.FromDateTime(firstDayOfCurrentMonth);

        List<int> productIds = context.OrderItems
            .Where(item => item.Order.OrderDate >= periodStart && item.Order.OrderDate < periodEnd)
            .Select(item => item.StockItem.ProductId)
            .Distinct()
            .ToList();

        return new HashSet<int>(productIds);
    }

    public static decimal CalculateFinalPrice(decimal price, bool hasOrdersInPreviousMonth)
    {
        if (hasOrdersInPreviousMonth)
        {
            return price;
        }

        return Math.Round(price * (1 - DiscountRate), 2, MidpointRounding.AwayFromZero);
    }
}