using _11a_15__22.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace _11a_15__22
{// Форма за вход в системата (Login форма)
    public partial class Form4 : Form
    {// Речник с потребители и пароли — симулира база данни
     // Ключ: потребителско име, Стойност: парола

        public static Dictionary<string, string> UsersDatabase = new Dictionary<string, string>()
{
    { "admin", "admin123" }, // Администраторски акаунт
    { "ivan", "1234" }       // Един примерен клиент за тест
};
        // Конструктор — инициализира компонентите на формата
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // Формата се зарежда без допълнителна логика
        }
        // Бутон "Вход" — проверява потребителското име и паролата
        private void button2_Click(object sender, EventArgs e)
        {
            // Вземаме въведените данни и премахваме празни символи
            string username = textBox3.Text.Trim();
            string password = textBox2.Text.Trim();

            // Проверка за празни полета
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Моля, попълнете всички полета!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка дали потребителят съществува и паролата е вярна
            if (UsersDatabase.ContainsKey(username) && UsersDatabase[username] == password)
            {
                if (username == "admin")
                {
                    // Създаваме Admin обект и го задаваме като текущ потребител
                    Admin admin = new Admin();
                    admin.Username = username;
                    DataManager.CurrentUser = admin;
                }
                else
                {
                    // Създаваме Customer обект и го задаваме като текущ потребител
                    Customer customer = new Customer();
                    customer.Username = username;
                    DataManager.CurrentUser = customer;

                    // Зареждаме запазените поръчки от JSON файл
                    string ordersFile = $"orders_{username}.json";
                    if (File.Exists(ordersFile))
                    {
                        string json = File.ReadAllText(ordersFile);
                        customer.OrderHistory = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Order>>(json);
                    }

                    // Зареждаме профилните данни за тестовия потребител "ivan"
                    if (username == "ivan")
                    {
                        DataManager.UserProfiles["ivan"] = new UserData
                        {
                            FirstName = "Иван",
                            LastName = "Иванов",
                            Phone = "+359 87 7777 709",
                            Address = "София, ул. Климент Охридски 21",
                            Username = "ivan",
                            Email = "ivan@gmail.com"
                        };
                    }
                }

                // Създаваме главния прозорец (Home)
                Home homeForm = new Home();

                // Ако е администратор — показваме Admin бутона и съобщение
                if (username == "admin")
                {
                    homeForm.button8.Visible = true;
                    MessageBox.Show("Успешен вход като Администратор!", "Добре дошли");
                }
                else
                {
                    // За клиент — показваме поздравително съобщение
                    MessageBox.Show($"Успешен вход! Добре дошли, {username}!", "Успех");
                }

                // Показваме Home формата и скриваме Login формата
                homeForm.Show();
                this.Hide();
            }
            else
            {
                // Грешно потребителско име или парола
                MessageBox.Show("Грешно потребителско име или парола!", "Грешка");
            }
        }

        // Бутон "Регистрация" — отваря формата за регистрация
        private void button1_Click(object sender, EventArgs e)
        {
            reg registerForm = new reg();
            registerForm.Show();
            this.Hide();
        }
    }
}
