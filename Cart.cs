using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22.Models
{
    // Клас за количка — управлява продуктите които клиентът иска да поръча
    // Капсулира логиката за добавяне, премахване и изчисляване на цената
    public class Cart
    {
        // Списък с елементите в количката — всеки CartItem съдържа продукт и количество
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        // Метод за добавяне на продукт в количката
        // product — продуктът който се добавя
        // quantity — количеството което се добавя
        public void AddItem(Product product, int quantity)
        {
            // Проверяваме дали продуктът вече е в количката
            var existing = Items.FirstOrDefault(i => i.Product.Name == product.Name);
            if (existing != null)
                // Ако продуктът вече е в количката — увеличаваме количеството
                existing.Quantity += quantity;
            else
                // Ако продуктът не е в количката — добавяме нов CartItem
                Items.Add(new CartItem { Product = product, Quantity = quantity });
        }

        // Метод за премахване на продукт от количката
        // item — елементът от количката който се премахва
        public void RemoveItem(CartItem item)
        {
            Items.Remove(item);
        }

        // Метод за изчисляване на общата цена на количката
        // Връща сумата от цена * количество за всеки продукт
        public decimal CalculateTotal()
        {
            return Items.Sum(i => i.Product.Price * i.Quantity);
        }

        // Метод за изчистване на количката
        // Премахва всички продукти от количката
        public void Clear()
        {
            Items.Clear();
        }
    }
}
