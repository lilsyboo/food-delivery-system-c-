using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22
{
    // Клас за хранителен продукт — представя един артикул от менюто
    public class Product
    {
        // Име на продукта (например "Маргарита", "Капучино")
        public string Name { get; set; }

        // Цена на продукта в EUR
        public decimal Price { get; set; }

        // Категория на продукта (например "Пица", "Напитки", "Десерти")
        public string Category { get; set; }

        // Описание на продукта — съставки, начин на приготвяне и т.н.
        public string Description { get; set; }

        // Налично количество от продукта
        public int Quantity { get; set; }

        // Метод за обновяване на наличното количество
        // amount — количеството което се добавя или изважда
        public void UpdateStock(int amount) => Quantity += amount;

        // Метод за получаване на информация за продукта като текст
        public string GetInfo() => $"{Name} - {Price:F2} лв.";
    }

}
