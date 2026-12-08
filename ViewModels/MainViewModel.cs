using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly DataService _dataService;
    private AppData _data = new();

    public ObservableCollection<CategoryGroup> CategoryGroups { get; } = new();
    public ObservableCollection<string> AvailableCategories { get; } = new();
    public ObservableCollection<string> AvailableStores { get; } = new();
    public List<string> AvailableUnits { get; } = new() { "szt.", "kg.", "g.", "l.", "ml.", "opak." };

    [ObservableProperty] private string _newProductName = string.Empty;
    [ObservableProperty] private double _newProductQuantity = 1;
    [ObservableProperty] private string _selectedUnit = "szt.";
    [ObservableProperty] private string _selectedCategory = string.Empty;
    [ObservableProperty] private string _selectedStore = "Dowolny";
    [ObservableProperty] private bool _newProductIsOptional;
    [ObservableProperty] private string _newCategoryName = string.Empty;

    public MainViewModel(DataService dataService)
    {
        _dataService = dataService;
        Title = "Lista zakupów";
    }

    [RelayCommand]
    public void Load()
    {
        _data = _dataService.LoadData();

        var previousCategory = SelectedCategory;
        var previousStore = SelectedStore;

        AvailableCategories.Clear();
        foreach (var cat in _data.Categories)
            AvailableCategories.Add(cat);

        SelectedCategory = AvailableCategories.FirstOrDefault(
                c => string.Equals(c, previousCategory, StringComparison.OrdinalIgnoreCase))
            ?? AvailableCategories.FirstOrDefault()
            ?? string.Empty;

        AvailableStores.Clear();
        foreach (var store in _data.Stores)
            AvailableStores.Add(store);

        SelectedStore = AvailableStores.FirstOrDefault(
                s => string.Equals(s, previousStore, StringComparison.OrdinalIgnoreCase))
            ?? (AvailableStores.FirstOrDefault(s => string.Equals(s, "Dowolny", StringComparison.OrdinalIgnoreCase))
                ?? AvailableStores.FirstOrDefault()
                ?? "Dowolny");

        RebuildCategoryGroups(_data.Categories);
    }

    private void RebuildCategoryGroups(IEnumerable<string>? orderedCategories = null)
    {
        var expandedStates = CategoryGroups
            .Where(g => !string.IsNullOrWhiteSpace(g.Name))
            .GroupBy(g => g.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(grp => grp.Key, grp => grp.First().IsExpanded, StringComparer.OrdinalIgnoreCase);

        var categories = (orderedCategories ?? _data.Categories)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var productCat in _data.Products
                     .Select(p => p.CategoryName?.Trim())
                     .Where(c => !string.IsNullOrWhiteSpace(c))
                     .Cast<string>())
        {
            if (!categories.Contains(productCat, StringComparer.OrdinalIgnoreCase))
                categories.Add(productCat);
        }

        CategoryGroups.Clear();

        foreach (var catName in categories)
        {
            var productsInCat = _data.Products
                .Where(p => string.Equals(p.CategoryName?.Trim(), catName, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.IsPurchased)
                .ThenBy(p => p.Name)
                .ToList();

            var isExpanded = expandedStates.TryGetValue(catName, out var exp) ? exp : true;

            CategoryGroups.Add(new CategoryGroup
            {
                Name = catName,
                IsExpanded = isExpanded,
                Products = new ObservableCollection<ProductItem>(productsInCat)
            });
        }
    }

    [RelayCommand]
    private void AddProduct()
    {
        if (string.IsNullOrWhiteSpace(NewProductName) || string.IsNullOrWhiteSpace(SelectedCategory))
            return;

        var product = new ProductItem
        {
            Name = NewProductName.Trim(),
            Quantity = NewProductQuantity > 0 ? NewProductQuantity : 1,
            Unit = SelectedUnit,
            CategoryName = SelectedCategory,
            StoreName = string.IsNullOrWhiteSpace(SelectedStore) ? "Dowolny" : SelectedStore,
            IsOptional = NewProductIsOptional,
            IsPurchased = false
        };

        _data.Products.Add(product);
        _dataService.SaveData(_data);

        NewProductName = string.Empty;
        NewProductQuantity = 1;
        NewProductIsOptional = false;

        RebuildCategoryGroups();
    }

    [RelayCommand]
    private void AddCategory()
    {
        var trimmed = NewCategoryName.Trim();
        if (string.IsNullOrWhiteSpace(trimmed) || _data.Categories.Contains(trimmed, StringComparer.OrdinalIgnoreCase))
            return;

        _data.Categories.Add(trimmed);
        AvailableCategories.Add(trimmed);
        SelectedCategory = trimmed;
        NewCategoryName = string.Empty;

        _dataService.SaveData(_data);
        RebuildCategoryGroups();
    }

    [RelayCommand]
    private void ProductChanged(ProductItem? item)
    {
        if (item == null)
            return;

        _dataService.SaveData(_data);
    }

    [RelayCommand]
    private void TogglePurchased(ProductItem? item)
    {
        if (item == null)
            return;

        item.IsPurchased = !item.IsPurchased;
        _dataService.SaveData(_data);
        RebuildCategoryGroups();
    }

    [RelayCommand]
    private void DeleteProduct(ProductItem? item)
    {
        if (item == null)
            return;

        _data.Products.RemoveAll(p => p.Id == item.Id);
        _dataService.SaveData(_data);
        RebuildCategoryGroups();
    }

    [RelayCommand]
    private async Task ExportListAsync()
    {
        await _dataService.ExportToFileAsync(_data);
    }

    [RelayCommand]
    private async Task ImportListAsync()
    {
        var imported = await _dataService.ImportFromFileAsync();
        if (imported == null)
            return;

        _data = imported;
        _dataService.SaveData(_data);
        Load();
    }
}