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
{// Форма за показване на всички ресторанти в системата
    public partial class Restaurants : Form
    {  // Конструктор — инициализира компонентите на формата
        public Restaurants()
        {
            InitializeComponent();
        }
        // Празни event handlers (не се използват)
        private void button52_Click(object sender, EventArgs e)
        {
           
          
        }

        private void button53_Click(object sender, EventArgs e)
        {
         
        }

        private void button54_Click(object sender, EventArgs e)
        {
           
        }

        // Бутон за отваряне на Pizza House (Form1)
        private void button52_Click_1(object sender, EventArgs e)
        {
            // Създаваме формата за пицарията
            Form1 pizzaForm = new Form1();
            pizzaForm.Show();
            // Скриваме формата с ресторантите
            this.Hide();

            // Задаваме активния панел за сортиране
            pizzaForm.currentPanel = pizzaForm.panelAll;

            // Показваме панела с всички продукти
            pizzaForm.panelAll.Visible = true;

            // Скриваме всички останали категорийни панели
            pizzaForm.panelPasta.Visible = false;
            pizzaForm.panelSalad.Visible = false;
            pizzaForm.panelDessert.Visible = false;
            pizzaForm.panelDrinks.Visible = false;
            pizzaForm.panelpizzas.Visible = false;
        }

        // Бутон за отваряне на Burger Place (Form2)
        private void button53_Click_1(object sender, EventArgs e)
        {
            // Създаваме формата за бургерите
            Form2 burgerForm = new Form2();
            // Показваме формата
            burgerForm.Show();
            // Скриваме формата с ресторантите
            this.Hide();

            // Показваме панела с всички продукти
            burgerForm.panelAll2.Visible = true;

            // Скриваме всички останали категорийни панели
            burgerForm.panelBurger.Visible = false;
            burgerForm.panelBBQ.Visible = false;
            burgerForm.panelSide.Visible = false;
            burgerForm.panelDrinks2.Visible = false;
            burgerForm.panelAmerican.Visible = false;
        }

        // Бутон за отваряне на Sushi Bar (Form3)
        private void button54_Click_1(object sender, EventArgs e)
        {
            // Създаваме формата за суши бара
            Form3 sushiForm = new Form3();
            // Показваме формата
            sushiForm.Show();
            // Скриваме формата с ресторантите
            this.Hide();

            // Показваме необходимите UI панели
            sushiForm.panel1.Visible = true;
            sushiForm.panel3.Visible = true;
            sushiForm.panel11.Visible = true;

            // Показваме панела с всички продукти
            sushiForm.panelAll3.Visible = true;

            // Скриваме всички останали категорийни панели
            sushiForm.panelSushi.Visible = false;
            sushiForm.panelPoke.Visible = false;
            sushiForm.panelDessert.Visible = false;
            sushiForm.panelDrinks3.Visible = false;
            sushiForm.panelNoodles.Visible = false;
        }
    }
}
