using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingList.Models
{
    public class RecipeIngredient
    {
        public string Name {get; set;} = string.Empty;
        public double Quantity {get; set;} = 1;
        public string Unit {get;set;} = "szt.";
        public string CategoryName {get; set;} = "Inne";
    }
}