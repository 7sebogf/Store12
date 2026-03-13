using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Store1.model
{
    public partial class OrdersForm : Form
    {
        private int _currentUserId;
        private bool _isAdmin;
        private DataGridView dgvOrders;
        private DataGridView dgvOrderItems;
        private ComboBox cmbStatusFilter;
        private DateTimePicker dtpDateFrom;
        private DateTimePicker dtpDateTo;
        private Label lblTotalOrders;
        private Label lblTotalSum;
        private Label lblSelectedOrderInfo;
        private Panel filterPanel;
        private SplitContainer splitContainer;

        public OrdersForm(int userId)
        {
            _currentUserId = userId;
            _isAdmin = UserManager.IsAdmin(userId);

            if (!_isAdmin)
            {
                MessageBox.Show("У вас нет прав доступа к этой функции!", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            InitializeComponent();

            // Настройка формы
            this.Text = "Просмотр заказов";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 240, 245);

            CreateControls();
            LoadOrders();
        }

        private void CreateControls()
        {
            // Верхняя панель с фильтрами
            filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(52, 73, 94),
                Padding = new Padding(10)
            };

            // Заголовок
            Label lblTitle = new Label
            {
                Text = "УПРАВЛЕНИЕ ЗАКАЗАМИ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                Size = new Size(250, 30)
            };
            filterPanel.Controls.Add(lblTitle);

            // Фильтр по статусу
            Label lblStatus = new Label
            {
                Text = "Статус:",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(280, 20),
                Size = new Size(45, 20)
            };
            filterPanel.Controls.Add(lblStatus);

            cmbStatusFilter = new ComboBox
            {
                Location = new Point(330, 20),
                Size = new Size(120, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            cmbStatusFilter.Items.AddRange(new object[] { "Все", "новый", "оплачен", "отправлен", "доставлен", "отменен" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => LoadOrders();
            filterPanel.Controls.Add(cmbStatusFilter);

            // Фильтр по дате
            Label lblDateFrom = new Label
            {
                Text = "С:",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(470, 20),
                Size = new Size(15, 20)
            };
            filterPanel.Controls.Add(lblDateFrom);

            dtpDateFrom = new DateTimePicker
            {
                Location = new Point(490, 20),
                Size = new Size(100, 23),
                Font = new Font("Segoe UI", 9),
                Value = DateTime.Now.AddMonths(-1)
            };
            dtpDateFrom.ValueChanged += (s, e) => LoadOrders();
            filterPanel.Controls.Add(dtpDateFrom);

            Label lblDateTo = new Label
            {
                Text = "по:",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(600, 20),
                Size = new Size(20, 20)
            };
            filterPanel.Controls.Add(lblDateTo);

            dtpDateTo = new DateTimePicker
            {
                Location = new Point(625, 20),
                Size = new Size(100, 23),
                Font = new Font("Segoe UI", 9),
                Value = DateTime.Now
            };
            dtpDateTo.ValueChanged += (s, e) => LoadOrders();
            filterPanel.Controls.Add(dtpDateTo);

            // Кнопка обновления
            Button btnRefresh = new Button
            {
                Text = "Обновить",
                Location = new Point(740, 18),
                Size = new Size(80, 27),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.Click += (s, e) => LoadOrders();
            filterPanel.Controls.Add(btnRefresh);

            // Статистика
            lblTotalOrders = new Label
            {
                Text = "Заказов: 0",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(840, 20),
                Size = new Size(80, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            filterPanel.Controls.Add(lblTotalOrders);

            lblTotalSum = new Label
            {
                Text = "Сумма: 0 ₽",
                ForeColor = Color.Gold,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(930, 20),
                Size = new Size(100, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            filterPanel.Controls.Add(lblTotalSum);

            // Кнопка закрытия
            Button btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(1040, 18),
                Size = new Size(80, 27),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClose.Click += (s, e) => this.Close();
            filterPanel.Controls.Add(btnClose);

            this.Controls.Add(filterPanel);

            // SplitContainer
            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 300,
                SplitterWidth = 3,
                BackColor = Color.FromArgb(189, 195, 199)
            };

            // ===== ВЕРХНЯЯ ЧАСТЬ - СПИСОК ЗАКАЗОВ =====
            dgvOrders = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                RowTemplate = { Height = 25 }
            };
            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

            // Колонки для заказов
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "№",
                DataPropertyName = "id_заказа",
                Width = 40
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDate",
                HeaderText = "Дата",
                DataPropertyName = "дата_заказа",
                Width = 120
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUser",
                HeaderText = "Покупатель",
                DataPropertyName = "пользователь",
                Width = 150
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "Сумма",
                DataPropertyName = "общая_сумма",
                Width = 80
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Статус",
                DataPropertyName = "статус_заказа",
                Width = 80
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPayment",
                HeaderText = "Оплата",
                DataPropertyName = "способ_оплаты",
                Width = 80
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAddress",
                HeaderText = "Адрес",
                DataPropertyName = "адрес_доставки",
                Width = 150
            });

            splitContainer.Panel1.Controls.Add(dgvOrders);

            // ===== НИЖНЯЯ ЧАСТЬ - ДЕТАЛИ ЗАКАЗА =====
            Panel detailsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(5)
            };

            lblSelectedOrderInfo = new Label
            {
                Text = "Выберите заказ",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                Dock = DockStyle.Top,
                Height = 20,
                ForeColor = Color.Gray
            };
            detailsPanel.Controls.Add(lblSelectedOrderInfo);

            Label lblOrderDetails = new Label
            {
                Text = "СОСТАВ ЗАКАЗА",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 20,
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            detailsPanel.Controls.Add(lblOrderDetails);

            dgvOrderItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                RowTemplate = { Height = 22 }
            };

            // Колонки для товаров
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProduct",
                HeaderText = "Товар",
                DataPropertyName = "название_товара",
                Width = 250
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Кол-во",
                DataPropertyName = "количество",
                Width = 50
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Цена",
                DataPropertyName = "цена_на_момент_покупки",
                Width = 70
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "Сумма",
                DataPropertyName = "сумма_позиции",
                Width = 70
            });

            detailsPanel.Controls.Add(dgvOrderItems);
            splitContainer.Panel2.Controls.Add(detailsPanel);

            this.Controls.Add(splitContainer);
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();

                    string statusFilter = "";
                    if (cmbStatusFilter.SelectedIndex > 0)
                    {
                        statusFilter = $" AND z.статус_заказа = '{cmbStatusFilter.SelectedItem}'";
                    }

                    string query = $@"
                        SELECT 
                            z.id_заказа,
                            z.дата_заказа,
                            z.общая_сумма,
                            z.статус_заказа,
                            z.способ_оплаты,
                            z.адрес_доставки,
                            p.имя + ' ' + p.фамилия + 
                            CASE WHEN p.отчество IS NOT NULL THEN ' ' + p.отчество ELSE '' END as пользователь
                        FROM Заказы z
                        JOIN Пользователи p ON z.id_пользователя = p.id_пользователя
                        WHERE z.дата_заказа BETWEEN @DateFrom AND @DateTo
                        {statusFilter}
                        ORDER BY z.дата_заказа DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DateFrom", dtpDateFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@DateTo", dtpDateTo.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvOrders.DataSource = dt;

                    decimal totalSum = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        totalSum += Convert.ToDecimal(row["общая_сумма"]);
                    }

                    lblTotalOrders.Text = $"Заказов: {dt.Rows.Count}";
                    lblTotalSum.Text = $"Сумма: {totalSum:N0} ₽";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void DgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["colId"].Value);
                string orderDate = dgvOrders.SelectedRows[0].Cells["colDate"].Value.ToString();

                lblSelectedOrderInfo.Text = $"Заказ №{orderId} от {orderDate}";
                LoadOrderItems(orderId);
            }
        }

        private void LoadOrderItems(int orderId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            t.название_товара,
                            pz.количество,
                            pz.цена_на_момент_покупки,
                            pz.сумма_позиции
                        FROM ПозицииЗаказа pz
                        JOIN Товары t ON pz.id_товара = t.id_товара
                        WHERE pz.id_заказа = @OrderId
                        ORDER BY t.название_товара";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvOrderItems.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}