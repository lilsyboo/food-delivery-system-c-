using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22
{
    // Клас за съхранение на профилните данни на потребителя
    // Използва се за запазване и зареждане на лична информация
    public class UserData
    {
        // Собствено име на потребителя
        public string FirstName { get; set; }

        // Фамилно име на потребителя
        public string LastName { get; set; }

        // Телефонен номер за доставка
        public string Phone { get; set; }

        // Потребителско име за вход в системата
        public string Username { get; set; }

        // Адрес за доставка
        public string Address { get; set; }

        // Имейл адрес на потребителя
        public string Email { get; set; }
    }

}
