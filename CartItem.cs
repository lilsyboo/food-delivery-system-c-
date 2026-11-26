using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22.Models
{
    // Клас за елемент от количката — представя един продукт с неговото количество
    // Използва се вместо директно Product за да пази и количеството
    public class CartItem
    {
        // Продуктът който е добавен в количката
        public Product Product { get; set; }

        // Количество от този продукт в количката
        public int Quantity { get; set; }
    }
}
