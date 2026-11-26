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
{ // Форма за любими продукти на клиента
    public partial class Fav : Form
    {// Конструктор — инициализира компонентите на формата
        public Fav()
        {
            InitializeComponent();
        }
        // Събитие при рисуване на панела (не се използва)
        private void pnlfav_Paint(object sender, PaintEventArgs e)
        {

        }
        // Събитие при зареждане на формата — зарежда любимите продукти
        private void Fav_Load(object sender, EventArgs e)
        {
            LoadFavorites();
        }
        // Метод за зареждане на любимите продукти в ListBox
        private void LoadFavorites()
        {
            // Изчистваме старите данни от листата
            listBox2.Items.Clear();

            // Проверяваме дали има логнат клиент
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            // Добавяме всеки любим продукт в листата с неговата цена
            foreach (var product in customer.Favorites)
            {
                listBox2.Items.Add(product.Name + " - " + product.Price.ToString("F2") + " EUR");
            }

            // Показваме надписа "Все още няма нищо тук!" ако листата е празна
            label348.Visible = listBox2.Items.Count == 0;
        }

        // Бутон "Добави в Количка" — добавя избрания любим продукт в количката
        private void button66_Click(object sender, EventArgs e)
        {
            // Проверяваме дали има логнат клиент
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            // Проверяваме дали е избран продукт от листата
            if (listBox2.SelectedItem == null)
            {
                MessageBox.Show("Моля, изберете продукт!");
                return;
            }

            // Вземаме името на избрания продукт (преди тирето)
            string name = listBox2.SelectedItem.ToString().Split('-')[0].Trim();

            // Намираме продукта в списъка с любими
            Product product = customer.Favorites.FirstOrDefault(f => f.Name == name);
            if (product != null)
            {
                // Добавяме продукта в количката с количество 1
                customer.AddToCart(product, 1);
                MessageBox.Show(name + " е добавен в количката!");
            }
        }

        // Бутон "Изпразни" — изчиства всички любими продукти
        private void button67_Click(object sender, EventArgs e)
        {
            // Проверяваме дали има логнат клиент
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            // Изчистваме списъка с любими и листата
            customer.Favorites.Clear();
            listBox2.Items.Clear();
        }

        // Бутон "Към Начало" — затваря формата с любими
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
