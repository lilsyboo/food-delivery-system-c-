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
{  // Форма за проследяване на поръчка — показва статуса, куриера и детайлите на доставката
    public partial class Tracking : Form
    {// Текущата поръчка която се проследява — задава се отвън преди Show()
        public Order CurrentOrder { get; set; }
        // Конструктор — инициализира компонентите на формата
        public Tracking()
        {
            InitializeComponent();
        }
        // Събитие при рисуване на панела (не се използва)
        private void prosledqvane_Paint(object sender, PaintEventArgs e)
        {

        }
        // Събитие при зареждане на формата — попълва всички данни
        private void Tracking_Load(object sender, EventArgs e)
        {
            // Ако няма подадена поръчка — вземаме последната от историята на клиента
            if (CurrentOrder == null)
            {
                Customer customer = DataManager.CurrentUser as Customer;
                if (customer != null && customer.OrderHistory.Count > 0)
                    CurrentOrder = customer.OrderHistory[customer.OrderHistory.Count - 1];
            }

            // Ако няма поръчка — спираме изпълнението
            if (CurrentOrder == null) return;

            // Попълваме детайлите за доставката от профила на потребителя
            if (DataManager.UserProfiles.ContainsKey(DataManager.CurrentUser.Username))
            {
                var profile = DataManager.UserProfiles[DataManager.CurrentUser.Username];
                label334.Text = profile.FirstName + " " + profile.LastName; // Име на клиента
                label330.Text = profile.Address;                              // Адрес за доставка
                label336.Text = profile.Phone;                                // Телефон
            }

            // Попълваме заглавието с номера на поръчката
            label291.Text = $"Поръчка #{CurrentOrder.OrderID} - Проследяване";

            // Показваме общата цена на поръчката
            label328.Text = CurrentOrder.TotalPrice.ToString("F2") + " EUR";

            // Добавяме продуктите от поръчката в листата
            listBox1.Items.Clear();
            foreach (var product in CurrentOrder.Products)
                listBox1.Items.Add(product.Name + " - " + product.Price.ToString("F2") + " EUR");

            // Обновяваме визуалния статус на поръчката
            UpdateStatusLabels();

            // Генерираме случайна дата за лоялност на клиента
            Random rnd = new Random();
            int year = rnd.Next(2022, 2025);
            int month = rnd.Next(1, 13);
            int day = rnd.Next(1, 28);
            label345.Text = $"Клиент от {day:D2}.{month:D2}.{year}";

            // Масиви с имена и телефони на куриерите
            string[] courierNames = { "Захари Ненов", "Петър Димитров", "Иван Стоянов", "Мартин Георгиев", "Александър Попов" };
            string[] courierPhones = { "+359 88 888 88 09", "+359 87 777 77 08", "+359 89 999 99 07", "+359 88 123 45 67", "+359 87 234 56 78" };

            // Избираме случаен куриер
            Random rnd2 = new Random();
            int courierIndex = rnd2.Next(0, courierNames.Length);
            label293.Text = courierNames[courierIndex];  // Показваме името на куриера
            label294.Text = courierPhones[courierIndex]; // Показваме телефона на куриера

            // Създаваме Delivery обект и му присвояваме поръчката
            var delivery = new _11a_15__22.Models.Delivery
            {
                CourierName = label293.Text,
                EstimatedTime = "35 минути",
                Order = CurrentOrder
            };
            delivery.AssignOrder(CurrentOrder); // Присвояваме поръчката към доставката

            // Стартираме таймера за автоматична смяна на статуса
            timer1.Start();

            // Обновяваме историята на поръчките
            UpdateOrderHistory();
        }
        // Метод за обновяване на визуалния статус на поръчката
        // Оцветява labels-ите в зелено според текущия статус
        private void UpdateStatusLabels()
        {
            // Нулираме всички labels на сив цвят
            label307.ForeColor = System.Drawing.Color.Gray; // Поръчката е приета
            label309.ForeColor = System.Drawing.Color.Gray; // Подготовка
            label311.ForeColor = System.Drawing.Color.Gray; // На път
            label313.ForeColor = System.Drawing.Color.Gray; // Доставено

            // Оцветяваме в зелено labels-ите до текущия статус
            switch (CurrentOrder.Status)
            {
                case OrderStatus.Pending:
                    // Само "Поръчката е приета" е зелено
                    label307.ForeColor = System.Drawing.Color.Green;
                    break;
                case OrderStatus.Preparing:
                    // "Поръчката е приета" и "Подготовка" са зелени
                    label307.ForeColor = System.Drawing.Color.Green;
                    label309.ForeColor = System.Drawing.Color.Green;
                    break;
                case OrderStatus.OnTheWay:
                    // "Поръчката е приета", "Подготовка" и "На път" са зелени
                    label307.ForeColor = System.Drawing.Color.Green;
                    label309.ForeColor = System.Drawing.Color.Green;
                    label311.ForeColor = System.Drawing.Color.Green;
                    break;
                case OrderStatus.Delivered:
                    // Всички статуси са зелени — поръчката е доставена
                    label307.ForeColor = System.Drawing.Color.Green;
                    label309.ForeColor = System.Drawing.Color.Green;
                    label311.ForeColor = System.Drawing.Color.Green;
                    label313.ForeColor = System.Drawing.Color.Green;
                    break;
            }
        }

        // Метод за обновяване на историята на поръчките в дясната страна
        // Показва последните 4 поръчки на клиента
        private void UpdateOrderHistory()
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            var orders = customer.OrderHistory;

            // Изчистваме всички labels за история
            label302.Text = ""; label304.Text = "";
            label300.Text = ""; label303.Text = "";
            label299.Text = ""; label301.Text = "";
            label297.Text = ""; label298.Text = "";

            // Показваме последната поръчка
            if (orders.Count >= 1)
            {
                label302.Text = $"#{orders[orders.Count - 1].OrderID} - {orders[orders.Count - 1].Status}";
                label304.Text = orders[orders.Count - 1].Date.ToString("dd.MM; HH:mm");
            }
            // Показваме предпоследната поръчка
            if (orders.Count >= 2)
            {
                label300.Text = $"#{orders[orders.Count - 2].OrderID} - {orders[orders.Count - 2].Status}";
                label303.Text = orders[orders.Count - 2].Date.ToString("dd.MM; HH:mm");
            }
            // Показваме третата от края поръчка
            if (orders.Count >= 3)
            {
                label299.Text = $"#{orders[orders.Count - 3].OrderID} - {orders[orders.Count - 3].Status}";
                label301.Text = orders[orders.Count - 3].Date.ToString("dd.MM; HH:mm");
            }
            // Показваме четвъртата от края поръчка
            if (orders.Count >= 4)
            {
                label297.Text = $"#{orders[orders.Count - 4].OrderID} - {orders[orders.Count - 4].Status}";
                label298.Text = orders[orders.Count - 4].Date.ToString("dd.MM; HH:mm");
            }
        }

        // Бутон "Назад" — затваря формата за проследяване
        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Бутон "Откажи поръчката" — отказва текущата поръчка
        private void button63_Click(object sender, EventArgs e)
        {
            if (CurrentOrder == null) return;

            // Не позволяваме отказване на вече доставена поръчка
            if (CurrentOrder.Status == OrderStatus.Delivered)
            {
                MessageBox.Show("Не може да откажете доставена поръчка!");
                return;
            }

            // Сменяме статуса на Cancelled и я премахваме от опашката
            CurrentOrder.UpdateStatus(OrderStatus.Cancelled);
            DataManager.OrdersToProcess.Dequeue();
            MessageBox.Show($"Поръчка №{CurrentOrder.OrderID} е отказана!");

            // Обновяваме статус labels-ите и затваряме формата
            UpdateStatusLabels();
            this.Close();
        }

        // Бутон "Виж всички" — отваря формата с всички поръчки
        private void button62_Click(object sender, EventArgs e)
        {
            new Orders().Show();
        }

        // Бутон "Изпрати" — изпраща съобщение до ресторанта
        private void button61_Click(object sender, EventArgs e)
        {
            // Проверяваме дали е въведено съобщение
            if (string.IsNullOrEmpty(textBox1.Text.Trim()))
            {
                MessageBox.Show("Моля, напишете съобщение!");
                return;
            }

            // Симулираме изпращане на съобщението
            MessageBox.Show("Съобщението е изпратено до ресторанта!");
            textBox1.Clear();
        }

        // Таймер — автоматично сменя статуса на поръчката на всеки 30 секунди
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (CurrentOrder == null) return;

            // Сменяме статуса на следващия логичен статус
            switch (CurrentOrder.Status)
            {
                case OrderStatus.Pending:
                    CurrentOrder.UpdateStatus(OrderStatus.Preparing);   // Очаква → Приготвя се
                    break;
                case OrderStatus.Preparing:
                    CurrentOrder.UpdateStatus(OrderStatus.OnTheWay);    // Приготвя се → На път
                    break;
                case OrderStatus.OnTheWay:
                    CurrentOrder.UpdateStatus(OrderStatus.Delivered);   // На път → Доставена
                    timer1.Stop(); // Спираме таймера след доставката
                    break;
            }

            // Обновяваме визуалния статус
            UpdateStatusLabels();
        }

        private void panel25_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
