using System.Windows.Input;
using ShoppingList.Models;

namespace ShoppingList.Views.Controls;

public partial class CategorySectionView : ContentView
{
    public static readonly BindableProperty DeleteProductCommandProperty =
        BindableProperty.Create(nameof(DeleteProductCommand), typeof(ICommand), typeof(CategorySectionView));

    public static readonly BindableProperty ProductChangedCommandProperty =
        BindableProperty.Create(nameof(ProductChangedCommand), typeof(ICommand), typeof(CategorySectionView));

    public ICommand? DeleteProductCommand
    {
        get => (ICommand?)GetValue(DeleteProductCommandProperty);
        set => SetValue(DeleteProductCommandProperty, value);
    }

    public ICommand? ProductChangedCommand
    {
        get => (ICommand?)GetValue(ProductChangedCommandProperty);
        set => SetValue(ProductChangedCommandProperty, value);
    }

    public CategorySectionView()
    {
        InitializeComponent();
    }

    private void OnHeaderTapped(object sender, TappedEventArgs e)
    {
        if (BindingContext is CategoryGroup group)
        {
            group.IsExpanded = !group.IsExpanded;
        }
    }
}