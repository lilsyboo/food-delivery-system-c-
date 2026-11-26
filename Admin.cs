using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _11a_15__22.Models;
using _11a_15__22;
namespace _11a_15__22.Models
{
    // Клас за администратор — наследява User и имплементира IAdminable интерфейса
    // Има разширени права за управление на ресторанти и продукти
    public class Admin : User, IAdminable
    {
        // Имплементация на AddRestaurant от IAdminable интерфейса
        // Добавя нов ресторант в глобалния списък с ресторанти
        // restaurant — ресторантът който се добавя
        public void AddRestaurant(Restaurant restaurant)
        {
            DataManager.Restaurants.Add(restaurant);
        }

        // Имплементация на DeleteRestaurant от IAdminable интерфейса
        // Премахва ресторант от глобалния списък с ресторанти
        // restaurant — ресторантът който се премахва
        public void DeleteRestaurant(Restaurant restaurant)
        {
            DataManager.Restaurants.Remove(restaurant);
        }

        // Имплементация на AddProduct от IAdminable интерфейса
        // Добавя нов продукт в системата
        // product — продуктът който се добавя
        public void AddProduct(Product product)
        {
            // Логика за добавяне на продукт към меню на ресторант
        }

        // Имплементация на DeleteProduct от IAdminable интерфейса
        // Премахва продукт от системата
        // product — продуктът който се изтрива
        public void DeleteProduct(Product product)
        {
            // Логика за изтриване на продукт от меню на ресторант
        }

        // Имплементация на абстрактния метод Login от User
        // Администраторът се удостоверява чрез системата — винаги връща true
        public override bool Login(string username, string password)
        {
            return true;
        }
    }
}
