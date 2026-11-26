using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _11a_15__22.Models;
using Newtonsoft.Json;
using System.IO;

namespace _11a_15__22
{
    // Статичен клас за управление на глобалните данни в приложението
    // Служи като централно хранилище (Data Manager) за всички обекти
    public static class DataManager
    {
        // Последно търсена категория — използва се за навигация между формите
        public static string LastSearchCategory = "";

        // Списък с всички ресторанти в системата (List<T> структура от данни)
        public static List<Restaurant> Restaurants = new List<Restaurant>();

        // Речник с потребители по ID (Dictionary структура от данни)
        public static Dictionary<int, User> Users = new Dictionary<int, User>();

        // Опашка с поръчки за обработка (Queue — FIFO структура от данни)
        // Администраторът приема поръчките в реда на постъпване
        public static Queue<Order> OrdersToProcess = new Queue<Order>();

        // Стек с история на поръчките (Stack — LIFO структура от данни)
        // Използва се за Undo/Cancel функционалност
        public static Stack<Order> OrderHistoryStack = new Stack<Order>();

        // Текущо логнат потребител — може да е Customer или Admin
        public static User CurrentUser = null;

        // Речник с профилни данни на потребителите (потребителско име → UserData)
        public static Dictionary<string, UserData> UserProfiles = new Dictionary<string, UserData>();

        // Метод за запазване на данните в JSON файлове
        public static void SaveData()
        {
            // Запазваме профилните данни на всички потребители
            string profilesJson = JsonConvert.SerializeObject(UserProfiles);
            File.WriteAllText("profiles.json", profilesJson);

            // Запазваме речника с потребителски имена и пароли
            string usersJson = JsonConvert.SerializeObject(Form4.UsersDatabase);
            File.WriteAllText("users.json", usersJson);

            // Ако текущият потребител е клиент — запазваме историята му с поръчки
            if (CurrentUser is Customer customer)
            {
                string ordersJson = JsonConvert.SerializeObject(customer.OrderHistory);
                File.WriteAllText($"orders_{CurrentUser.Username}.json", ordersJson);
            }
        }

        // Метод за зареждане на данните от JSON файлове при стартиране
        public static void LoadData()
        {
            // Зареждаме профилните данни ако файлът съществува
            if (File.Exists("profiles.json"))
            {
                string json = File.ReadAllText("profiles.json");
                UserProfiles = JsonConvert.DeserializeObject<Dictionary<string, UserData>>(json);
            }

            // Зареждаме потребителските имена и пароли ако файлът съществува
            if (File.Exists("users.json"))
            {
                string json = File.ReadAllText("users.json");
                Form4.UsersDatabase = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
            }
        }
    }
}

