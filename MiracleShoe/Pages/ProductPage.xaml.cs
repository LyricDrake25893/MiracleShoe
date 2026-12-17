using Microsoft.EntityFrameworkCore;
using MiracleShoe.ListItems;
using MiracleShoe.Models;
using MiracleShoe.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.TextFormatting;

namespace MiracleShoe.Pages;

public partial class ProductPage : Page
{
    private readonly int productId;

    private string productName = string.Empty;

    private string manufacturerName = string.Empty;

    private decimal finalPrice;

    public ProductPage(int productId)
    {
        InitializeComponent();
        this.productId = productId;
        DataObject.AddPastingHandler(QuantityTextBox, QuantityTextBox_Pasting);
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        OrderPanel.Visibility = CurrentSession.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
        UpdateCartButton();
        LoadProduct();
    }

    private void LoadProduct()
    {
        try
        {
            using ShoeStoreContext context = new ShoeStoreContext();

            Product? product = context.Products
                .Include(item => item.Category)
                .Include(item => item.Manufacturer)
                .Include(item => item.StockItems)
                .ThenInclude(stockItem => stockItem.Size)
                .AsNoTracking()
                .FirstOrDefault(item => item.ProductId == productId);

            if (product == null)
            {
                MessageService.ShowWarning(
                    "Эта модель больше не найдена в каталоге. Вернитесь к списку товаров и выберите другую.",
                    "Товар не найден");
                GoBackIfPossible();
                return;
            }

            HashSet<int> productIdsWithOrders =
                DiscountCalculator.GetProductIdsWithOrdersInPreviousMonth(context, DateTime.Today);
            finalPrice = DiscountCalculator.CalculateFinalPrice(
                product.Price, productIdsWithOrders.Contains(product.ProductId));

            productName = product.ProductName;
            manufacturerName = product.Manufacturer.ManufacturerName;

            ProductImage.Source = ImageLoader.Load(product.ImageFileName);
            ManufacturerTextBlock.Text = manufacturerName;
            ProductNameTextBlock.Text = productName;
            CategoryTextBlock.Text = product.Category.CategoryName;
            PriceTextBlock.Text = Services.TextFormatter.Money(finalPrice);
            CompositionTextBlock.Text = product.Composition;
            DescriptionTextBlock.Text = product.Description;

            List<StockItem> orderedStockItems = product.StockItems
                .OrderBy(stockItem => stockItem.Size.SizeValue)
                .ToList();

            SizeRangeTextBlock.Text = string.Join(
                ", ", orderedStockItems.Select(stockItem => Services.TextFormatter.Size(stockItem.Size.SizeValue)));

            FillAvailableSizes(orderedStockItems);
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }
    }

    private void FillAvailableSizes(List<StockItem> stockItems)
    {
        int? selectedStockItemId = (SizeComboBox.SelectedItem as SizeOption)?.StockItemId;

        List<SizeOption> availableSizes = stockItems
            .Where(stockItem => stockItem.Quantity > 0)
            .Select(stockItem => new SizeOption(stockItem.StockItemId, stockItem.Size.SizeValue, stockItem.Quantity))
            .ToList();

        SizeComboBox.ItemsSource = availableSizes;
        SizeComboBox.SelectedItem = availableSizes.FirstOrDefault(option => option.StockItemId == selectedStockItemId);
    }

    private void UpdateCartButton()
    {
        OpenCartButton.Content = $"Перейти к заказу ({CurrentSession.Cart.Count})";
    }

    private void GoBackIfPossible()
    {
        if (NavigationService != null && NavigationService.CanGoBack)
        {
            NavigationService.GoBack();
        }
    }

    private void AddToOrderButton_Click(object sender, RoutedEventArgs e)
    {
        if (SizeComboBox.SelectedItem is not SizeOption selectedSize)
        {
            MessageService.ShowWarning(
                "Размер не выбран. Выберите нужный размер в списке «Доступные для заказа размеры».",
                "Не выбран размер");
            return;
        }

        if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
        {
            MessageService.ShowWarning(
                "Количество пар указано неверно. Введите целое число больше нуля, например 1.",
                "Неверное количество");
            QuantityTextBox.Focus();
            return;
        }

        int alreadyInOrder = CurrentSession.GetCartQuantity(selectedSize.StockItemId);
        int canAdd = selectedSize.StockQuantity - alreadyInOrder;

        if (quantity > canAdd)
        {
            MessageService.ShowWarning(
                $"Размер {Services.TextFormatter.Size(selectedSize.SizeValue)}: в наличии {selectedSize.StockQuantity} пар, "
                + $"из них уже в вашем заказе {alreadyInOrder}. Можно добавить не более {canAdd}. "
                + "Уменьшите количество или выберите другой размер.",
                "Недостаточно товара");
            return;
        }

        CartLine line = new CartLine(
            selectedSize.StockItemId,
            productName,
            manufacturerName,
            selectedSize.SizeValue,
            quantity,
            finalPrice,
            selectedSize.StockQuantity);

        CurrentSession.AddToCart(line);
        UpdateCartButton();

        MessageService.ShowInformation(
            "Товар добавлен в заказ. Можно выбрать другие позиции или перейти к оформлению заказа.",
            "Товар добавлен");
    }

    private void OpenCartButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new CartPage());
    }

    private void QuantityTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        bool isOnlyDigits = e.Text.All(char.IsDigit);
        e.Handled = !isOnlyDigits;
        QuantityHintTextBlock.Text = isOnlyDigits ? string.Empty : "В поле количества можно вводить только цифры.";
    }

    private void QuantityTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space)
        {
            e.Handled = true;
        }
    }

    private void QuantityTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        string? pastedText = e.DataObject.GetData(typeof(string)) as string;

        if (pastedText == null || !pastedText.All(char.IsDigit))
        {
            e.CancelCommand();
            QuantityHintTextBlock.Text = "В поле количества можно вводить только цифры.";
        }
    }
}