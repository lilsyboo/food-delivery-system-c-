using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22.Models
{
    // Клас за ресторант — представя един ресторант в системата
    public class Restaurant
    {
        // Име на ресторанта (например "Pizza House", "Sushi Bar")
        public string Name { get; set; }

        // Адрес на ресторанта
        public string Address { get; set; }

        // Рейтинг на ресторанта (от 0.0 до 5.0)
        public double Rating { get; set; }

        // Меню на ресторанта — списък с всички налични продукти
        public List<Product> Menu { get; set; } = new List<Product>();

        // Метод за добавяне на продукт в менюто
        // p — продуктът който се добавя
        public void AddProduct(Product p) => Menu.Add(p);

        // Метод за премахване на продукт от менюто
        // p — продуктът който се премахва
        public void RemoveProduct(Product p) => Menu.Remove(p);
    }
}
