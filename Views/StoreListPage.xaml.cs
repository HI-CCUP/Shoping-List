using ShoppingList.ViewModels;

namespace ShoppingList.Views;

public partial class StoreListPage : ContentPage
{
    private readonly StoreListViewModel _viewModel;

    public StoreListPage(StoreListViewModel viewModel)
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
            System.Diagnostics.Debug.WriteLine($"[StoreListPage.OnAppearing] Błąd ładowania danych: {ex}");
        }
    }
}