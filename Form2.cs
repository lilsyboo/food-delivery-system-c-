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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;
namespace _11a_15__22
{// Форма за Burger Place — показва менюто на бургерарията с всички категории
    public partial class Form2 : Form
    {// Текущо активният панел — използва се за сортиране
        private Panel currentPanel = null;
        // Флаг — показва дали панелите са зададени отвън (от Home или ComboBox)
        public bool PanelAlreadySet = false;
        // Конструктор — инициализира компонентите на формата
        public Form2()
        {
            InitializeComponent();
        }
        // Събитие при зареждане на формата — инициализира панелите и зарежда данните
        private void Form2_Load(object sender, EventArgs e)
        {
            if (!PanelAlreadySet)
            {
                // Вземаме категорията от търсачката
                string cat = DataManager.LastSearchCategory;

                // Скриваме всички категорийни панели
                panelBurger.Visible = false;
                panelAmerican.Visible = false;
                panelBBQ.Visible = false;
                panelSide.Visible = false;
                panelAll2.Visible = false;
                panelDrinks2.Visible = false;

                // Показваме панела според търсената категория
                if (cat == "burger") { panelBurger.Visible = true; currentPanel = panelBurger; }
                else if (cat == "burger place") { panelAll2.Visible = true; currentPanel = panelAll2; }
                else if (cat == "american") { panelAmerican.Visible = true; currentPanel = panelAmerican; }
                else if (cat == "bbq") { panelBBQ.Visible = true; currentPanel = panelBBQ; }
                else if (cat == "side") { panelSide.Visible = true; currentPanel = panelSide; }
                else { panelAll2.Visible = true; currentPanel = panelAll2; } // По подразбиране

                // Нулираме категорията след употреба
                DataManager.LastSearchCategory = "";
            }

            if (PanelAlreadySet)
            {
                // Намираме видимия панел и го задаваме като активен
                foreach (Control c in this.Controls)
                {
                    if (c is Panel p && p.Visible && p.Name.StartsWith("panel"))
                    {
                        currentPanel = p;
                        break;
                    }
                }
            }

            // Обновяваме последните поръчки и хедъра с потребителя
            UpdateRecentOrders();
            UpdateUserHeader();

            // Зареждаме количката ако има продукти
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer != null && customer.Cart.Count > 0)
            {
                lstCart.Items.Clear();
                foreach (var item in customer.Cart)
                    lstCart.Items.Add($"{item.Product.Name} x{item.Quantity} - {item.Product.Price:F2} EUR");

                decimal total = customer.Cart.Sum(c => c.Product.Price * c.Quantity);
                label267.Text = total.ToString("F2") + " EUR";
            }

            // Закачаме всички "+" бутони към общия handler
            AttachPlusButtons(this);
            UpdateTrackingPanel();
            // Отваряме формата на цял екран
            this.WindowState = FormWindowState.Maximized;
        }


        // Общ handler за всички "+" бутони — добавя продукта в количката
        private void PlusButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Panel panel = btn.Parent as Panel;

            // Намираме label-а с името и цената от същия панел
            Label nameLabel = null;
            Label priceLabel = null;

            foreach (Control c in panel.Controls)
            {
                if (c is Label lbl)
                {
                    if (lbl.Text.Contains("EUR")) priceLabel = lbl;       // Label с цената
                    else if (!string.IsNullOrEmpty(lbl.Text)) nameLabel = lbl; // Label с името
                }
            }

