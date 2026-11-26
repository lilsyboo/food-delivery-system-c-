using _11a_15__22.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11a_15__22
{// Форма за Pizza House — показва менюто на пицарията с всички категории
    public partial class Form1 : Form
    {  // Текущо активният панел — използва се за сортиране
        public Panel currentPanel = null;
        // Флаг — показва дали панелите са зададени отвън (от Home или ComboBox)
        public bool PanelAlreadySet = false;
        // Метод за скриване на всички панели
        private void HideAll()
        {

            foreach (Control c in this.Controls)
            {
                if (c is Panel)
                {
                    c.Visible = false;
                }
            }
        }
        // Метод за принудително показване на контрола и всичките му родители
        public void ForceShow(Control item)
        {
            if (item == null) return;

            // Събираме всички родителски контроли
            var ancestors = new List<Control>();
            var p = item.Parent;
            while (p != null)
            {
                ancestors.Add(p);
                p = p.Parent;
            }

            // Спираме layout-а от горе надолу за да избегнем трептене
            for (int i = ancestors.Count - 1; i >= 0; i--)
            {
                try { ancestors[i].SuspendLayout(); } catch { }
            }

            try
            {
                // Показваме всички родители и ги извеждаме напред
                foreach (var a in ancestors)
                {
                    if (!a.Visible) a.Visible = true;
                    a.BringToFront();
                }

                // Показваме самия контрол
                if (!item.Visible) item.Visible = true;
                item.BringToFront();
                item.Invalidate();
                item.Update();
            }
            finally
            {
                // Възобновяваме layout-а
                foreach (var a in ancestors)
                {
                    try { a.ResumeLayout(true); } catch { }
                }
            }
        }
        // Конструктор — инициализира компонентите и настройките за рендиране
        public Form1()
        {
            InitializeComponent();
            // Намаляваме трептенето при показване/скриване на панели
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.DoubleBuffered = true;

            // Активираме двойно буфериране за всички дъщерни контроли
            EnableDoubleBuffering(this);

            // Изтриваме стария лог файл и започваме да следим промените на видимостта
            try { File.Delete(Path.Combine(Application.StartupPath, "visibility_log.txt")); } catch { }
            WatchVisibility(this);
        }

        // Метод за активиране на двойно буфериране чрез рефлексия
        private void EnableDoubleBuffering(Control root)
        {
            if (root == null) return;

            // Достъпваме protected DoubleBuffered свойство чрез рефлексия
            var prop = root.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (prop != null && prop.CanWrite)
            {
                try { prop.SetValue(root, true, null); } catch { }
            }

            // Рекурсивно активираме за всички дъщерни контроли
            foreach (Control c in root.Controls)
                EnableDoubleBuffering(c);
        }


        // Метод за следене на промените на видимостта на контролите (за дебъгване)
        private void WatchVisibility(Control c)
        {
            if (c == null) return;
            c.VisibleChanged += (s, e) =>
            {
                var ctrl = (Control)s;
                var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                var sb = new StringBuilder();
                sb.AppendLine($"{ts} VISIBLE_CHANGE: {ctrl.Name} Visible={ctrl.Visible}");

                // Записваме stack trace за дебъгване
                var st = new StackTrace(1, true);
                var frames = st.GetFrames();
                if (frames != null)
                {
                    int count = Math.Min(8, frames.Length);
                    for (int i = 0; i < count; i++)
                    {
                        var f = frames[i];
                        var method = f.GetMethod();
                        if (method != null)
                        {
                            var declaring = method.DeclaringType != null ? method.DeclaringType.FullName : "<no-type>";
                            sb.AppendLine($"  at {declaring}.{method.Name} (in {Path.GetFileName(f.GetFileName() ?? "?")}:line {f.GetFileLineNumber()})");
                        }
                    }
                }
                sb.AppendLine(new string('-', 80));

                try
                {
                    var logPath = Path.Combine(Application.StartupPath, "visibility_log.txt");
                    File.AppendAllText(logPath, sb.ToString());
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Failed to write visibility log: " + ex.Message);
                }
            };

            foreach (Control child in c.Controls)
                WatchVisibility(child);
        }


        // Събитие при рисуване на panel1 (не се използва)
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        // Празни click handler-и за labels (не се използват)
        private void label21_Click(object sender, EventArgs e) { }
        private void label51_Click(object sender, EventArgs e) { }
        private void label105_Click(object sender, EventArgs e) { }
        private void label200_Click(object sender, EventArgs e) { }


        private void button16_Click(object sender, EventArgs e)
        {
            button1.TextAlign = ContentAlignment.TopRight;
            Form1 pizzaForm = new Form1();
            pizzaForm.Show();
            this.Hide(); // Скриваме главното меню, докато сме в ресторанта

            pizzaForm.panelAll.Visible = true;
            pizzaForm.panelPasta.Visible = false;
            pizzaForm.panelSalad.Visible = false;
            pizzaForm.panelDessert.Visible = false;
            pizzaForm.panelDrinks.Visible = false;
            pizzaForm.panelpizzas.Visible = false;
            currentPanel = panelAll;
        }

        // Бутон "Всички" — показва всички продукти
        private void button1_Click(object sender, EventArgs e)
        {
            panelAll.Visible = true;
            panelPasta.Visible = false;
            panelSalad.Visible = false;
            panelDessert.Visible = false;
            panelDrinks.Visible = false;
            panelpizzas.Visible = false;
            currentPanel = panelAll; // Задаваме активния панел
        }

        // Бутон "Пица" — показва само пиците
        private void button2_Click(object sender, EventArgs e)
        {
            panelAll.Visible = false;
            panelPasta.Visible = false;
            panelSalad.Visible = false;
            panelDessert.Visible = false;
            panelDrinks.Visible = false;
            panelpizzas.Visible = true;
            currentPanel = panelpizzas; // Задаваме активния панел
        }

        // Бутон "Салати" — показва само салатите
        private void button4_Click(object sender, EventArgs e)
        {
            panelAll.Visible = false;
            panelPasta.Visible = false;
            panelSalad.Visible = true;
            panelDessert.Visible = false;
            panelDrinks.Visible = false;
            panelpizzas.Visible = false;
            currentPanel = panelSalad; // Задаваме активния панел
        }

        // Бутон "Паста" — показва само пастите
        private void button3_Click(object sender, EventArgs e)
        {
            panelAll.Visible = false;
            panelPasta.Visible = true;
            panelSalad.Visible = false;
            panelDessert.Visible = false;
            panelDrinks.Visible = false;
            panelpizzas.Visible = false;
            currentPanel = panelPasta; // Задаваме активния панел
        }

        // Бутон "Десерти" — показва само десертите
        private void button5_Click(object sender, EventArgs e)
        {
            panelAll.Visible = false;
            panelPasta.Visible = false;
            panelSalad.Visible = false;
            panelDessert.Visible = true;
            panelDrinks.Visible = false;
            panelpizzas.Visible = false;
            currentPanel = panelDessert; // Задаваме активния панел
        }

        // Бутон "Напитки" — показва само напитките
        private void button6_Click(object sender, EventArgs e)
        {
            panelAll.Visible = false;
            panelPasta.Visible = false;
            panelSalad.Visible = false;
            panelDessert.Visible = false;
            panelDrinks.Visible = true;
            panelpizzas.Visible = false;
            currentPanel = panelDrinks; // Задаваме активния панел
        }
        // Събитие при зареждане на формата — инициализира панелите и зарежда данните
        private void Form1_Load(object sender, EventArgs e)
        {
            if (!PanelAlreadySet)
            {
                // Вземаме категорията от търсачката
                string cat = DataManager.LastSearchCategory;

                // Скриваме всички панели
                panelpizzas.Visible = false;
                panelPasta.Visible = false;
                panelSalad.Visible = false;
                panelDrinks.Visible = false;
                panelDessert.Visible = false;
                panelAll.Visible = false;

                // Показваме панела според търсената категория
                if (cat == "pizza") { panelpizzas.Visible = true; currentPanel = panelpizzas; }
                else if (cat == "pizzaria") { panelAll.Visible = true; currentPanel = panelAll; }
                else if (cat == "pasta") { panelPasta.Visible = true; currentPanel = panelPasta; }
                else if (cat == "salad") { panelSalad.Visible = true; currentPanel = panelSalad; }
                else if (cat == "drinks") { panelDrinks.Visible = true; currentPanel = panelDrinks; }
                else { panelAll.Visible = true; currentPanel = panelAll; } // По подразбиране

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
                label346.Text = total.ToString("F2") + " EUR";
            }

            // Закачаме всички "+" бутони към общия handler
            AttachPlusButtons(this);

            // Осигуряваме валиден currentPanel
            if (currentPanel == null || currentPanel.Name == "panel11")
                currentPanel = panelAll;
            UpdateTrackingPanel();
            // Отваряме формата на цял екран
            this.WindowState = FormWindowState.Maximized;
        }
        // Рекурсивно закача всички "+" бутони към PlusButton_Click handler
        private void AttachPlusButtons(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Закачаме handler само за бутони с текст "+"
                if (c is Button btn && btn.Text == "+")
                    btn.Click += PlusButton_Click;

                // Търсим рекурсивно в дъщерните контроли
                if (c.Controls.Count > 0)
                    AttachPlusButtons(c);
            }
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
            label346.Text = total.ToString("F2") + " EUR";
        }

        // Метод за обновяване на хедъра с потребителското име и роля
        public void UpdateUserHeader()
        {
            if (DataManager.CurrentUser != null)
            {
                // Показваме потребителското име
                lblUser.Text = DataManager.CurrentUser.Username;

                // Задаваме ролята и видимостта на Admin бутона
                if (DataManager.CurrentUser is Admin)
                {
                    label15.Text = "Администратор";
                    button65.Visible = true;  // Показваме Admin бутона
                }
                else if (DataManager.CurrentUser is Customer)
                {
                    label15.Text = "Клиент";
                    button65.Visible = false;  // Скриваме Admin бутона
                }
                else
                {
                    label15.Text = "Потребител";
                    button65.Visible = false;
                }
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

        // Бутон "Любими" — отваря формата с любими продукти
        private void Favourites_Click(object sender, EventArgs e)
        {
            Fav favsForm = new Fav();
            favsForm.Show();
        }

        // Бутон "Burger Place" в долното меню — отваря формата за бургерите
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
        private void button8_Click(object sender, EventArgs e)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            // Изчистваме количката и UI-а
            customer.Cart.Clear();
            lstCart.Items.Clear();
            label346.Text = "0.00 EUR";
        }

        // Бутон "Начало" — връща към главния екран
        private void Home_Click(object sender, EventArgs e)
        {
            new Home().Show();
            this.Hide();
        }

        // Бутон "Поръчки" — отваря формата с поръчките
        private void Orders_Click(object sender, EventArgs e)
        {
            new Orders().Show();
        }

        // Бутон "Настройки" — отваря формата с настройките
        private void Settings_Click(object sender, EventArgs e)
        {
            new Settings().Show();
        }

        // Бутон "Изход" — запазва данните, излиза от акаунта и отваря Login формата
        private void Logout_Click(object sender, EventArgs e)
        {
            DataManager.SaveData();         // Запазваме данните в JSON файлове
            DataManager.CurrentUser = null; // Нулираме текущия потребител
            new Form4().Show();             // Отваряме Login формата
            this.Close();
        }

        // Бутон "Админ" — отваря административния панел
        private void button65_Click(object sender, EventArgs e)
        {
            new AdminPanel().Show();
        }

        // Метод за получаване на името на продукт от панел
        // Взема label-а с най-голям шрифт (обикновено е името)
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
        // Търси label който съдържа "EUR"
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

        // Бутон "Ресторанти" — отваря формата с всички ресторанти
        private void Restaurants_Click(object sender, EventArgs e)
        {
            new Restaurants().Show();
        }

        // Бутон "Проследяване" — отваря формата за проследяване на поръчка
        private void Tracking_Click(object sender, EventArgs e)
        {
            new Tracking().Show();
        }

        // Бутони за сортиране на напитките — А-Я, Цена ↑, Цена ↓
        private void button9_Click(object sender, EventArgs e) { ShowSorted("name"); }
        private void button10_Click(object sender, EventArgs e) { ShowSorted("price_asc"); }
        private void button11_Click(object sender, EventArgs e) { ShowSorted("price_desc"); }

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
                    // Продуктов панел = панел който съдържа бутон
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
                    // Сортираме по азбучен ред на български
                    sorted = products.OrderBy(p => GetProductName(p),
                        StringComparer.Create(new System.Globalization.CultureInfo("bg-BG"), false)).ToList();
                    break;
                case "price_asc":
                    // Сортираме от най-евтино към най-скъпо
                    sorted = products.OrderBy(p => GetProductPrice(p)).ToList();
                    break;
                case "price_desc":
                    // Сортираме от най-скъпо към най-евтино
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

        // Бутон "Премахни" — премахва избрания продукт от количката
        private void button12_Click(object sender, EventArgs e)
        {
            Customer customer = DataManager.CurrentUser as Customer;
            if (customer == null) return;

            if (lstCart.SelectedItem == null)
            {
                MessageBox.Show("Изберете продукт от количката!");
                return;
            }

            // Вземаме името на избрания продукт
            string selected = lstCart.SelectedItem.ToString();
            string productName = selected.Split('x')[0].Trim();

            // Намираме и премахваме продукта от количката
            CartItem item = customer.Cart.FirstOrDefault(c => c.Product.Name == productName);
            if (item != null)
            {
                customer.Cart.Remove(item);
                lstCart.Items.Remove(lstCart.SelectedItem);
                decimal total = customer.Cart.Sum(c => c.Product.Price * c.Quantity);
                label346.Text = total.ToString("F2") + " EUR";
            }
        }

        // Бутони за сортиране на салатите — А-Я, Цена ↑, Цена ↓
        private void button13_Click_1(object sender, EventArgs e) { currentPanel = panelSalad; ShowSorted("name"); }
        private void button14_Click(object sender, EventArgs e) { currentPanel = panelSalad; ShowSorted("price_asc"); }
        private void button15_Click(object sender, EventArgs e) { currentPanel = panelSalad; ShowSorted("price_desc"); }

        // Бутони за сортиране на десертите — А-Я, Цена ↑, Цена ↓
        private void button21_Click(object sender, EventArgs e) { currentPanel = panelDessert; ShowSorted("name"); }
        private void button22_Click(object sender, EventArgs e) { currentPanel = panelDessert; ShowSorted("price_asc"); }
        private void button23_Click(object sender, EventArgs e) { currentPanel = panelDessert; ShowSorted("price_desc"); }

        // Бутони за сортиране на пастите — А-Я, Цена ↑, Цена ↓
        private void button24_Click(object sender, EventArgs e) { currentPanel = panelPasta; ShowSorted("name"); }
        private void button27_Click(object sender, EventArgs e) { currentPanel = panelPasta; ShowSorted("price_asc"); }
        private void button29_Click(object sender, EventArgs e) { currentPanel = panelPasta; ShowSorted("price_desc"); }

        // Бутони за сортиране на пиците — А-Я, Цена ↑, Цена ↓
        private void button36_Click(object sender, EventArgs e) { currentPanel = panelpizzas; ShowSorted("name"); }
        private void button37_Click(object sender, EventArgs e) { currentPanel = panelpizzas; ShowSorted("price_asc"); }
        private void button38_Click(object sender, EventArgs e) { currentPanel = panelpizzas; ShowSorted("price_desc"); }

        // Бутони за сортиране на всички продукти — А-Я, Цена ↑, Цена ↓
        private void button39_Click(object sender, EventArgs e) { currentPanel = panel6; ShowSorted("name"); }
        private void button41_Click(object sender, EventArgs e) { currentPanel = panel6; ShowSorted("price_asc"); }
        private void button42_Click(object sender, EventArgs e) { currentPanel = panel6; ShowSorted("price_desc"); }

        // Бутон "▲" — увеличава количеството на избрания продукт в количката
        private void button44_Click(object sender, EventArgs e)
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
                // Обновяваме визуално listBox-а
                lstCart.Items.Clear();
                foreach (var i in customer.Cart)
                    lstCart.Items.Add($"{i.Product.Name} x{i.Quantity} - {i.Product.Price:F2} EUR");
                label346.Text = customer.Cart.Sum(c => c.Product.Price * c.Quantity).ToString("F2") + " EUR";
            }
        }

        // Бутон "▼" — намалява количеството на избрания продукт в количката
        private void button45_Click(object sender, EventArgs e)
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

                // Обновяваме визуално listBox-а
                lstCart.Items.Clear();
                foreach (var i in customer.Cart)
                    lstCart.Items.Add($"{i.Product.Name} x{i.Quantity} - {i.Product.Price:F2} EUR");
                label346.Text = customer.Cart.Sum(c => c.Product.Price * c.Quantity).ToString("F2") + " EUR";
            }
        }
        //Метод за обновяване на статусите на поръчката в реално време чрез Timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateTrackingPanel();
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
            label23.Text = "";
            label24.Text = "";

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
                    label23.Text = lastOrder.Date.AddMinutes(29).ToString("HH:mm");
                    break;

                case OrderStatus.Delivered:
                    label7.ForeColor = System.Drawing.Color.Green;
                    label8.ForeColor = System.Drawing.Color.Green;
                    label9.ForeColor = System.Drawing.Color.Green;
                    label10.ForeColor = System.Drawing.Color.Green;
                    label12.Text = lastOrder.Date.ToString("HH:mm");
                    label13.Text = lastOrder.Date.AddMinutes(4).ToString("HH:mm");
                    label23.Text = lastOrder.Date.AddMinutes(29).ToString("HH:mm");
                    label24.Text = lastOrder.Date.AddMinutes(34).ToString("HH:mm");
                    break;
            }
        }
    }
}