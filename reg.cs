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
using System.Xml.Linq;

namespace _11a_15__22
{// Форма за регистрация на нов потребител
    public partial class reg : Form
    {  // Конструктор — инициализира компонентите на формата
        public reg()
        {
            InitializeComponent();
        }

        // Бутон "Регистрирай се" — валидира данните и създава нов потребител
        private void button2_Click(object sender, EventArgs e)
        {
            // Вземаме стойностите от TextBox-овете и премахваме празни символи
            string ime = textBox8.Text.Trim();           // Собствено име
            string фамилия = textBox7.Text.Trim();        // Фамилия
            string телефон = textBox6.Text.Trim();        // Телефон
            string адрес = textBox5.Text.Trim();          // Адрес за доставка
            string имейл = textBox2.Text.Trim();          // Имейл адрес
            string txtUser = textBox3.Text.Trim();        // Потребителско име
            string txtPass = textBox1.Text.Trim();        // Парола
            string txtConfirm = textBox4.Text.Trim();     // Потвърждение на паролата

            // Проверка за празни полета — всички полета са задължителни
            if (string.IsNullOrEmpty(ime) || string.IsNullOrEmpty(фамилия) ||
                string.IsNullOrEmpty(телефон) || string.IsNullOrEmpty(адрес) ||
                string.IsNullOrEmpty(имейл) || string.IsNullOrEmpty(txtUser) ||
                string.IsNullOrEmpty(txtPass))
            {
                MessageBox.Show("Моля, попълнете абсолютно всички полета във формата!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валидация за телефон — трябва да е точно 10 цифри
            if (телефон.Length != 10)
            {
                MessageBox.Show("Телефонният номер трябва да съдържа точно 10 цифри!", "Грешка");
                return;
            }
            // Проверяваме дали всеки символ е цифра
            foreach (char c in телефон)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Телефонът трябва да съдържа само цифри!", "Грешка");
                    return;
                }
            }

            // Валидация за имейл — трябва да съдържа "@" и "."
            if (!имейл.Contains("@") || !имейл.Contains("."))
            {
                MessageBox.Show("Моля, въведете валиден имейл адрес!", "Грешка");
                return;
            }

            // Валидация за парола — минимум 8 символа
            if (txtPass.Length < 8)
            {
                MessageBox.Show("Паролата трябва да е поне 8 символа!", "Сигурност");
                return;
            }

            // Проверка дали двете пароли съвпадат
            if (txtPass != txtConfirm)
            {
                MessageBox.Show("Паролите не съвпадат!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка дали потребителското име вече съществува в базата
            if (Form4.UsersDatabase.ContainsKey(txtUser))
            {
                MessageBox.Show("Това потребителско име вече е заето!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Записваме потребителя в речника с потребители
                Form4.UsersDatabase.Add(txtUser, txtPass);

                // Създаваме профил с личните данни на потребителя
                DataManager.UserProfiles[txtUser] = new UserData
                {
                    FirstName = ime,
                    LastName = фамилия,
                    Phone = телефон,
                    Address = адрес,
                    Email = имейл,
                    Username = txtUser
                };

                MessageBox.Show($"Регистрацията е успешна!\nДобре дошли, {ime} {фамилия}!", "Успех!");

                // Създаваме Customer обект и го задаваме като текущ потребител
                Customer customer = new Customer();
                customer.Username = txtUser;
                customer.Email = имейл;
                DataManager.CurrentUser = customer;

                // Прехвърляме към главния екран
                Home homeForm = new Home();
                homeForm.Show();
                this.Close();
            }
        }
    }
}
