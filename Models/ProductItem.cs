using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ShoppingList.Models
{
    public partial class ProductItem : ObservableObject
    {
        [ObservableProperty]
        private Guid _id = Guid.NewGuid();
        [ObservableProperty]
        private string _name = string.Empty;
        [ObservableProperty]
        private string _unit = "szt.";
        [ObservableProperty]
        private double _quantity = 1;
        [ObservableProperty]
        private bool _isPurchased;
        [ObservableProperty]
        private bool _isOptional;
        [ObservableProperty]
        private string _categoryName = "Inne";
        [ObservableProperty]
        private string _storeName = "Dowolny";

    }
}