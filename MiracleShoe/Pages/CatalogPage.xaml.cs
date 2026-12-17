using System.Windows;
using System.Windows.Controls;
using MiracleShoe.ListItems;
using MiracleShoe.Models;
using MiracleShoe.Services;

namespace MiracleShoe.Pages;

public partial class CatalogPage : Page
{
    private const string AllCategoriesText = "Все категории";

    private List<CatalogItem> catalogItems = new List<CatalogItem>();

    private bool isReady;

    public CatalogPage()
    {
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        isReady = false;

        ConfigureControlsForUser();
        LoadCategories();
        LoadCatalogItems();

        isReady = true;
        ShowItems();
    }

    private void ConfigureControlsForUser()
    {
        FilterPanel.Visibility = CurrentSession.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
        CartButton.Visibility = CurrentSession.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
        OrdersButton.Visibility = CurrentSession.IsStaff ? Visibility.Visible : Visibility.Collapsed;
        CartButton.Content = $"Текущий заказ ({CurrentSession.Cart.Count})";
    }

    private void LoadCategories()
    {
        string? selectedCategory = CategoryComboBox.SelectedItem as string;
        List<string> categories = new List<string> { AllCategoriesText };

        try
        {
            using ShoeStoreContext context = new ShoeStoreContext();
            categories.AddRange(context.Categories
                .OrderBy(category => category.CategoryName)
                .Select(category => category.CategoryName)
                .ToList());
        }
        catch (Exception exception)
        {
            MessageService.ShowDatabaseError(exception);
        }

        CategoryComboBox.ItemsSource = categories;

        if (selectedCategory != null && categories.Contains(selectedCategory))
        {
            CategoryComboBox.SelectedItem = selectedCategory;
        }
        else
        {
            CategoryComboBox.SelectedIndex = 0;
        }
    }

    private void LoadCatalogItems()
    {
        try
        {
            catalogItems = CatalogService.LoadCatalog();
        }
        catch (Exception exception)
        {
            catalogItems = new List<CatalogItem>();
            MessageService.ShowDatabaseError(exception);
        }
    }

    private void ShowItems()
    {
        IEnumerable<CatalogItem> items = catalogItems;

        string? selectedCategory = CategoryComboBox.SelectedItem as string;

        if (selectedCategory != null && selectedCategory != AllCategoriesText)
        {
            items = items.Where(item => item.CategoryName == selectedCategory);
        }

        string searchText = SearchTextBox.Text.Trim();

        if (searchText.Length > 0)
        {
            items = items.Where(item =>
                item.ProductName.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                || item.Description.Contains(searchText, StringComparison.CurrentCultureIgnoreCase));
        }

        switch (SortComboBox.SelectedIndex)
        {
            case 1:
                items = items.OrderBy(item => item.FinalPrice);
                break;
            case 2:
                items = items.OrderByDescending(item => item.FinalPrice);
                break;
        }

        List<CatalogItem> visibleItems = items.ToList();
        CatalogListBox.ItemsSource = visibleItems;
        EmptyTextBlock.Visibility = visibleItems.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (isReady)
        {
            ShowItems();
        }
    }

    private void FilterControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isReady)
        {
            ShowItems();
        }
    }

    private void CatalogListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CatalogListBox.SelectedItem is not CatalogItem selectedItem)
        {
            return;
        }

        CatalogListBox.SelectedItem = null;
        NavigationService.Navigate(new ProductPage(selectedItem.ProductId));
    }

    private void CartButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new CartPage());
    }

    private void OrdersButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new OrdersPage());
    }
}