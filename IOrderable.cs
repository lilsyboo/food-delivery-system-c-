using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _11a_15__22.Models;
namespace _11a_15__22
{
    // Интерфейс за поръчване — дефинира договор за всички класове които могат да поръчват
    // Имплементира се от Customer класа
    public interface IOrderable
    {
        // Метод за създаване на нова поръчка от текущото съдържание на количката
        // Връща създадената Order обект
        Order PlaceOrder();

        // Метод за отказване на съществуваща поръчка
        // order — поръчката която се отказва
        void CancelOrder(Order order);
    }
}
