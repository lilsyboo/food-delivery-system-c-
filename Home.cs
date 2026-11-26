using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11a_15__22
{ // Главен екран на приложението — показва ресторантите и навигацията
    public partial class Home : Form
    {// Пази потребителското име на логнатия потребител
        public string LoggedInUser; // Тази променлива ще пази името

        // Конструктор — инициализира компонентите на формата
        public Home()
        {
            InitializeComponent();
        }
       
        // Бутон "Настройки" — отваря формата с настройки на профила
        private void button2_Click(object sender, EventArgs e)
        {
            Settings setForm = new Settings();
            setForm.Show();
        }

        // Бутон "Проследяване" — отваря формата за проследяване на поръчка
        private void button5_Click(object sender, EventArgs e)
        {
            new Tracking().Show();
        }

        // Бутон "Поръчки" — отваря формата с история на поръчките
        private void button3_Click(object sender, EventArgs e)
        {
            Orders orderForm = new Orders();
            orderForm.Show();
        }

        // Бутон "Изход" — затваря приложението
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Бутон "Админ" — отваря административния панел (само за администратори)
        private void button8_Click(object sender, EventArgs e)
        {
            if (LoggedInUser == "admin")
            {
                button8.Visible = true;
            }
            // Отваряме формата за Администраторски панел
            AdminPanel AdminForm = new AdminPanel();
            AdminForm.Show();
        }

        // Събитие при промяна на текста в търсачката (не се използва)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
        }

        // Бутон "Pizza House" — отваря формата за пицарията
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 pizzaForm = new Form1();
            // Казваме на формата че панелите са зададени отвън
            pizzaForm.PanelAlreadySet = true;
            // Показваме панела с всички продукти
            pizzaForm.panelAll.Visible = true;
            // Скриваме всички останали панели
            pizzaForm.panelPasta.Visible = false;
            pizzaForm.panelSalad.Visible = false;
            pizzaForm.panelDessert.Visible = false;
            pizzaForm.panelDrinks.Visible = false;
            pizzaForm.panelpizzas.Visible = false;
            // Задаваме активния панел за сортиране
            pizzaForm.currentPanel = pizzaForm.panelAll;
            pizzaForm.Show();
            this.Hide();
        }

        // Бутон "Burger Place" — отваря формата за бургерите
        private void button6_Click(object sender, EventArgs e)
        {
            // Създаваме инстанция на Form2
            Form2 burgerForm = new Form2();
            // Показваме формата
            burgerForm.Show();
            // Скриваме Home формата
            this.Hide();
            // Показваме панела с всички продукти
            burgerForm.panelAll2.Visible = true;
            // Скриваме всички останали панели
            burgerForm.panelBurger.Visible = false;
            burgerForm.panelBBQ.Visible = false;
            burgerForm.panelSide.Visible = false;
            burgerForm.panelDrinks2.Visible = false;
            burgerForm.panelAmerican.Visible = false;
        }

        // Бутон "Sushi Bar" — отваря формата за суши бара
        private void button7_Click(object sender, EventArgs e)
        {
            // Създаваме нова форма за суши
            Form3 sushiForm = new Form3();
            // Показваме формата
            sushiForm.Show();
            // Скриваме Home формата
            this.Hide();
            // Показваме необходимите панели
            sushiForm.panel3.Visible = true;
            sushiForm.panel11.Visible = true;
            sushiForm.panelAll3.Visible = true;
            // Скриваме всички категорийни панели
            sushiForm.panelSushi.Visible = false;
            sushiForm.panelPoke.Visible = false;
            sushiForm.panelDessert.Visible = false;
            sushiForm.panelDrinks3.Visible = false;
            sushiForm.panelNoodles.Visible = false;
        }

        // ComboBox за филтриране по категория — отваря правилната форма
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Вземаме избрания текст от падащото меню
            string selection = comboBox1.SelectedItem.ToString();

            switch (selection)
            {
                // Категории за Pizza House (Form1)
                case "Пица":
                case "Паста":
                case "Салата":
                    Form1 mainForm = new Form1();
                    // Скриваме всички панели
                    mainForm.panelpizzas.Visible = false;
                    mainForm.panelPasta.Visible = false;
                    mainForm.panelSalad.Visible = false;
                    mainForm.panelDrinks.Visible = false;
                    mainForm.panelDessert.Visible = false;
                    mainForm.panelAll.Visible = false;
                    mainForm.panel1.Visible = true;
                    mainForm.panel11.Visible = true;
                    // Показваме само избрания панел
                    if (selection == "Пица") mainForm.panelpizzas.Visible = true;
                    if (selection == "Паста") mainForm.panelPasta.Visible = true;
                    if (selection == "Салата") mainForm.panelSalad.Visible = true;
                    mainForm.PanelAlreadySet = true;
                    mainForm.Show();
                    this.Hide();
                    break;

                // Категории за Burger Place (Form2)
                case "Бургери":
                case "BBQ":
                case "Американско":
                    Form2 mainForm2 = new Form2();
                    // Скриваме всички панели
                    mainForm2.panelBurger.Visible = false;
                    mainForm2.panelBBQ.Visible = false;
                    mainForm2.panelAmerican.Visible = false;
                    mainForm2.panelDrinks2.Visible = false;
                    mainForm2.panelSide.Visible = false;
                    mainForm2.panelAll2.Visible = false;
                    mainForm2.panel1.Visible = true;
                    mainForm2.panel11.Visible = true;
                    // Показваме само избрания панел
                    if (selection == "Бургери") mainForm2.panelBurger.Visible = true;
                    if (selection == "BBQ") mainForm2.panelBBQ.Visible = true;
                    if (selection == "Американско") mainForm2.panelAmerican.Visible = true;
                    mainForm2.PanelAlreadySet = true;
                    mainForm2.Show();
                    this.Hide();
                    break;

                // Категории за Sushi Bar (Form3)
                case "Суши":
                case "Нудли":
                case "Покебол":
                    Form3 mainForm3 = new Form3();
                    // Скриваме всички панели
                    mainForm3.panelNoodles.Visible = false;
                    mainForm3.panelPoke.Visible = false;
                    mainForm3.panelSushi.Visible = false;
                    mainForm3.panelDrinks3.Visible = false;
                    mainForm3.panelDessert.Visible = false;
                    mainForm3.panelAll3.Visible = false;
                    mainForm3.panel1.Visible = true;
                    mainForm3.panel3.Visible = true;
                    mainForm3.panel11.Visible = true;
                    // Показваме само избрания панел
                    if (selection == "Суши") mainForm3.panelSushi.Visible = true;
                    if (selection == "Нудли") mainForm3.panelNoodles.Visible = true;
                    if (selection == "Покебол") mainForm3.panelPoke.Visible = true;
                    mainForm3.PanelAlreadySet = true;
                    mainForm3.Show();
                    this.Hide();
                    break;

                default:
                    // Ако категорията не е налична
                    MessageBox.Show("Избранaта храна все още не е налична.");
                    break;
            }
        }

        // Търсачка — при натискане на Enter търси по категория и отваря правилната форма
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Вземаме текста и го правим малки букви
                string q = txtSearch.Text.ToLower().Trim();
                string cat = "";

                // Определяме категорията по въведения текст
                if (q.Contains("pizza") || q.Contains("пица")) cat = "pizza";
                else if (q.Contains("pizzaria") || q.Contains("pizza house") || q.Contains("пица хаус") || q.Contains("пицария")) cat = "pizzaria";
                else if (q.Contains("burger place") || q.Contains("бъргър плейс")) cat = "burger place";
                else if (q.Contains("sushi bar") || q.Contains("суши бар")) cat = "sushi bar";
                else if (q.Contains("pasta") || q.Contains("паста")) cat = "pasta";
                else if (q.Contains("salad") || q.Contains("салата")) cat = "salad";
                else if (q.Contains("drinks") || q.Contains("напитки")) cat = "drinks";
                else if (q.Contains("burger") || q.Contains("бургер")) cat = "burger";
                else if (q.Contains("american") || q.Contains("американско")) cat = "american";
                else if (q.Contains("bbq") || q.Contains("барбекю")) cat = "bbq";
                else if (q.Contains("side") || q.Contains("гарнитури")) cat = "side";
                else if (q.Contains("dessert") || q.Contains("десерти")) cat = "dessert";
                else if (q.Contains("sushi") || q.Contains("суши")) cat = "sushi";
                else if (q.Contains("noodles") || q.Contains("нудли")) cat = "noodles";
                else if (q.Contains("poke") || q.Contains("поке")) cat = "poke";
                else { MessageBox.Show("Няма такава категория!"); return; }

                // Запазваме категорията в DataManager за да я прочете формата при зареждане
                DataManager.LastSearchCategory = cat;

                // Отваряме правилната форма според категорията
                if (cat == "pizza" || cat == "pasta" || cat == "salad" || cat == "drinks" || cat == "pizzaria")
                    new Form1().Show();       // Pizza House
                else if (cat == "burger" || cat == "american" || cat == "bbq" || cat == "side" || cat == "burger place")
                    new Form2().Show();       // Burger Place
                else
                    new Form3().Show();       // Sushi Bar

                // Скриваме Home формата и спираме звука от клавиша
                this.Hide();
                e.SuppressKeyPress = true;
            }
        }
    }
}
