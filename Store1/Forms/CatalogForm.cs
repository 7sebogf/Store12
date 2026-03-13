using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Store1.model
{
    public partial class CatalogForm : Form
    {
        private ProductManager _productManager;
        private CartManager _cartManager;
        private List<Product> _currentProducts;
        private int _currentUserId;
        private bool _isAdmin;

        public CatalogForm(int userId)
        {
            InitializeComponent();

            _currentUserId = userId;
            _productManager = new ProductManager();
            _cartManager = new CartManager(userId);
            _isAdmin = UserManager.IsAdmin(userId);

            SetupForm();
            LoadProducts();
            UpdateCartCounter();
        }

        private void SetupForm()
        {
            string userName = GetUserName(_currentUserId);
            lblUser.Text = $"Пользователь: {userName}";
            btnAdmin.Visible = _isAdmin;

            txtSearch.TextChanged += TxtSearch_TextChanged;
            btnSearch.Click += BtnSearch_Click;
            btnCart.Click += BtnCart_Click;
            btnAdmin.Click += BtnAdmin_Click;
        }

        private string GetUserName(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();
                    string query = "SELECT имя, фамилия FROM Пользователи WHERE id_пользователя = @UserId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return $"{reader["имя"]} {reader["фамилия"]}";
                            }
                        }
                    }
                }
            }
            catch { }
            return "Пользователь";
        }

        private void LoadProducts()
        {
            _currentProducts = _productManager.GetAllProducts();
            DisplayProducts(_currentProducts);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchProducts(txtSearch.Text);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchProducts(txtSearch.Text);
        }

        private void SearchProducts(string searchTerm)
        {
            _currentProducts = string.IsNullOrWhiteSpace(searchTerm)
                ? _productManager.GetAllProducts()
                : _productManager.SearchProducts(searchTerm);
            DisplayProducts(_currentProducts);
        }

        private void DisplayProducts(List<Product> products)
        {
            flowPanel.Controls.Clear();

            if (products == null || products.Count == 0)
            {
                flowPanel.Controls.Add(new Label
                {
                    Text = "Товары не найдены",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Location = new Point(50, 50)
                });
                return;
            }

            foreach (Product product in products)
            {
                flowPanel.Controls.Add(CreateProductCard(product));
            }
        }

        private Panel CreateProductCard(Product product)
        {
            Panel card = new Panel
            {
                Width = 250,
                Height = 380,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(15),
                BackColor = Color.White,
                Tag = product
            };

            // КРАСИВАЯ ЗАГЛУШКА вместо картинки
            PictureBox pbImage = new PictureBox
            {
                Width = 230,
                Height = 150,
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = CreateBeautifulPlaceholder(product.Article)
            };

            Label lblName = new Label
            {
                Text = product.Name,
                Location = new Point(10, 170),
                Width = 230,
                Height = 50,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };

            Label lblPrice = new Label
            {
                Text = product.DisplayPrice,
                Location = new Point(10, 230),
                Width = 230,
                Height = 30,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblArticle = new Label
            {
                Text = $"Арт: {product.Article}",
                Location = new Point(10, 265),
                Width = 230,
                Height = 20,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblStatus = new Label
            {
                Text = GetStatusText(product.Status),
                Location = new Point(10, 285),
                Width = 230,
                Height = 20,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = GetStatusColor(product.Status),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnAddToCart = new Button
            {
                Text = "В КОРЗИНУ",
                Location = new Point(10, 315),
                Width = 230,
                Height = 40,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Tag = product
            };
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.Click += BtnAddToCart_Click;

            if (product.Status != "в_наличии" && product.Status != "ожидается")
            {
                btnAddToCart.Enabled = false;
                btnAddToCart.BackColor = Color.Gray;
                btnAddToCart.Text = "НЕТ В НАЛИЧИИ";
            }

            card.Controls.AddRange(new Control[] {
                pbImage, lblName, lblPrice, lblArticle, lblStatus, btnAddToCart
            });

            if (_isAdmin)
            {
                AddEditIcon(card, product);
            }

            return card;
        }

        private void AddEditIcon(Panel card, Product product)
        {
            Label lblEdit = new Label
            {
                Text = "✎",
                Location = new Point(210, 5),
                Size = new Size(30, 30),
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.Blue,
                Cursor = Cursors.Hand,
                Tag = product
            };

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(lblEdit, "Редактировать товар");

            lblEdit.Click += (s, e) =>
            {
                Product selectedProduct = (Product)((Label)s).Tag;
                AdminProductForm adminForm = new AdminProductForm(_currentUserId, selectedProduct.Id);
                if (adminForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            };

            card.Controls.Add(lblEdit);
        }

        private string GetStatusText(string status)
        {
            switch (status)
            {
                case "в_наличии": return "✓ В наличии";
                case "нет_в_наличии": return "✗ Нет в наличии";
                case "под_заказ": return "⏳ Под заказ";
                case "ожидается": return "⏳ Ожидается";
                case "снят_с_продажи": return "🚫 Снят с продажи";
                default: return status;
            }
        }

        private Color GetStatusColor(string status)
        {
            switch (status)
            {
                case "в_наличии": return Color.Green;
                case "нет_в_наличии": return Color.Red;
                case "под_заказ": return Color.Orange;
                case "ожидается": return Color.Orange;
                case "снят_с_продажи": return Color.Gray;
                default: return Color.Black;
            }
        }

        // КРАСИВАЯ ЗАГЛУШКА
        private Image CreateBeautifulPlaceholder(string article)
        {
            Bitmap bmp = new Bitmap(230, 150);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Градиентный фон
                Rectangle rect = new Rectangle(0, 0, 230, 150);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(52, 73, 94),
                    Color.FromArgb(44, 62, 80),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(brush, rect);
                }

                // Золотая рамка
                using (Pen pen = new Pen(Color.FromArgb(241, 196, 15), 2))
                {
                    g.DrawRectangle(pen, 5, 5, 220, 140);
                }

                // Иконка товара
                using (Font iconFont = new Font("Segoe UI", 40))
                {
                    g.DrawString("🛍️", iconFont, Brushes.White, new PointF(80, 30));
                }

                // Артикул
                if (!string.IsNullOrEmpty(article))
                {
                    using (Font articleFont = new Font("Segoe UI", 10, FontStyle.Bold))
                    {
                        SizeF textSize = g.MeasureString(article, articleFont);
                        float x = (230 - textSize.Width) / 2;
                        g.DrawString(article, articleFont, Brushes.White, x, 110);
                    }
                }
                else
                {
                    using (Font textFont = new Font("Segoe UI", 10))
                    {
                        g.DrawString("Нет фото", textFont, Brushes.White, 80, 110);
                    }
                }
            }
            return bmp;
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            Product product = (Product)btn.Tag;

            if (_cartManager.AddToCart(product.Id))
            {
                MessageBox.Show($"Товар \"{product.Name}\" добавлен в корзину", "Успешно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateCartCounter();
            }
            else
            {
                MessageBox.Show("Ошибка при добавлении товара в корзину", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartCounter()
        {
            int count = _cartManager.GetCartItemsCount();
            btnCart.Text = $"🛒 Корзина ({count})";
        }

        private void BtnCart_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm(_currentUserId);
            cartForm.FormClosed += (s, args) => UpdateCartCounter();
            cartForm.ShowDialog();
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            ContextMenuStrip adminMenu = new ContextMenuStrip
            {
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                ShowImageMargin = false
            };

            ToolStripMenuItem addProduct = new ToolStripMenuItem("➕ Добавить новый товар")
            {
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White
            };
            addProduct.Click += (s, ev) =>
            {
                AdminProductForm adminForm = new AdminProductForm(_currentUserId);
                if (adminForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            };

            ToolStripMenuItem refreshCatalog = new ToolStripMenuItem("🔄 Обновить каталог")
            {
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White
            };
            refreshCatalog.Click += (s, ev) => LoadProducts();

            ToolStripMenuItem viewOrders = new ToolStripMenuItem("📋 Просмотр заказов")
            {
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.Gold
            };
            viewOrders.Click += (s, ev) =>
            {
                OrdersForm ordersForm = new OrdersForm(_currentUserId);
                ordersForm.ShowDialog();
            };

            adminMenu.Items.Add(addProduct);
            adminMenu.Items.Add(refreshCatalog);
            adminMenu.Items.Add(new ToolStripSeparator { ForeColor = Color.Gray });
            adminMenu.Items.Add(viewOrders);

            adminMenu.Show(btnAdmin, new Point(0, btnAdmin.Height));
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }
    }
}