using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.ViewModels;

public partial class RecipesViewModel : BaseViewModel
{
    private readonly DataService _dataService;
    private readonly MauiAlertService _alertService;
    private AppData _data = new();

    public ObservableCollection<Recipe> Recipes { get; } = new();
    public ObservableCollection<RecipeIngredient> DraftIngredients { get; } = new();
    public ObservableCollection<string> Categories { get; } = new();
    public List<string> Units { get; } = new() { "szt.", "kg.", "g.", "l.", "ml.", "opak." };

    [ObservableProperty] private string _newRecipeTitle = string.Empty;
    [ObservableProperty] private string _newRecipeDescription = string.Empty;
    [ObservableProperty] private string _ingName = string.Empty;
    [ObservableProperty] private double _ingQuantity = 1;
    [ObservableProperty] private string _ingUnit = "szt.";
    [ObservableProperty] private string _ingCategory = "Inne";

    public RecipesViewModel(DataService dataService, MauiAlertService alertService)
    {
        _dataService = dataService;
        _alertService = alertService;
        Title = "Przepisy";
    }

    [RelayCommand]
    public void Load()
    {
        _data = _dataService.LoadData();

        Recipes.Clear();
        foreach (var r in _data.Recipes)
            Recipes.Add(r);

        Categories.Clear();
        foreach (var c in _data.Categories)
            Categories.Add(c);

        if (Categories.Any())
            IngCategory = Categories.First();
    }

    [RelayCommand]
    private void AddDraftIngredient()
    {
        if (string.IsNullOrWhiteSpace(IngName)) return;

        DraftIngredients.Add(new RecipeIngredient
        {
            Name = IngName.Trim(),
            Quantity = IngQuantity > 0 ? IngQuantity : 1,
            Unit = IngUnit,
            CategoryName = IngCategory
        });

        IngName = string.Empty;
        IngQuantity = 1;
    }

    [RelayCommand]
    private void SaveNewRecipe()
    {
        if (string.IsNullOrWhiteSpace(NewRecipeTitle) || !DraftIngredients.Any())
            return;

        var recipe = new Recipe
        {
            Title = NewRecipeTitle.Trim(),
            Description = NewRecipeDescription.Trim(),
            Ingredients = DraftIngredients.ToList()
        };

        _data.Recipes.Add(recipe);
        _dataService.SaveData(_data);
        Recipes.Add(recipe);

        NewRecipeTitle = string.Empty;
        NewRecipeDescription = string.Empty;
        DraftIngredients.Clear();
    }

    [RelayCommand]
    private async Task ImportRecipeToShoppingListAsync(Recipe? recipe)
    {
        if (recipe == null)
            return;

        foreach (var ing in recipe.Ingredients)
        {
            var ingCategory = string.IsNullOrWhiteSpace(ing.CategoryName)
                ? "Inne"
                : ing.CategoryName.Trim();

            if (!_data.Categories.Contains(ingCategory, StringComparer.OrdinalIgnoreCase))
                _data.Categories.Add(ingCategory);

            var existing = _data.Products.FirstOrDefault(p =>
                !p.IsPurchased &&
                p.Name.Equals(ing.Name, StringComparison.OrdinalIgnoreCase) &&
                p.Unit.Equals(ing.Unit, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                existing.Quantity += ing.Quantity;
            }
            else
            {
                _data.Products.Add(new ProductItem
                {
                    Name = ing.Name,
                    Quantity = ing.Quantity,
                    Unit = ing.Unit,
                    CategoryName = ingCategory,
                    StoreName = "Dowolny"
                });
            }
        }

        _dataService.SaveData(_data);

        var page = Shell.Current?.CurrentPage;
        if (page != null)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await _alertService.ShowAlertAsync(
                    "Sukces",
                    $"Dodano składniki z przepisu \"{recipe.Title}\" do listy zakupów.",
                    "OK");
            });
        }
    }
}