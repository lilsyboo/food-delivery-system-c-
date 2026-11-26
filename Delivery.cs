using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22.Models
{
    // Клас за доставка — представя доставката на една поръчка от куриер
    public class Delivery
    {
        // Име на куриера който доставя поръчката
        public string CourierName { get; set; }

        // Очаквано време за доставка (например "35 минути")
        public string EstimatedTime { get; set; }

        // Поръчката която се доставя
        public Order Order { get; set; }

        // Метод за присвояване на поръчка към доставката
        // o — поръчката която се присвоява на куриера
        public void AssignOrder(Order o) => Order = o;

        // Метод за проследяване на поръчката
        // Връща текстова информация за текущото местоположение на поръчката
        public string TrackOrder() => $"Поръчка №{Order.OrderID} е при {CourierName}.";
    }
}
