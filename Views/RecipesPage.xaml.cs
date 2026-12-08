using ShoppingList.ViewModels;

namespace ShoppingList.Views;

public partial class RecipesPage : ContentPage
{
    private readonly RecipesViewModel _viewModel;

    public RecipesPage(RecipesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            _viewModel.Load();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[RecipesPage.OnAppearing] Błąd ładowania danych: {ex}");
        }
    }
}