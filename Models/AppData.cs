using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingList.Models
{
    public class AppData
    {
        public List<string> Categories {get;set;} = new();
        public List<string> Stores {get;set;} = new();
        public List<ProductItem> Products {get;set;} = new();
        public List<Recipe> Recipes {get;set;} = new();
    }
}