using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Store1.model
{
    public partial class OrderForm : Form
    {
        private CartManager _cartManager;
        private List<CartItem> _cartItems;
        private int _userId;
        private decimal _totalAmount;

        // Элементы управления
        private DataGridView dgvOrderItems;
        private ComboBox cmbPaymentMethod;
        private TextBox txtAddress;
        private TextBox txtComment;
        private Button btnConfirm;
        private Button btnCancel;
        private Label lblTotalValue;

        public OrderForm(int userId, List<CartItem> cartItems, decimal totalAmount)
        {
            _userId = userId;
            _cartItems = cartItems;
            _totalAmount = totalAmount;
            _cartManager = new CartManager(userId);

            // НЕ вызываем InitializeComponent() здесь
            CreateControls(); // Создаем элементы вручную

            LoadData();
            LoadUserAddress();
        }

        private void CreateControls()
        {
            this.Text = "Оформление заказа";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 240, 245);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Заголовок
            Label lblTitle = new Label
            {
                Text = "ОФОРМЛЕНИЕ ЗАКАЗА",
                Location = new Point(30, 20),
                Size = new Size(400, 40),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            // DataGridView для товаров
            Label lblProducts = new Label
            {
                Text = "Состав заказа:",
                Location = new Point(30, 70),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            dgvOrderItems = new DataGridView
            {
                Location = new Point(30, 100),
                Size = new Size(820, 250),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            // Настройка стилей
            dgvOrderItems.EnableHeadersVisualStyles = false;
            dgvOrderItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvOrderItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrderItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvOrderItems.ColumnHeadersHeight = 40;
            dgvOrderItems.RowTemplate.Height = 30;

            // Колонки
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Товар",
                DataPropertyName = "ProductName",
                Width = 350
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "Цена",
                DataPropertyName = "ProductPrice",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "Кол-во",
                DataPropertyName = "Quantity",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Total",
                HeaderText = "Сумма",
                DataPropertyName = "TotalPrice",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // Панель доставки
            Label lblDelivery = new Label
            {
                Text = "Данные доставки:",
                Location = new Point(30, 370),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            // Способ оплаты
            Label lblPayment = new Label
            {
                Text = "Способ оплаты:",
                Location = new Point(50, 410),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };

            cmbPaymentMethod = new ComboBox
            {
                Location = new Point(180, 410),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbPaymentMethod.Items.AddRange(new object[] {
                "Наличными при получении",
                "Банковской картой онлайн",
                "Картой при получении"
            });
            cmbPaymentMethod.SelectedIndex = 0;

            // Адрес доставки
            Label lblAddress = new Label
            {
                Text = "Адрес доставки:",
                Location = new Point(50, 450),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };

            txtAddress = new TextBox
            {
                Location = new Point(180, 450),
                Size = new Size(500, 25),
                Font = new Font("Segoe UI", 10)
            };

            // Комментарий
            Label lblComment = new Label
            {
                Text = "Комментарий:",
                Location = new Point(50, 490),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };

            txtComment = new TextBox
            {
                Location = new Point(180, 490),
                Size = new Size(500, 25),
                Font = new Font("Segoe UI", 10)
            };

            // Нижняя панель
            Panel bottomPanel = new Panel
            {
                Location = new Point(0, 550),
                Size = new Size(900, 150),
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblTotal = new Label
            {
                Text = "ИТОГО К ОПЛАТЕ:",
                Location = new Point(500, 30),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            lblTotalValue = new Label
            {
                Text = _totalAmount.ToString("C2"),
                Location = new Point(710, 25),
                Size = new Size(150, 40),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Кнопки
            btnCancel = new Button
            {
                Text = "ОТМЕНА",
                Location = new Point(550, 80),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            btnConfirm = new Button
            {
                Text = "ПОДТВЕРДИТЬ ЗАКАЗ",
                Location = new Point(680, 80),
                Size = new Size(180, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            bottomPanel.Controls.Add(lblTotal);
            bottomPanel.Controls.Add(lblTotalValue);
            bottomPanel.Controls.Add(btnCancel);
            bottomPanel.Controls.Add(btnConfirm);

            // Добавляем все на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblProducts);
            this.Controls.Add(dgvOrderItems);
            this.Controls.Add(lblDelivery);
            this.Controls.Add(lblPayment);
            this.Controls.Add(cmbPaymentMethod);
            this.Controls.Add(lblAddress);
            this.Controls.Add(txtAddress);
            this.Controls.Add(lblComment);
            this.Controls.Add(txtComment);
            this.Controls.Add(bottomPanel);
        }

        // Остальные методы остаются без изменений
        private void LoadData()
        {
            dgvOrderItems.DataSource = null;
            dgvOrderItems.DataSource = _cartItems;
        }

        private void LoadUserAddress()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();
                    string query = @"SELECT TOP 1 адрес_доставки 
                                    FROM Заказы 
                                    WHERE id_пользователя = @UserId 
                                    ORDER BY дата_заказа DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", _userId);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            txtAddress.Text = result.ToString();
                        }
                    }
                }
            }
            catch { }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Введите адрес доставки!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Подтвердить оформление заказа?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int orderId = CreateOrder();

                    if (orderId > 0)
                    {
                        CreateOrderItems(orderId);
                        _cartManager.ClearCart();

                        MessageBox.Show($"Заказ №{orderId} успешно оформлен!\n\nСпасибо за покупку!",
                            "Заказ оформлен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private int CreateOrder()
        {
            using (SqlConnection conn = new SqlConnection(Class1.connectionString))
            {
                conn.Open();

                string query = @"
                    INSERT INTO Заказы (
                        id_пользователя, дата_заказа, статус_заказа, общая_сумма, 
                        адрес_доставки, способ_оплаты, комментарий
                    ) VALUES (
                        @UserId, GETDATE(), 'новый', @Total, @Address, @Payment, @Comment
                    );
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", _userId);
                    cmd.Parameters.AddWithValue("@Total", _totalAmount);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                    string paymentMethod = "";
                    if (cmbPaymentMethod.SelectedIndex == 0)
                        paymentMethod = "наличные";
                    else if (cmbPaymentMethod.SelectedIndex == 1)
                        paymentMethod = "онлайн";
                    else
                        paymentMethod = "карта_при_получении";

                    cmd.Parameters.AddWithValue("@Payment", paymentMethod);

                    cmd.Parameters.AddWithValue("@Comment",
                        string.IsNullOrWhiteSpace(txtComment.Text) ? DBNull.Value : (object)txtComment.Text);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private void CreateOrderItems(int orderId)
        {
            using (SqlConnection conn = new SqlConnection(Class1.connectionString))
            {
                conn.Open();

                foreach (var item in _cartItems)
                {
                    string query = @"
                        INSERT INTO ПозицииЗаказа (
                            id_заказа, id_товара, количество, 
                            цена_на_момент_покупки, сумма_позиции
                        ) VALUES (
                            @OrderId, @ProductId, @Quantity, @Price, @Total
                        )";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderId", orderId);
                        cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                        cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        cmd.Parameters.AddWithValue("@Price", item.ProductPrice);
                        cmd.Parameters.AddWithValue("@Total", item.TotalPrice);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}