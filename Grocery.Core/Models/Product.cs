using CommunityToolkit.Mvvm.ComponentModel;
using System.Globalization;

namespace Grocery.Core.Models
{
    public partial class Product : Model
    {
        [ObservableProperty]
        public int stock;

        [ObservableProperty]
        public double price;
        public DateOnly ShelfLife { get; set; }
        public Product(int id, string name, int stock, double price) : this(id, name, stock, price, default) { }

        public Product(int id, string name, int stock, double price, DateOnly shelfLife) : base(id, name) 
        {
            Stock = stock;
            ShelfLife = shelfLife;
            Price = price;
        }
        public override string? ToString()
        {
            return $"{Name} - €{Price} - {Stock} op voorraad";
        }
    }
}
