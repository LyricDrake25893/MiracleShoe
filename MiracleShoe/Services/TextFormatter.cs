using System.Globalization;

namespace MiracleShoe.Services;

public static class TextFormatter
{
    private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");

    public static string Money(decimal amount)
    {
        return amount.ToString("N2", RussianCulture) + " ₽";
    }

    public static string Size(decimal sizeValue)
    {
        return sizeValue.ToString("0.#", RussianCulture);
    }

    public static string Date(DateOnly date)
    {
        return date.ToString("dd.MM.yyyy", RussianCulture);
    }

    public static string FullName(string lastName, string firstName, string? middleName)
    {
        return $"{lastName} {firstName} {middleName}".Trim();
    }
}