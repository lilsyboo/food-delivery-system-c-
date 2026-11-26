using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _11a_15__22.Models;
using _11a_15__22;
namespace _11a_15__22.Models
{
    // Клас за клиент — наследява User и имплементира IOrderable интерфейса
    // Представя обикновен потребител който може да поръчва храна
    public class Customer : User, IOrderable
    {
        // Количка с продукти — съдържа CartItem обекти с продукт и количество
        public List<CartItem> Cart { get; set; } = new List<CartItem>();

        // История на всички поръчки на клиента
        public List<Order> OrderHistory { get; set; } = new List<Order>();

        // Списък с любими продукти на клиента
        public List<Product> Favorites { get; set; } = new List<Product>();

        // Имплементация на абстрактния метод Login от User
        // Проверява дали въведените данни съвпадат с тези на обекта
        public override bool Login(string username, string password)
        {
            return this.Username == username && this.Password == password;
        }

        // Метод за добавяне на продукт в количката
        // p — продуктът който се добавя
        // qty — количеството
        public void AddToCart(Product p, int qty)
        {
            Cart.Add(new CartItem { Product = p, Quantity = qty });
        }

        // Имплементация на CancelOrder от IOrderable интерфейса
        // Сменя статуса на поръчката на Cancelled
        public void CancelOrder(Order order)
        {
            order.UpdateStatus(OrderStatus.Cancelled);
        }

        // Метод за премахване на продукт от количката
        // item — елементът от количката който се премахва
        public void RemoveFromCart(CartItem item)
        {
            Cart.Remove(item);
        }

        // Имплементация на PlaceOrder от IOrderable интерфейса
        // Създава нова поръчка от текущото съдържание на количката
        public Order PlaceOrder()
        {
            var order = new Order
            {
                // Генерираме случаен ID за поръчката
                OrderID = new Random().Next(1000, 9999),
                // Вземаме само продуктите от CartItem обектите
                Products = Cart.Select(c => c.Product).ToList(),
                // Изчисляваме общата цена — цена * количество за всеки продукт
                TotalPrice = Cart.Sum(c => c.Product.Price * c.Quantity),
                // Задаваме начален статус Pending
                Status = OrderStatus.Pending,
                // Записваме текущата дата и час
                Date = DateTime.Now
            };

            // Добавяме поръчката в историята на клиента
            OrderHistory.Add(order);

            // Изчистваме количката след успешна поръчка
            Cart.Clear();

            return order;
        }
    }
}
