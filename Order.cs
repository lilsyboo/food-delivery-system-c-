using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22
{
    // Изброен тип за статусите на поръчката
    // Представя всички възможни състояния на една поръчка
    public enum OrderStatus
    {
        Pending,    // Очаква обработка — поръчката е създадена но не е приета
        Preparing,  // Приготвя се — ресторантът обработва поръчката
        OnTheWay,   // На път — куриерът е взел поръчката и я доставя
        Delivered,  // Доставена — поръчката е получена от клиента
        Cancelled   // Отказана — поръчката е анулирана
    }

    // Клас за поръчка — представя една завършена поръчка от клиент
    public class Order
    {
        // Уникален идентификатор на поръчката (генерира се случайно)
        public int OrderID { get; set; }

        // Списък с продуктите в поръчката
        public List<Product> Products { get; set; } = new List<Product>();

        // Обща цена на поръчката в EUR
        public decimal TotalPrice { get; set; }

        // Текущ статус на поръчката
        public OrderStatus Status { get; set; }

        // Дата и час на създаване на поръчката
        public DateTime Date { get; set; }

        // Метод за обновяване на статуса на поръчката
        // newStatus — новият статус който се задава
        public void UpdateStatus(OrderStatus newStatus) => Status = newStatus;
    }
}
