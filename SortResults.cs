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

namespace _11a_15__22
{  // Форма за показване на сортирани резултати от филтрирането
    // Показва продуктите сортирани по азбучен ред или цена
    public partial class SortResults : Form
    { // Конструктор — инициализира компонентите на формата
        public SortResults()
        {
            InitializeComponent();
        }
        // Бутон "Затвори" — затваря формата със сортираните резултати
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Бутон "Добави в Количка" — добавя избрания продукт от сортираната листа в количката
        private void button2_Click(object sender, EventArgs e)
        {
            // Проверяваме дали е избран продукт от листата
            if (lstResults.SelectedItem == null)
            {
                MessageBox.Show("Изберете продукт!");
                return;
            }

            // Вземаме текста на избрания продукт (формат: "Име - Цена EUR")
            string selected = lstResults.SelectedItem.ToString();
            string[] parts = selected.Split('-');

            // Извличаме името и цената от текста
            string name = parts[0].Trim();
            string priceStr = parts[1].Replace("EUR", "").Trim();

            // Конвертираме цената — заменяме запетая с точка за правилно parse-ване
            decimal price = decimal.Parse(priceStr.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);

            // Проверяваме дали има логнат клиент
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            // Създаваме нов Product обект и го добавяме в количката
            Product product = new Product { Name = name, Price = price };
            customer.AddToCart(product, 1);

            // Обновяваме визуално количката във всички отворени форми
            foreach (Form f in Application.OpenForms)
            {
                // Обновяваме количката във Form1 (Pizza House)
                if (f is Form1 form1)
                {
                    form1.lstCart.Items.Clear();
                    foreach (var item in customer.Cart)
                        form1.lstCart.Items.Add($"{item.Product.Name} x{item.Quantity} - {item.Product.Price:F2} EUR");
                    decimal total = customer.Cart.Sum(c => c.Product.Price * c.Quantity);
                    form1.label346.Text = total.ToString("F2") + " EUR";
                }

                // Обновяваме количката във Form2 (Burger Place)
                if (f is Form2 form2)
                {
                    form2.lstCart.Items.Clear();
                    foreach (var item in customer.Cart)
                        form2.lstCart.Items.Add($"{item.Product.Name} x{item.Quantity} - {item.Product.Price:F2} EUR");
                    decimal total = customer.Cart.Sum(c => c.Product.Price * c.Quantity);
                    form2.label267.Text = total.ToString("F2") + " EUR";
                }

                // Обновяваме количката във Form3 (Sushi Bar)
                if (f is Form3 form3)
                {
                    form3.lstCart.Items.Clear();
                    foreach (var item in customer.Cart)
                        form3.lstCart.Items.Add($"{item.Product.Name} x{item.Quantity} - {item.Product.Price:F2} EUR");
                    decimal total = customer.Cart.Sum(c => c.Product.Price * c.Quantity);
                    form3.label346.Text = total.ToString("F2") + " EUR";
                }
            }

            MessageBox.Show(name + " е добавен в количката!");
        }
    }
}
