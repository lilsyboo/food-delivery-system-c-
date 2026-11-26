using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11a_15__22.Models
{
    // Абстрактен базов клас за всички потребители в системата
    // Не може да се инстанцира директно — служи като шаблон за Customer и Admin
    public abstract class User
    {
        // Уникален идентификатор на потребителя
        public int ID { get; set; }

        // Потребителско име за вход в системата
        public string Username { get; set; }

        // Парола за вход в системата
        public string Password { get; set; }

        // Имейл адрес на потребителя
        public string Email { get; set; }

        // Абстрактен метод за вход — всеки наследник трябва да го имплементира
        // username — въведеното потребителско име
        // password — въведената парола
        // Връща true ако входът е успешен, false ако не е
        public abstract bool Login(string username, string password);

        // Виртуален метод за изход — може да се презапише от наследниците
        // По подразбиране нулира текущия потребител в DataManager
        public virtual void Logout()
        {
            DataManager.CurrentUser = null;
        }
    }

}
