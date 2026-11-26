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
{  // Форма за преглед на поръчките на текущия потребител
    public partial class Orders : Form
    {// Конструктор — инициализира компонентите на формата
        public Orders()
        {
            InitializeComponent();
        }
        // Събитие при зареждане на формата — зарежда поръчките
        private void Orders_Load(object sender, EventArgs e)
        {
            LoadOrderData();
        }
        // Метод за зареждане на поръчките в DataGridView
        private void LoadOrderData()
        {
            // Изчистваме старите данни от грида
            dgvOrders.Rows.Clear();

            // Проверяваме дали текущият потребител е клиент
            if (DataManager.CurrentUser is Customer customer)
            {
                // Обхождаме историята на поръчките и добавяме всяка в грида
                foreach (var order in customer.OrderHistory)
                {
                    dgvOrders.Rows.Add(
                        order.OrderID.ToString(),                    // Номер на поръчката
                        order.Date.ToString("dd.MM.yyyy HH:mm"),     // Дата и час
                        order.Status.ToString(),                      // Текущ статус
                        order.TotalPrice.ToString("F2") + " EUR"     // Обща цена
                    );
                }
            }
        }

        // Бутон "Към Начало" — връща към главния екран
        private void button2_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        // Бутон "Преглед на Поръчката" — отваря Tracking формата за избраната поръчка
        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                // Вземаме ID-то на избраната поръчка от грида
                string idStr = dgvOrders.SelectedRows[0].Cells[0].Value.ToString();
                int id = int.Parse(idStr);

                // Намираме поръчката в историята на клиента по ID
                Customer customer = DataManager.CurrentUser as Customer;
                Order order = customer?.OrderHistory.FirstOrDefault(o => o.OrderID == id);

                if (order != null)
                {
                    // Отваряме Tracking формата и подаваме избраната поръчка
                    Tracking tracking = new Tracking();
                    tracking.CurrentOrder = order;
                    tracking.Show();
                }
            }
            else
            {
                // Ако не е избран ред — показваме съобщение
                MessageBox.Show("Моля, изберете поръчка!");
            }
        }
    }
}
