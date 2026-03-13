using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Store1.model
{
    public partial class AdminProductForm : Form
    {
        private int _productId;
        private bool _isAdmin;

        // Константы для валидации (в соответствии с БД)
        private const int MAX_NAME_LENGTH = 200;      // название_товара nvarchar(200)
        private const int MAX_ARTICLE_LENGTH = 50;    // артикул nvarchar(50)
        private const int MAX_UNIT_LENGTH = 20;       // единица_измерения nvarchar(20)
        private const int MAX_DESCRIPTION_LENGTH = 1000; // описание nvarchar(max) но ограничим
        private const int MAX_IMAGE_PATH_LENGTH = 500;   // путь_к_изображению nvarchar(500)
        private const int MIN_PRICE = 0;
        private const int MAX_PRICE = 9999999;
        private const int MAX_DISCOUNT = 100;
        private const int MAX_WEIGHT = 1000000;

        public AdminProductForm(int userId, int productId = 0)
        {
            _productId = productId;
            _isAdmin = UserManager.IsAdmin(userId);

            if (!_isAdmin)
            {
                MessageBox.Show("У вас нет прав доступа к этой функции!", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            InitializeComponent();

            // Настраиваем заголовок
            if (_productId > 0)
            {
                this.Text = "Редактирование товара";
                lblTitle.Text = "РЕДАКТИРОВАНИЕ ТОВАРА";
            }
            else
            {
                this.Text = "Добавление нового товара";
                lblTitle.Text = "ДОБАВЛЕНИЕ НОВОГО ТОВАРА";
            }

            // Создаем элементы управления программно
            CreateControls();

            LoadCategories();

            if (_productId > 0)
            {
                LoadProductData();
            }

            // Подключаем события
            this.btnSave.Click += BtnSave_Click;
            this.btnCancel.Click += (s, e) => this.Close();

            // Подключаем события для валидации
            this.txtName.TextChanged += TxtName_TextChanged;
            this.txtArticle.TextChanged += TxtArticle_TextChanged;
            this.txtCurrentPrice.TextChanged += TxtCurrentPrice_TextChanged;
            this.txtOldPrice.TextChanged += TxtOldPrice_TextChanged;
            this.txtDiscount.TextChanged += TxtDiscount_TextChanged;
            this.txtWeight.TextChanged += TxtWeight_TextChanged;
            this.txtUnit.TextChanged += TxtUnit_TextChanged;
        }

        private void CreateControls()
        {
            // Очищаем панель
            panel.Controls.Clear();

            int y = 10;
            int labelWidth = 150;
            int fieldWidth = 350;

            // Название товара
            CreateField("Название товара:*", ref txtName, ref y, labelWidth, fieldWidth);
            AddHint($"макс. {MAX_NAME_LENGTH} симв.", fieldWidth, y - 25);

            // Описание
            CreateLabel("Описание:", y, labelWidth);
            txtDescription = new TextBox
            {
                Location = new Point(labelWidth + 10, y),
                Size = new Size(fieldWidth, 60),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = MAX_DESCRIPTION_LENGTH
            };
            panel.Controls.Add(txtDescription);
            AddHint($"макс. {MAX_DESCRIPTION_LENGTH} симв.", fieldWidth, y);
            y += 70;

            // Категория
            CreateLabel("Категория:*", y, labelWidth);
            cmbCategory = new ComboBox
            {
                Location = new Point(labelWidth + 10, y),
                Size = new Size(fieldWidth, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            panel.Controls.Add(cmbCategory);
            y += 35;

            // Артикул
            CreateField("Артикул:*", ref txtArticle, ref y, labelWidth, fieldWidth);
            AddHint($"макс. {MAX_ARTICLE_LENGTH} симв.", fieldWidth, y - 25);

            // Текущая цена
            CreateField("Текущая цена:*", ref txtCurrentPrice, ref y, labelWidth, fieldWidth);
            AddHint("только цифры", fieldWidth, y - 25);

            // Есть ли скидка
            chkHasDiscount = new CheckBox
            {
                Text = "Есть скидка",
                Location = new Point(labelWidth + 10, y),
                Size = new Size(150, 25)
            };
            chkHasDiscount.CheckedChanged += (s, e) =>
            {
                if (txtOldPrice != null && txtDiscount != null)
                {
                    txtOldPrice.Enabled = chkHasDiscount.Checked;
                    txtDiscount.Enabled = chkHasDiscount.Checked;
                }
            };
            panel.Controls.Add(chkHasDiscount);
            y += 30;

            // Старая цена
            CreateLabel("Старая цена:", y, labelWidth);
            txtOldPrice = new TextBox
            {
                Location = new Point(labelWidth + 10, y),
                Size = new Size(fieldWidth, 25),
                Enabled = false
            };
            txtOldPrice.KeyPress += OnKeyPressDigitsOnly;
            panel.Controls.Add(txtOldPrice);
            y += 35;

            // Процент скидки
            CreateLabel("Процент скидки:", y, labelWidth);
            txtDiscount = new TextBox
            {
                Location = new Point(labelWidth + 10, y),
                Size = new Size(fieldWidth, 25),
                Enabled = false
            };
            txtDiscount.KeyPress += OnKeyPressDigitsOnly;
            panel.Controls.Add(txtDiscount);
            y += 35;

            // Единица измерения
            CreateField("Единица измерения:*", ref txtUnit, ref y, labelWidth, fieldWidth);
            AddHint($"макс. {MAX_UNIT_LENGTH} симв.", fieldWidth, y - 25);

            // Вес (грамм)
            CreateField("Вес (грамм):", ref txtWeight, ref y, labelWidth, fieldWidth);
            AddHint("только цифры", fieldWidth, y - 25);

            // Путь к изображению
            CreateField("Путь к изображению:", ref txtImagePath, ref y, labelWidth, fieldWidth);
            AddHint($"макс. {MAX_IMAGE_PATH_LENGTH} симв.", fieldWidth, y - 25);

            // Статус товара
            CreateLabel("Статус:*", y, labelWidth);
            cmbStatus = new ComboBox
            {
                Location = new Point(labelWidth + 10, y),
                Size = new Size(fieldWidth, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "в_наличии", "нет_в_наличии", "под_заказ", "снят_с_продажи" });
            cmbStatus.SelectedIndex = 0;
            panel.Controls.Add(cmbStatus);
            y += 35;

            // Минимальный остаток
            CreateField("Минимальный остаток:", ref txtMinStock, ref y, labelWidth, fieldWidth);
            AddHint("только цифры", fieldWidth, y - 25);
        }

        private void AddHint(string text, int fieldWidth, int y)
        {
            Label hint = new Label
            {
                Text = text,
                Location = new Point(160 + fieldWidth, y + 3),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            panel.Controls.Add(hint);
        }

        private void CreateLabel(string text, int y, int labelWidth)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(10, y + 3),
                Size = new Size(labelWidth, 20),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            panel.Controls.Add(lbl);
        }

        private void CreateField(string labelText, ref TextBox textBox, ref int y, int labelWidth, int fieldWidth)
        {
            CreateLabel(labelText, y, labelWidth);

            textBox = new TextBox
            {
                Location = new Point(labelWidth + 10, y),
                Size = new Size(fieldWidth, 25)
            };
            panel.Controls.Add(textBox);

            y += 35;
        }

        private void OnKeyPressDigitsOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Валидация полей в реальном времени
        private void TxtName_TextChanged(object sender, EventArgs e)
        {
            if (txtName.Text.Length > MAX_NAME_LENGTH)
            {
                txtName.Text = txtName.Text.Substring(0, MAX_NAME_LENGTH);
                txtName.SelectionStart = txtName.Text.Length;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
                txtName.BackColor = Color.LightCoral;
            else if (txtName.Text.Length < 2)
                txtName.BackColor = Color.LightYellow;
            else
                txtName.BackColor = Color.White;
        }

        private void TxtArticle_TextChanged(object sender, EventArgs e)
        {
            if (txtArticle.Text.Length > MAX_ARTICLE_LENGTH)
            {
                txtArticle.Text = txtArticle.Text.Substring(0, MAX_ARTICLE_LENGTH);
                txtArticle.SelectionStart = txtArticle.Text.Length;
            }

            if (string.IsNullOrWhiteSpace(txtArticle.Text))
                txtArticle.BackColor = Color.LightCoral;
            else
                txtArticle.BackColor = Color.White;
        }

        private void TxtCurrentPrice_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPrice.Text))
            {
                txtCurrentPrice.BackColor = Color.LightCoral;
                return;
            }

            if (decimal.TryParse(txtCurrentPrice.Text, out decimal price))
            {
                if (price < MIN_PRICE || price > MAX_PRICE)
                    txtCurrentPrice.BackColor = Color.LightYellow;
                else
                    txtCurrentPrice.BackColor = Color.White;
            }
            else
            {
                txtCurrentPrice.BackColor = Color.LightCoral;
            }
        }

        private void TxtOldPrice_TextChanged(object sender, EventArgs e)
        {
            if (!chkHasDiscount.Checked || string.IsNullOrWhiteSpace(txtOldPrice.Text))
            {
                txtOldPrice.BackColor = Color.White;
                return;
            }

            if (decimal.TryParse(txtOldPrice.Text, out decimal price))
            {
                if (price < MIN_PRICE || price > MAX_PRICE)
                    txtOldPrice.BackColor = Color.LightYellow;
                else
                    txtOldPrice.BackColor = Color.White;
            }
            else
            {
                txtOldPrice.BackColor = Color.LightCoral;
            }
        }

        private void TxtDiscount_TextChanged(object sender, EventArgs e)
        {
            if (!chkHasDiscount.Checked || string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                txtDiscount.BackColor = Color.White;
                return;
            }

            if (int.TryParse(txtDiscount.Text, out int discount))
            {
                if (discount < 0 || discount > MAX_DISCOUNT)
                    txtDiscount.BackColor = Color.LightYellow;
                else
                    txtDiscount.BackColor = Color.White;
            }
            else
            {
                txtDiscount.BackColor = Color.LightCoral;
            }
        }

        private void TxtWeight_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWeight.Text))
            {
                txtWeight.BackColor = Color.White;
                return;
            }

            if (int.TryParse(txtWeight.Text, out int weight))
            {
                if (weight < 0 || weight > MAX_WEIGHT)
                    txtWeight.BackColor = Color.LightYellow;
                else
                    txtWeight.BackColor = Color.White;
            }
            else
            {
                txtWeight.BackColor = Color.LightCoral;
            }
        }

        private void TxtUnit_TextChanged(object sender, EventArgs e)
        {
            if (txtUnit.Text.Length > MAX_UNIT_LENGTH)
            {
                txtUnit.Text = txtUnit.Text.Substring(0, MAX_UNIT_LENGTH);
                txtUnit.SelectionStart = txtUnit.Text.Length;
            }

            if (string.IsNullOrWhiteSpace(txtUnit.Text))
                txtUnit.BackColor = Color.LightCoral;
            else
                txtUnit.BackColor = Color.White;
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();
                    string query = "SELECT id_категории, название_категории FROM КатегорииТоваров WHERE статус_категории = 'активна'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                cmbCategory.Items.Add(new CategoryItem { Id = id, Name = name });
                            }
                        }
                    }
                }

                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
                if (cmbCategory.Items.Count > 0)
                    cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void LoadProductData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Товары WHERE id_товара = @ProductId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", _productId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtName.Text = reader["название_товара"].ToString();
                                txtDescription.Text = reader["описание"].ToString();

                                int categoryId = Convert.ToInt32(reader["id_категории"]);
                                for (int i = 0; i < cmbCategory.Items.Count; i++)
                                {
                                    var item = (CategoryItem)cmbCategory.Items[i];
                                    if (item.Id == categoryId)
                                    {
                                        cmbCategory.SelectedIndex = i;
                                        break;
                                    }
                                }

                                txtCurrentPrice.Text = reader["текущая_цена"].ToString();
                                txtArticle.Text = reader["артикул"].ToString();
                                txtUnit.Text = reader["единица_измерения"].ToString();

                                if (reader["вес_грамм"] != DBNull.Value)
                                    txtWeight.Text = reader["вес_грамм"].ToString();

                                if (reader["путь_к_изображению"] != DBNull.Value)
                                    txtImagePath.Text = reader["путь_к_изображению"].ToString();

                                if (reader["старая_цена"] != DBNull.Value)
                                {
                                    chkHasDiscount.Checked = true;
                                    txtOldPrice.Text = reader["старая_цена"].ToString();
                                    txtDiscount.Text = reader["процент_скидки"].ToString();
                                }

                                string status = reader["статус_товара"].ToString();
                                for (int i = 0; i < cmbStatus.Items.Count; i++)
                                {
                                    if (cmbStatus.Items[i].ToString() == status)
                                    {
                                        cmbStatus.SelectedIndex = i;
                                        break;
                                    }
                                }

                                if (reader["минимальный_остаток"] != DBNull.Value)
                                    txtMinStock.Text = reader["минимальный_остаток"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private bool ValidateAllFields()
        {
            // Проверка названия
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (txtName.Text.Length > MAX_NAME_LENGTH)
            {
                MessageBox.Show($"Название товара не может быть длиннее {MAX_NAME_LENGTH} символов!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Проверка категории
            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Проверка артикула
            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtArticle.Focus();
                return false;
            }

            if (txtArticle.Text.Length > MAX_ARTICLE_LENGTH)
            {
                MessageBox.Show($"Артикул не может быть длиннее {MAX_ARTICLE_LENGTH} символов!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtArticle.Focus();
                return false;
            }

            // Проверка цены
            if (string.IsNullOrWhiteSpace(txtCurrentPrice.Text))
            {
                MessageBox.Show("Введите цену!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrentPrice.Focus();
                return false;
            }

            if (!decimal.TryParse(txtCurrentPrice.Text, out decimal currentPrice))
            {
                MessageBox.Show("Некорректный формат цены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrentPrice.Focus();
                return false;
            }

            // Проверка единицы измерения
            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Введите единицу измерения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnit.Focus();
                return false;
            }

            if (txtUnit.Text.Length > MAX_UNIT_LENGTH)
            {
                MessageBox.Show($"Единица измерения не может быть длиннее {MAX_UNIT_LENGTH} символов!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnit.Focus();
                return false;
            }

            // Проверка скидки
            if (chkHasDiscount.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtOldPrice.Text))
                {
                    MessageBox.Show("Введите старую цену!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOldPrice.Focus();
                    return false;
                }

                if (!decimal.TryParse(txtOldPrice.Text, out decimal oldPrice))
                {
                    MessageBox.Show("Некорректный формат старой цены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOldPrice.Focus();
                    return false;
                }

                if (oldPrice <= currentPrice)
                {
                    MessageBox.Show("Старая цена должна быть больше текущей!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOldPrice.Focus();
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(txtDiscount.Text) && !int.TryParse(txtDiscount.Text, out _))
                {
                    MessageBox.Show("Некорректный формат скидки!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiscount.Focus();
                    return false;
                }
            }

            return true;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateAllFields())
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();

                    if (_productId == 0)
                    {
                        string query = @"
                            INSERT INTO Товары (
                                название_товара, описание, id_категории, текущая_цена,
                                старая_цена, процент_скидки, артикул, единица_измерения,
                                вес_грамм, путь_к_изображению, статус_товара, минимальный_остаток,
                                дата_добавления
                            ) VALUES (
                                @Name, @Description, @CategoryId, @CurrentPrice,
                                @OldPrice, @Discount, @Article, @Unit,
                                @Weight, @ImagePath, @Status, @MinStock,
                                GETDATE()
                            )";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            AddParameters(cmd);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Товар успешно добавлен!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        string query = @"
                            UPDATE Товары SET
                                название_товара = @Name,
                                описание = @Description,
                                id_категории = @CategoryId,
                                текущая_цена = @CurrentPrice,
                                старая_цена = @OldPrice,
                                процент_скидки = @Discount,
                                артикул = @Article,
                                единица_измерения = @Unit,
                                вес_грамм = @Weight,
                                путь_к_изображению = @ImagePath,
                                статус_товара = @Status,
                                минимальный_остаток = @MinStock
                            WHERE id_товара = @ProductId";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            AddParameters(cmd);
                            cmd.Parameters.AddWithValue("@ProductId", _productId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Товар успешно обновлен!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("String or binary data would be truncated"))
                {
                    MessageBox.Show("Ошибка: превышена допустимая длина одного из полей. Проверьте введенные данные.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddParameters(SqlCommand cmd)
        {
            var category = (CategoryItem)cmbCategory.SelectedItem;

            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());
            cmd.Parameters.AddWithValue("@CategoryId", category.Id);
            cmd.Parameters.AddWithValue("@CurrentPrice", decimal.Parse(txtCurrentPrice.Text));

            if (chkHasDiscount.Checked && !string.IsNullOrWhiteSpace(txtOldPrice.Text))
            {
                cmd.Parameters.AddWithValue("@OldPrice", decimal.Parse(txtOldPrice.Text));
                cmd.Parameters.AddWithValue("@Discount", string.IsNullOrWhiteSpace(txtDiscount.Text) ? 0 : int.Parse(txtDiscount.Text));
            }
            else
            {
                cmd.Parameters.AddWithValue("@OldPrice", DBNull.Value);
                cmd.Parameters.AddWithValue("@Discount", 0);
            }

            cmd.Parameters.AddWithValue("@Article", txtArticle.Text.Trim());
            cmd.Parameters.AddWithValue("@Unit", txtUnit.Text.Trim());

            if (!string.IsNullOrWhiteSpace(txtWeight.Text) && int.TryParse(txtWeight.Text, out int weight))
                cmd.Parameters.AddWithValue("@Weight", weight);
            else
                cmd.Parameters.AddWithValue("@Weight", DBNull.Value);

            cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrWhiteSpace(txtImagePath.Text) ? DBNull.Value : (object)txtImagePath.Text);
            cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());

            if (!string.IsNullOrWhiteSpace(txtMinStock.Text) && int.TryParse(txtMinStock.Text, out int minStock))
                cmd.Parameters.AddWithValue("@MinStock", minStock);
            else
                cmd.Parameters.AddWithValue("@MinStock", 5);
        }

        // Вспомогательный класс для категорий
        private class CategoryItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}