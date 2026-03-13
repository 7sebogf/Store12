using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Store1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            // Подписываемся на события для визуальной обратной связи
            this.textBox3.TextChanged += TextBox3_TextChanged;
            this.textBox4.TextChanged += TextBox4_TextChanged;
        }

        private bool IsUserAlreadyExists(string login)
        {
            foreach (DataRow row in Class1.userSet.Tables[0].Rows)
            {
                if (row["логин"].ToString().Equals(login, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsEmailExists(string email)
        {
            foreach (DataRow row in Class1.userSet.Tables[0].Rows)
            {
                if (row["email"].ToString().Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsPhoneExists(string phone)
        {
            foreach (DataRow row in Class1.userSet.Tables[0].Rows)
            {
                if (row["телефон"].ToString() == phone)
                {
                    return true;
                }
            }
            return false;
        }

        private bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private bool ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            return digitsOnly.Length >= 10 && digitsOnly.Length <= 15;
        }

        private bool ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 6)
                return false;

            if (!password.Any(char.IsDigit))
                return false;

            if (!password.Any(char.IsLetter))
                return false;

            return true;
        }

        private void ResetFieldColors()
        {
            textBox1.BackColor = Color.White;
            textBox2.BackColor = Color.White;
            textBox3.BackColor = Color.White;
            textBox4.BackColor = Color.White;
            textBox5.BackColor = Color.White;
            textBox6.BackColor = Color.White;
            textBox7.BackColor = Color.White;
            textBox8.BackColor = Color.White;
        }

      
        

        // Метод для сохранения данных
        private void SaveData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Class1.connectionString))
                {
                    connection.Open();

                    // Создаем новый адаптер с этим подключением
                    string selectQuery = "SELECT * FROM Пользователи";
                    SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection);
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    // Обновляем данные
                    adapter.Update(Class1.userSet);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения: {ex.Message}");
            }
        }

        // Метод для получения ID нового пользователя
        private int GetNewUserId(string login)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Class1.connectionString))
                {
                    connection.Open();
                    string query = "SELECT id_пользователя FROM Пользователи WHERE логин = @login";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@login", login);

                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                    return -1;
                }
            }
            catch
            {
                return -1;
            }
        }

        // Метод для назначения роли "Пользователь"
        private void AssignUserRole(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Class1.connectionString))
                {
                    connection.Open();

                    // 1. Проверяем, существует ли роль "Пользователь"
                    string checkRoleQuery = "SELECT id_роли FROM Роли WHERE название_роли = N'Пользователь'";
                    SqlCommand checkCommand = new SqlCommand(checkRoleQuery, connection);
                    object roleId = checkCommand.ExecuteScalar();

                    if (roleId == null || roleId == DBNull.Value)
                    {
                        // Если роли нет, создаем ее
                        string createRoleQuery = @"INSERT INTO Роли (название_роли, статус_роли, дата_создания) 
                                                  VALUES (N'Пользователь', N'активна', GETDATE()); 
                                                  SELECT SCOPE_IDENTITY();";
                        SqlCommand createCommand = new SqlCommand(createRoleQuery, connection);
                        roleId = createCommand.ExecuteScalar();
                    }

                    // 2. Проверяем, не назначена ли уже эта роль
                    string checkExistingQuery = @"SELECT COUNT(*) FROM ПользователиРоли 
                                                 WHERE id_пользователя = @userId AND id_роли = @roleId";
                    SqlCommand checkExistingCommand = new SqlCommand(checkExistingQuery, connection);
                    checkExistingCommand.Parameters.AddWithValue("@userId", userId);
                    checkExistingCommand.Parameters.AddWithValue("@roleId", roleId);
                    int count = Convert.ToInt32(checkExistingCommand.ExecuteScalar());

                    if (count == 0)
                    {
                        // 3. Назначаем роль пользователю
                        string assignRoleQuery = @"INSERT INTO ПользователиРоли (id_пользователя, id_роли, дата_назначения) 
                                                  VALUES (@userId, @roleId, GETDATE())";
                        SqlCommand assignCommand = new SqlCommand(assignRoleQuery, connection);
                        assignCommand.Parameters.AddWithValue("@userId", userId);
                        assignCommand.Parameters.AddWithValue("@roleId", roleId);
                        assignCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при назначении роли: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker1.MinDate = DateTime.Now.AddYears(-100);
            dateTimePicker1.MaxDate = DateTime.Now;
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            // Обработчик события для отчества
        }

        private void TextBox3_TextChanged(object sender, EventArgs e)
        {
            // Визуальная индикация сложности пароля
            if (ValidatePassword(textBox3.Text))
            {
                textBox3.BackColor = Color.LightGreen;
            }
            else
            {
                textBox3.BackColor = Color.White;
            }
        }

        private void TextBox4_TextChanged(object sender, EventArgs e)
        {
            // Визуальная индикация совпадения паролей
            if (textBox3.Text == textBox4.Text && !string.IsNullOrWhiteSpace(textBox4.Text))
            {
                textBox4.BackColor = Color.LightGreen;
            }
            else
            {
                textBox4.BackColor = Color.White;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                // Сначала проверяем все поля
                if (!ValidateAllFields())
                {
                    return; // Если есть ошибки, прерываем выполнение
                }

                try
                {
                    // Создание новой строки
                    DataRow newRow = Class1.userSet.Tables[0].NewRow();
                    newRow["логин"] = textBox2.Text.Trim();
                    newRow["имя"] = textBox1.Text.Trim();
                    newRow["фамилия"] = textBox5.Text.Trim();
                    newRow["отчество"] = string.IsNullOrWhiteSpace(textBox6.Text) ? DBNull.Value : (object)textBox6.Text.Trim();
                    newRow["пароль"] = textBox3.Text;
                    newRow["email"] = textBox7.Text.Trim().ToLower();
                    newRow["телефон"] = textBox8.Text.Trim();
                    newRow["статус_пользователя"] = "активен";
                    newRow["дата_регистрации"] = dateTimePicker1.Value;

                    // Пол пользователя
                    if (radioButton1.Checked == true)
                    {
                        newRow["пол"] = "М";
                    }
                    else
                    {
                        newRow["пол"] = "Ж";
                    }

                    // Добавляем строку в DataSet
                    Class1.userSet.Tables[0].Rows.Add(newRow);

                    // Сохраняем данные
                    SaveData();

                    // Получаем ID только что созданного пользователя
                    int newUserId = GetNewUserId(textBox2.Text);

                    if (newUserId > 0)
                    {
                        // Назначаем роль "Пользователь"
                        AssignUserRole(newUserId);

                        MessageBox.Show("Регистрация успешно завершена!",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Закрываем форму регистрации после успеха
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Пользователь добавлен, но возникла ошибка при назначении роли!",
                            "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Вспомогательный метод для валидации всех полей
        private bool ValidateAllFields()
        {
            // Сбрасываем цвета полей
            ResetFieldColors();

            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox8.Text))
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text)) textBox1.BackColor = Color.LightCoral;
                if (string.IsNullOrWhiteSpace(textBox2.Text)) textBox2.BackColor = Color.LightCoral;
                if (string.IsNullOrWhiteSpace(textBox3.Text)) textBox3.BackColor = Color.LightCoral;
                if (string.IsNullOrWhiteSpace(textBox4.Text)) textBox4.BackColor = Color.LightCoral;
                if (string.IsNullOrWhiteSpace(textBox5.Text)) textBox5.BackColor = Color.LightCoral;
                if (string.IsNullOrWhiteSpace(textBox7.Text)) textBox7.BackColor = Color.LightCoral;
                if (string.IsNullOrWhiteSpace(textBox8.Text)) textBox8.BackColor = Color.LightCoral;

                MessageBox.Show("Заполните все обязательные поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Валидация имени
            if (textBox1.Text.Length < 2)
            {
                textBox1.BackColor = Color.LightCoral;
                MessageBox.Show("Имя должно содержать минимум 2 символа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            // Валидация логина
            if (textBox2.Text.Length < 3)
            {
                textBox2.BackColor = Color.LightCoral;
                MessageBox.Show("Логин должен содержать минимум 3 символа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (IsUserAlreadyExists(textBox2.Text))
            {
                textBox2.BackColor = Color.LightCoral;
                MessageBox.Show("Такой логин уже существует!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            // Валидация пароля
            if (!ValidatePassword(textBox3.Text))
            {
                textBox3.BackColor = Color.LightCoral;
                MessageBox.Show("Пароль должен быть минимум 6 символов и содержать буквы и цифры!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            // Проверка совпадения паролей
            if (textBox4.Text != textBox3.Text)
            {
                textBox3.BackColor = Color.LightCoral;
                textBox4.BackColor = Color.LightCoral;
                MessageBox.Show("Пароли не совпадают!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }

            // Валидация email
            if (!ValidateEmail(textBox7.Text))
            {
                textBox7.BackColor = Color.LightCoral;
                MessageBox.Show("Введите корректный email (пример: name@domain.com)!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox7.Focus();
                return false;
            }

            if (IsEmailExists(textBox7.Text))
            {
                textBox7.BackColor = Color.LightCoral;
                MessageBox.Show("Такой email уже зарегистрирован!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox7.Focus();
                return false;
            }

            // Валидация телефона
            if (!ValidatePhone(textBox8.Text))
            {
                textBox8.BackColor = Color.LightCoral;
                MessageBox.Show("Введите корректный номер телефона (10-15 цифр)!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox8.Focus();
                return false;
            }

            if (IsPhoneExists(textBox8.Text))
            {
                textBox8.BackColor = Color.LightCoral;
                MessageBox.Show("Такой телефон уже зарегистрирован!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox8.Focus();
                return false;
            }

            // Проверка пола
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Выберите пол!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Проверка даты
            if (dateTimePicker1.Value > DateTime.Now)
            {
                MessageBox.Show("Дата рождения не может быть в будущем!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dateTimePicker1.Value < DateTime.Now.AddYears(-100))
            {
                MessageBox.Show("Возраст не может быть больше 100 лет!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }
