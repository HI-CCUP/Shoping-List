using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.ViewModels;

public partial class StoreListViewModel : BaseViewModel
{
    private readonly DataService _dataService;
    private AppData _data = new();

    public ObservableCollection<ProductItem> FilteredProducts { get; } = new();
    public ObservableCollection<string> StoreFilters { get; } = new();
    public List<string> SortOptions { get; } = new() { "Po kategorii", "Po nazwie", "Po ilości" };

    [ObservableProperty] private string _selectedStoreFilter = "Wszystkie sklepy";
    [ObservableProperty] private string _selectedSortOption = "Po kategorii";

    public StoreListViewModel(DataService dataService)
    {
        _dataService = dataService;
        Title = "Lista do sklepu";
    }

    partial void OnSelectedStoreFilterChanged(string value) => ApplyFilterAndSort();
    partial void OnSelectedSortOptionChanged(string value) => ApplyFilterAndSort();

    [RelayCommand]
    public void Load()
    {
        _data = _dataService.LoadData();

        var currentStore = SelectedStoreFilter;
        StoreFilters.Clear();
        StoreFilters.Add("Wszystkie sklepy");
        foreach (var store in _data.Stores)
            StoreFilters.Add(store);

        SelectedStoreFilter = StoreFilters.Contains(currentStore) ? currentStore : "Wszystkie sklepy";
        ApplyFilterAndSort();
    }

    private void ApplyFilterAndSort()
    {
        IEnumerable<ProductItem> query = _data.Products.Where(p => !p.IsPurchased);

        if (!string.IsNullOrEmpty(SelectedStoreFilter) && SelectedStoreFilter != "Wszystkie sklepy")
        {
            query = query.Where(p => string.Equals(p.StoreName, SelectedStoreFilter, StringComparison.OrdinalIgnoreCase));
        }

        query = SelectedSortOption switch
        {
            "Po nazwie" => query.OrderBy(p => p.Name),
            "Po ilości" => query.OrderByDescending(p => p.Quantity).ThenBy(p => p.Name),
            _ => query.OrderBy(p => p.CategoryName).ThenBy(p => p.Name)
        };

        FilteredProducts.Clear();
        foreach (var item in query)
        {
            FilteredProducts.Add(item);
        }
    }

    [RelayCommand]
    private void ProductChanged(ProductItem item)
    {
        if (item == null) return;

        if (!_data.Products.Contains(item))
        {
            var target = _data.Products.FirstOrDefault(p => p.Id == item.Id);
            if (target != null)
            {
                target.Quantity = item.Quantity;
                target.IsPurchased = item.IsPurchased;
            }
        }

        if (item.IsPurchased || SelectedSortOption == "Po ilości")
        {
            ApplyFilterAndSort();
        }

        _dataService.SaveData(_data);
    }

    [RelayCommand]
    private void DeleteProduct(ProductItem item)
    {
        if (item == null) return;

        _data.Products.RemoveAll(p => p.Id == item.Id);
        ApplyFilterAndSort();
        _dataService.SaveData(_data);
    }
}