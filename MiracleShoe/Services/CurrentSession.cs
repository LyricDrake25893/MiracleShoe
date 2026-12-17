using MiracleShoe.ListItems;
using MiracleShoe.Models;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.Services;

public static class CurrentSession
{
    public static AppUser? User { get; private set; }

    public static string RoleName { get; private set; } = string.Empty;

    public static List<CartLine> Cart { get; } = new List<CartLine>();

    public static bool IsAuthorized => User != null;

    public static bool IsAdministrator => RoleName == AppRoles.Administrator;

    public static bool IsStaff => RoleName == AppRoles.Administrator || RoleName == AppRoles.Manager;

    public static string FullName
    {
        get
        {
            if (User == null)
            {
                return string.Empty;
            }

            return TextFormatter.FullName(User.LastName, User.FirstName, User.MiddleName);
        }
    }

    public static void SignIn(AppUser user)
    {
        User = user;
        RoleName = user.Role.RoleName;
        Cart.Clear();
    }

    public static void SignOut()
    {
        User = null;
        RoleName = string.Empty;
        Cart.Clear();
    }

    public static int GetCartQuantity(int stockItemId)
    {
        CartLine? line = Cart.FirstOrDefault(cartLine => cartLine.StockItemId == stockItemId);

        if (line == null)
        {
            return 0;
        }

        return line.Quantity;
    }

    public static void AddToCart(CartLine newLine)
    {
        CartLine? existingLine = Cart.FirstOrDefault(cartLine => cartLine.StockItemId == newLine.StockItemId);

        if (existingLine == null)
        {
            Cart.Add(newLine);
        }
        else
        {
            existingLine.Quantity += newLine.Quantity;
        }
    }
}