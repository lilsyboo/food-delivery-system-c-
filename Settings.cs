using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _11a_15__22
{// Форма за настройки на профила на потребителя
    public partial class Settings : Form
    { // Конструктор — инициализира компонентите на формата
        public Settings()
        {
            InitializeComponent();
        }
        // Бутон "Към Начало" — затваря настройките и отваря главния екран
        private void button3_Click(object sender, EventArgs e)
        {
            Home homeForm = new Home();
            // Показваме главния екран
            homeForm.Show();
            // Скриваме формата с настройки
            this.Hide();
        }
        // Бутон "Запази" — запазва промените в профила
        private void button1_Click(object sender, EventArgs e)
        {
            // Проверяваме дали двете пароли съвпадат
            if (textBox2.Text != textBox1.Text)
            {
                MessageBox.Show("Новата парола и потвърждението не съвпадат!");
                return;
            }

            // Вземаме потребителското име на текущия потребител
            string username = DataManager.CurrentUser.Username;

            // Ако профилът не съществува — създаваме нов
            if (!DataManager.UserProfiles.ContainsKey(username))
                DataManager.UserProfiles[username] = new UserData();

            // Обновяваме данните в профила
            var profile = DataManager.UserProfiles[username];
            profile.FirstName = textBox3.Text;  // Собствено име
            profile.LastName = textBox8.Text;   // Фамилия
            profile.Phone = textBox7.Text;      // Телефон
            profile.Username = textBox4.Text;   // Потребителско име
            profile.Address = textBox5.Text;    // Адрес
            profile.Email = textBox6.Text;      // Имейл

            // Ако е въведена нова парола — обновяваме я в базата
            if (!string.IsNullOrEmpty(textBox2.Text))
                Form4.UsersDatabase[username] = textBox2.Text;

            MessageBox.Show("Данните бяха запазени успешно!");
        }
        // Събитие при зареждане — попълва полетата с данните на потребителя
        private void Settings_Load(object sender, EventArgs e)
        {
            // Проверяваме дали има логнат потребител с профил
            if (DataManager.CurrentUser != null &&
                DataManager.UserProfiles.ContainsKey(DataManager.CurrentUser.Username))
            {
                // Вземаме профила на текущия потребител
                var profile = DataManager.UserProfiles[DataManager.CurrentUser.Username];

                // Попълваме полетата с данните от профила
                textBox3.Text = profile.FirstName;  // Собствено име
                textBox8.Text = profile.LastName;   // Фамилия
                textBox7.Text = profile.Phone;      // Телефон
                textBox4.Text = profile.Username;   // Потребителско име
                textBox5.Text = profile.Address;    // Адрес
                textBox6.Text = profile.Email;      // Имейл
            }
        }
        // Бутон "Откажи" — отхвърля промените и връща оригиналните данни
        private void button2_Click(object sender, EventArgs e)
        {
            // Изчистваме полетата за парола
            textBox2.Clear(); // Нова парола
            textBox1.Clear(); // Потвърди парола

            // Презареждаме оригиналните данни от профила
            Settings_Load(sender, e);
            MessageBox.Show("Промените в паролата бяха отхвърлени.");
        }
    }
}
