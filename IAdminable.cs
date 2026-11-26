using _11a_15__22.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22
{

    // Интерфейс за административни функции — дефинира договор за управление на ресторанти и продукти
    // Имплементира се от Admin класа
    public interface IAdminable
    {
        // Метод за добавяне на нов ресторант в системата
        // restaurant — ресторантът който се добавя
        void AddRestaurant(Restaurant restaurant);

        // Метод за изтриване на ресторант от системата
        // restaurant — ресторантът който се изтрива
        void DeleteRestaurant(Restaurant restaurant);

        // Метод за добавяне на нов продукт в менюто
        // product — продуктът който се добавя
        void AddProduct(Product product);

        // Метод за изтриване на продукт от менюто
        // product — продуктът който се изтрива
        void DeleteProduct(Product product);
    }
}