            // Добавяме продукта в количката
            if (nameLabel != null && priceLabel != null)
                AddToCart(nameLabel.Text, priceLabel.Text);
        }

        // Метод за обновяване на хедъра с потребителското име и роля
        public void UpdateUserHeader()
        {
            if (DataManager.CurrentUser != null)
            {
                // Показваме потребителското име
                lblUser.Text = DataManager.CurrentUser.Username;

                // Задаваме ролята на потребителя
                if (DataManager.CurrentUser is Admin)
                    label789.Text = "Администратор";
                else if (DataManager.CurrentUser is Customer)
                    label789.Text = "Клиент";
                else
                    label789.Text = "Потребител";
            }
        }

        // Метод за обновяване на последните две поръчки в долния панел
        private void UpdateRecentOrders()
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            var orders = customer.OrderHistory;

            // Изчистваме labels-ите
            label58.Text = "";
            label59.Text = "";
            label60.Text = "";
            label61.Text = "";

            // Показваме последната поръчка
            if (orders.Count >= 1)
            {
                label58.Text = $"#{orders[orders.Count - 1].OrderID} - {orders[orders.Count - 1].Status}";
                label60.Text = orders[orders.Count - 1].Date.ToString("dd.MM.yyyy");
            }
            // Показваме предпоследната поръчка
            if (orders.Count >= 2)
            {
                label59.Text = $"#{orders[orders.Count - 2].OrderID} - {orders[orders.Count - 2].Status}";
                label61.Text = orders[orders.Count - 2].Date.ToString("dd.MM.yyyy");
            }
        }

        // Рекурсивно закача всички "+" бутони към PlusButton_Click handler
        private void AttachPlusButtons(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn && btn.Text == "+")
                    btn.Click += PlusButton_Click;

                // Търсим рекурсивно в дъщерните контроли
                if (c.Controls.Count > 0)
                    AttachPlusButtons(c);
            }
        }

        // Метод за добавяне на продукт в количката и обновяване на UI
        private void AddToCart(string productName, string productPrice)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) { MessageBox.Show("Моля влезте в акаунт!"); return; }

            // Конвертираме цената от текст в decimal
            decimal price = decimal.Parse(productPrice.Replace(" EUR", "").Trim(),
                            System.Globalization.CultureInfo.InvariantCulture);

            // Създаваме нов Product обект и го добавяме в количката
            Product product = new Product { Name = productName, Price = price };
            customer.AddToCart(product, 1);

            // Обновяваме визуално listBox-а с количката
            lstCart.Items.Clear();
            foreach (var item in customer.Cart)
                lstCart.Items.Add($"{item.Product.Name} x{item.Quantity} - {item.Product.Price:F2} EUR");

            // Обновяваме общата цена
            decimal total = customer.Cart.Sum(c => c.Product.Price * c.Quantity);
            label267.Text = total.ToString("F2") + " EUR";
        }

        // Бутон "Плащане" — създава нова поръчка и я добавя в системата
        private void button7_Click(object sender, EventArgs e)
        {
            Customer customer = (Customer)DataManager.CurrentUser;

            // Създаваме поръчката чрез PlaceOrder метода на Customer
            Order newOrder = customer.PlaceOrder();

            // Добавяме поръчката в опашката за обработка (Queue)
            DataManager.OrdersToProcess.Enqueue(newOrder);

            // Добавяме поръчката в стека за история (Stack)
            DataManager.OrderHistoryStack.Push(newOrder);

            // Обновяваме последните поръчки в UI
            UpdateRecentOrders();
            UpdateTrackingPanel();
            timer1.Start();
            MessageBox.Show($"Поръчка №{newOrder.OrderID} е приета! Статус: {newOrder.Status}");
        }

        // Бутон "Добави в Любими" — добавя избрания продукт от количката в любими
        private void button55_Click(object sender, EventArgs e)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            if (lstCart.SelectedItem == null)
            {
                MessageBox.Show("Моля, изберете продукт от количката!");
                return;
            }

            // Вземаме името на избрания продукт
            string selectedText = lstCart.SelectedItem.ToString();
            string productName = selectedText.Split('x')[0].Trim();

            // Намираме продукта в количката
            CartItem item = customer.Cart.FirstOrDefault(c => c.Product.Name == productName);
            if (item != null)
            {
                // Проверяваме дали продуктът вече е в любими
                if (customer.Favorites.Any(f => f.Name == productName))
                {
                    MessageBox.Show("Продуктът вече е в любими!");
                    return;
                }

                // Добавяме продукта в любими
                customer.Favorites.Add(item.Product);
                MessageBox.Show($"{productName} е добавен в любими!");
            }
        }

        // Бутон за директно добавяне на конкретен продукт в количката
        private void button56_Click(object sender, EventArgs e)
        {
            AddToCart(label271.Text, label269.Text);
        }

        // Бутон "Любими" — отваря формата с любими продукти
        private void Favourites_Click(object sender, EventArgs e)
        {
            Fav favsForm = new Fav();
            favsForm.Show();
        }

        // Бутон "Sushi Bar" в долното меню — отваря формата за суши бара
        private void button18_Click(object sender, EventArgs e)
        {
            Form3 sushiForm = new Form3();
            sushiForm.Show();
            this.Hide();
            // Показваме необходимите панели
            sushiForm.panel1.Visible = true;
            sushiForm.panel3.Visible = true;
            sushiForm.panel11.Visible = true;
            sushiForm.panelAll3.Visible = true;
            // Скриваме категорийните панели
            sushiForm.panelSushi.Visible = false;
            sushiForm.panelPoke.Visible = false;
            sushiForm.panelDessert.Visible = false;
            sushiForm.panelDrinks3.Visible = false;
            sushiForm.panelNoodles.Visible = false;
        }

        // Бутон "Burger Place" в долното меню — отваря нова Form2
        private void button17_Click(object sender, EventArgs e)
        {
            Form2 burgerForm = new Form2();
            burgerForm.Show();
            this.Hide();
            // Показваме панела с всички продукти
            burgerForm.panelAll2.Visible = true;
            burgerForm.panelBurger.Visible = false;
            burgerForm.panelBBQ.Visible = false;
            burgerForm.panelSide.Visible = false;
            burgerForm.panelDrinks2.Visible = false;
            burgerForm.panelAmerican.Visible = false;
        }

        // Бутон "Pizza House" в долното меню — отваря формата за пицарията
        private void button16_Click(object sender, EventArgs e)
        {
            Form1 pizzaForm = new Form1();
            pizzaForm.Show();
            this.Hide();
            // Показваме панела с всички продукти
            pizzaForm.panelAll.Visible = true;
            pizzaForm.panelPasta.Visible = false;
            pizzaForm.panelSalad.Visible = false;
            pizzaForm.panelDessert.Visible = false;
            pizzaForm.panelDrinks.Visible = false;
            pizzaForm.panelpizzas.Visible = false;
        }

        // Търсачка — при натискане на Enter търси по категория
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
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

                // Запазваме категорията в DataManager
                DataManager.LastSearchCategory = cat;

                // Отваряме правилната форма
                if (cat == "pizza" || cat == "pasta" || cat == "salad" || cat == "drinks" || cat == "pizzaria")
                    new Form1().Show();       // Pizza House
                else if (cat == "burger" || cat == "american" || cat == "bbq" || cat == "side" || cat == "burger place")
                    new Form2().Show();       // Burger Place
                else
                    new Form3().Show();       // Sushi Bar

                this.Hide();
                e.SuppressKeyPress = true;
            }
        }

        // Събитие при промяна на текста в търсачката (не се използва)
        private void txtSearch_TextChanged(object sender, EventArgs e) { }

        // Бутон "Изпразни" — изчиства цялата количка
        private void button13_Click(object sender, EventArgs e)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            customer.Cart.Clear();
            lstCart.Items.Clear();
            label346.Text = "0.00 EUR";
        }

        // Навигационни бутони
        private void Home_Click(object sender, EventArgs e) { new Home().Show(); this.Hide(); }
        private void Orders_Click(object sender, EventArgs e) { new Orders().Show(); }
        private void Settings_Click(object sender, EventArgs e) { new Settings().Show(); }
        private void Restaurants_Click(object sender, EventArgs e) { new Restaurants().Show(); }
        private void Tracking_Click(object sender, EventArgs e) { new Tracking().Show(); }

        // Бутон "Админ" — отваря административния панел
        private void button65_Click(object sender, EventArgs e) { new AdminPanel().Show(); }

        // Бутон "Изход" — запазва данните и излиза от акаунта
        private void Logout_Click(object sender, EventArgs e)
        {
            DataManager.SaveData();
            DataManager.CurrentUser = null;
            new Form4().Show();
            this.Close();
        }

        // Метод за получаване на името на продукт от панел
        private string GetProductName(Panel p)
        {
            Label biggest = null;
            foreach (Control c in p.Controls)
            {
                if (c is Label lbl && !lbl.Text.Contains("EUR") && !string.IsNullOrEmpty(lbl.Text))
                {
                    if (biggest == null || lbl.Font.Size > biggest.Font.Size)
                        biggest = lbl;
                }
            }
            return biggest?.Text ?? "";
        }

        // Метод за получаване на цената на продукт от панел
        private decimal GetProductPrice(Panel p)
        {
            foreach (Control c in p.Controls)
            {
                if (c is Label lbl && lbl.Text.Contains("EUR"))
                {
                    string price = lbl.Text.Replace("EUR", "").Trim();
                    price = price.Replace(",", ".");
                    if (decimal.TryParse(price, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out decimal result))
                        return result;
                }
            }
            return 0;
        }

        // Празен click handler (не се използва)
        private void label54_Click(object sender, EventArgs e) { }

        // Бутон "Всички" — показва всички продукти
        private void button1_Click(object sender, EventArgs e)
        {
            panelAll2.Visible = true;
            panelBurger.Visible = false;
            panelBBQ.Visible = false;
            panelSide.Visible = false;
            panelDrinks2.Visible = false;
            panelAmerican.Visible = false;
        }

        // Бутон "Бургери" — показва само бургерите
        private void button2_Click(object sender, EventArgs e)
        {
            panelAll2.Visible = false;
            panelBurger.Visible = true;
            panelBBQ.Visible = false;
            panelSide.Visible = false;
            panelDrinks2.Visible = false;
            panelAmerican.Visible = false;
        }

        // Бутон "BBQ" — показва само BBQ продуктите
        private void button3_Click(object sender, EventArgs e)
        {
            panelAll2.Visible = false;
            panelBurger.Visible = false;
            panelBBQ.Visible = true;
            panelSide.Visible = false;
            panelDrinks2.Visible = false;
            panelAmerican.Visible = false;
        }

        // Бутон "Американско" — показва само американската храна
        private void button4_Click(object sender, EventArgs e)
        {
            panelAll2.Visible = false;
            panelBurger.Visible = false;
            panelBBQ.Visible = false;
            panelSide.Visible = false;
            panelDrinks2.Visible = false;
            panelAmerican.Visible = true;
            currentPanel = panelAmerican; // Задаваме активния панел
        }

        // Бутон "Гарнитури" — показва само гарнитурите
        private void button5_Click(object sender, EventArgs e)
        {
            panelAll2.Visible = false;
            panelBurger.Visible = false;
            panelBBQ.Visible = false;
            panelSide.Visible = true;
            panelDrinks2.Visible = false;
            panelAmerican.Visible = false;
        }

        // Бутон "Напитки" — показва само напитките
        private void button6_Click(object sender, EventArgs e)
        {
            panelAll2.Visible = false;
            panelBurger.Visible = false;
            panelBBQ.Visible = false;
            panelSide.Visible = false;
            panelDrinks2.Visible = true;
            panelAmerican.Visible = false;
        }

        // Бутон "Премахни" — премахва избрания продукт от количката
        private void button14_Click(object sender, EventArgs e)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            if (lstCart.SelectedItem == null)
            {
                MessageBox.Show("Изберете продукт от количката!");
                return;
            }

            string selected = lstCart.SelectedItem.ToString();
            string productName = selected.Split('x')[0].Trim();

            CartItem item = customer.Cart.FirstOrDefault(c => c.Product.Name == productName);
            if (item != null)
            {
                customer.Cart.Remove(item);
                lstCart.Items.Remove(lstCart.SelectedItem);
                decimal total = customer.Cart.Sum(c => c.Product.Price * c.Quantity);
                label267.Text = total.ToString("F2") + " EUR";
            }
        }

        // Метод за показване на сортирани резултати в SortResults форма
        private void ShowSorted(string sortType)
        {
            if (currentPanel == null) return;

            // Събираме всички продуктови панели от активния панел
            List<Panel> products = new List<Panel>();
            foreach (Control c in currentPanel.Controls)
            {
                if (c is Panel p)
                {
                    bool hasButton = false;
                    foreach (Control btn in p.Controls)
                        if (btn is Button) { hasButton = true; break; }
                    if (hasButton) products.Add(p);
                }
            }

            // Сортираме по избрания критерий
            List<Panel> sorted = new List<Panel>();
            switch (sortType)
            {
                case "name":
                    sorted = products.OrderBy(p => GetProductName(p),
                        StringComparer.Create(new System.Globalization.CultureInfo("bg-BG"), false)).ToList();
                    break;
                case "price_asc":
                    sorted = products.OrderBy(p => GetProductPrice(p)).ToList();
                    break;
                case "price_desc":
                    sorted = products.OrderByDescending(p => GetProductPrice(p)).ToList();
                    break;
                default:
                    sorted = products;
                    break;
            }

            // Отваряме SortResults форма и добавяме сортираните продукти
            SortResults sortForm = new SortResults();
            foreach (Panel p in sorted)
                sortForm.lstResults.Items.Add(GetProductName(p) + " - " + GetProductPrice(p).ToString("F2") + " EUR");

            sortForm.Show();
        }

        // Рекурсивен метод за намиране на всички продуктови панели (не се използва активно)
        private void GetAllProductPanels(Control parent, List<Panel> result)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Panel p)
                {
                    bool hasButton = false;
                    foreach (Control child in p.Controls)
                        if (child is Button) { hasButton = true; break; }

                    if (hasButton) result.Add(p);
                    else GetAllProductPanels(p, result); // Търсим рекурсивно по-дълбоко
                }
            }
        }

        // Бутони за сортиране на американското — А-Я, Цена ↑, Цена ↓
        private void button24_Click(object sender, EventArgs e) { currentPanel = panelAmerican; ShowSorted("name"); }
        private void button27_Click(object sender, EventArgs e) { currentPanel = panelAmerican; ShowSorted("price_asc"); }
        private void button29_Click(object sender, EventArgs e) { currentPanel = panelAmerican; ShowSorted("price_desc"); }

        // Бутони за сортиране на BBQ — А-Я, Цена ↑, Цена ↓
        private void button15_Click(object sender, EventArgs e) { currentPanel = panelBBQ; ShowSorted("name"); }
        private void button20_Click(object sender, EventArgs e) { currentPanel = panelBBQ; ShowSorted("price_asc"); }
        private void button22_Click(object sender, EventArgs e) { currentPanel = panelBBQ; ShowSorted("price_desc"); }

        // Бутони за сортиране на напитките — А-Я, Цена ↑, Цена ↓
        private void button25_Click(object sender, EventArgs e) { currentPanel = panelDrinks2; ShowSorted("name"); }
        private void button26_Click(object sender, EventArgs e) { currentPanel = panelDrinks2; ShowSorted("price_asc"); }
        private void button44_Click(object sender, EventArgs e) { currentPanel = panelDrinks2; ShowSorted("price_desc"); }

        // Бутони за сортиране на всички продукти — А-Я, Цена ↑, Цена ↓
        private void button54_Click(object sender, EventArgs e) { currentPanel = panelAll2; ShowSorted("name"); }
        private void button31_Click(object sender, EventArgs e) { currentPanel = panelAll2; ShowSorted("price_asc"); }
        private void button42_Click(object sender, EventArgs e) { currentPanel = panelAll2; ShowSorted("price_desc"); }

        // Бутони за сортиране на гарнитурите — А-Я, Цена ↑, Цена ↓
        private void button52_Click(object sender, EventArgs e) { currentPanel = panelSide; ShowSorted("name"); }
        private void button30_Click(object sender, EventArgs e) { currentPanel = panelSide; ShowSorted("price_asc"); }
        private void button40_Click(object sender, EventArgs e) { currentPanel = panelSide; ShowSorted("price_desc"); }

        // Бутони за сортиране на бургерите — А-Я, Цена ↑, Цена ↓
        private void button53_Click(object sender, EventArgs e) { currentPanel = panelBurger; ShowSorted("name"); }
        private void button28_Click(object sender, EventArgs e) { currentPanel = panelBurger; ShowSorted("price_asc"); }
        private void button37_Click(object sender, EventArgs e) { currentPanel = panelBurger; ShowSorted("price_desc"); }

        // Бутон "▲" — увеличава количеството на избрания продукт в количката
        private void button62_Click(object sender, EventArgs e)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            if (lstCart.SelectedItem == null)
            {
                MessageBox.Show("Изберете продукт от количката!");
                return;
            }

            string selected = lstCart.SelectedItem.ToString();
            string productName = selected.Split('x')[0].Trim();

            CartItem item = customer.Cart.FirstOrDefault(c => c.Product.Name == productName);
            if (item != null)
            {
                // Увеличаваме количеството с 1
                item.Quantity++;
                lstCart.Items.Clear();
                foreach (var i in customer.Cart)
                    lstCart.Items.Add($"{i.Product.Name} x{i.Quantity} - {i.Product.Price:F2} EUR");
                label267.Text = customer.Cart.Sum(c => c.Product.Price * c.Quantity).ToString("F2") + " EUR";
            }
        }

        // Бутон "▼" — намалява количеството на избрания продукт в количката
        private void button61_Click(object sender, EventArgs e)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            if (lstCart.SelectedItem == null)
            {
                MessageBox.Show("Изберете продукт от количката!");
                return;
            }

            string selected = lstCart.SelectedItem.ToString();
            string productName = selected.Split('x')[0].Trim();

            CartItem item = customer.Cart.FirstOrDefault(c => c.Product.Name == productName);
            if (item != null)
            {
                if (item.Quantity > 1)
                    item.Quantity--;          // Намаляваме количеството с 1
                else
                    customer.Cart.Remove(item); // Ако е 1 — премахваме продукта

                lstCart.Items.Clear();
                foreach (var i in customer.Cart)
                    lstCart.Items.Add($"{i.Product.Name} x{i.Quantity} - {i.Product.Price:F2} EUR");
                label267.Text = customer.Cart.Sum(c => c.Product.Price * c.Quantity).ToString("F2") + " EUR";
            }
        }
        private void UpdateTrackingPanel()
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null || customer.OrderHistory.Count == 0) return;

            var lastOrder = customer.OrderHistory[customer.OrderHistory.Count - 1];

            // Нулираме всичко на сиво
            label7.ForeColor = System.Drawing.Color.Gray;
            label8.ForeColor = System.Drawing.Color.Gray;
            label9.ForeColor = System.Drawing.Color.Gray;
            label10.ForeColor = System.Drawing.Color.Gray;

            // Нулираме времената
            label12.Text = "";
            label13.Text = "";
            label39.Text = "";
            label40.Text = "";

            // Оцветяваме според статуса + попълваме времената
            switch (lastOrder.Status)
            {
                case OrderStatus.Pending:
                    label7.ForeColor = System.Drawing.Color.Green;
                    label12.Text = lastOrder.Date.ToString("HH:mm");
                    break;

                case OrderStatus.Preparing:
                    label7.ForeColor = System.Drawing.Color.Green;
                    label8.ForeColor = System.Drawing.Color.Green;
                    label12.Text = lastOrder.Date.ToString("HH:mm");
                    label13.Text = lastOrder.Date.AddMinutes(4).ToString("HH:mm");
                    break;

                case OrderStatus.OnTheWay:
                    label7.ForeColor = System.Drawing.Color.Green;
                    label8.ForeColor = System.Drawing.Color.Green;
                    label9.ForeColor = System.Drawing.Color.Green;
                    label12.Text = lastOrder.Date.ToString("HH:mm");
                    label13.Text = lastOrder.Date.AddMinutes(4).ToString("HH:mm");
                    label39.Text = lastOrder.Date.AddMinutes(29).ToString("HH:mm");
                    break;

                case OrderStatus.Delivered:
                    label7.ForeColor = System.Drawing.Color.Green;
                    label8.ForeColor = System.Drawing.Color.Green;
                    label9.ForeColor = System.Drawing.Color.Green;
                    label10.ForeColor = System.Drawing.Color.Green;
                    label12.Text = lastOrder.Date.ToString("HH:mm");
                    label13.Text = lastOrder.Date.AddMinutes(4).ToString("HH:mm");
                    label39.Text = lastOrder.Date.AddMinutes(29).ToString("HH:mm");
                    label40.Text = lastOrder.Date.AddMinutes(34).ToString("HH:mm");
                    break;
            }
        }
        //Метод за обновяване на статусите на поръчката в реално време чрез Timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateTrackingPanel();
        }
    }
}
