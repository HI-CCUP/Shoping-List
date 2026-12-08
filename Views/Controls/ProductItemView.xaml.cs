using System.Windows.Input;
using ShoppingList.Models;

namespace ShoppingList.Views.Controls;

public partial class ProductItemView : ContentView
{
    public static readonly BindableProperty DeleteCommandProperty =
        BindableProperty.Create(nameof(DeleteCommand), typeof(ICommand), typeof(ProductItemView));

    public static readonly BindableProperty ItemChangedCommandProperty =
        BindableProperty.Create(nameof(ItemChangedCommand), typeof(ICommand), typeof(ProductItemView));

    public ICommand? DeleteCommand
    {
        get => (ICommand?)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public ICommand? ItemChangedCommand
    {
        get => (ICommand?)GetValue(ItemChangedCommandProperty);
        set => SetValue(ItemChangedCommandProperty, value);
    }

    public ProductItemView()
    {
        InitializeComponent();
    }

    private void OnIncreaseClicked(object sender, EventArgs e)
{
    System.Diagnostics.Debug.WriteLine($"[PLUS] BindingContext={BindingContext?.GetType().Name}, HasCommand={ItemChangedCommand != null}, CanExecute={ItemChangedCommand?.CanExecute(BindingContext)}");

    if (BindingContext is ProductItem item)
    {
        item.Quantity += 1;
        System.Diagnostics.Debug.WriteLine($"[PLUS] Nowa ilość w pamięci: {item.Name} -> {item.Quantity}");
        ItemChangedCommand?.Execute(item);
    }
}

    private void OnDecreaseClicked(object sender, EventArgs e)
    {
        if (BindingContext is ProductItem item)
        {
            var step = item.Quantity > 1 ? 1.0 : 0.5;
            var next = item.Quantity - step;
            if (next > 0)
            {
                item.Quantity = next;
                ItemChangedCommand?.Execute(item);
            }
        }
    }

    private void OnQuantityCompleted(object sender, EventArgs e)
    {
        if (sender is Entry entry && BindingContext is ProductItem item)
        {
            ApplyQuantityFromText(entry, item);
            entry.Unfocus();
        }
    }

    private void OnQuantityUnfocused(object sender, FocusEventArgs e)
    {
        if (sender is Entry entry && BindingContext is ProductItem item)
        {
            ApplyQuantityFromText(entry, item);
        }
    }

    private void ApplyQuantityFromText(Entry entry, ProductItem item)
    {
        var normalized = (entry.Text ?? string.Empty).Trim().Replace(',', '.');

        if (double.TryParse(
                normalized,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var parsed) && parsed > 0)
        {
            item.Quantity = parsed;
        }
        else
        {
            entry.Text = item.Quantity.ToString(System.Globalization.CultureInfo.CurrentCulture);
        }

        ItemChangedCommand?.Execute(item);
    }

    private void OnPurchasedCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (BindingContext is ProductItem item)
        {
            ItemChangedCommand?.Execute(item);
        }
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (BindingContext is ProductItem item)
        {
            DeleteCommand?.Execute(item);
        }
    }
}