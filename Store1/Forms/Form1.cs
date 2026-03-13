using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Store1.model; // Добавьте это пространство имен для CatalogForm

namespace Store1
{
    public partial class Form1 : Form
    {
        // Сохраняем connection string как поле класса для повторного использования
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ВсеДляШитья;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();

            // Загружаем данные при инициализации (как в вашем коде)
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        string selectQuery = "SELECT * FROM Пользователи";
                        Class1.sqlDataAdapter = new SqlDataAdapter(selectQuery, sqlConnection);
                        Class1.userSet = new DataSet(); // Убедимся, что DataSet инициализирован
                        Class1.sqlDataAdapter.Fill(Class1.userSet);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите логин и пароль!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool flag = false;
            int userId = -1;
            string userName = "";

            foreach (DataRow row in Class1.userSet.Tables[0].Rows)
            {
                if (row["логин"].ToString() == textBox1.Text && row["пароль"].ToString() == textBox2.Text)
                {
                    userId = Convert.ToInt32(row["id_пользователя"]);
                    userName = row["имя"].ToString();

                    MessageBox.Show($"Добро пожаловать, {userName}!",
                        "Авторизация пройдена", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    flag = true;
                    break;
                }
            }

            if (!flag)
            {
                MessageBox.Show("Неверный логин или пароль!", "Авторизация не пройдена",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Открываем каталог
            if (userId > 0)
            {
                this.Hide(); // Скрываем форму авторизации

                // Создаем и показываем форму каталога
                CatalogForm catalogForm = new CatalogForm(userId);

                // Когда закроют каталог - показываем авторизацию снова
                catalogForm.FormClosed += (s, args) =>
                {
                    this.Show();
                    textBox1.Clear();
                    textBox2.Clear();
                };

                catalogForm.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 reg = new Form2();
            reg.ShowDialog();

            // После закрытия формы регистрации обновляем данные пользователей
            RefreshUserData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Можно установить фокус на поле логина при загрузке формы
            textBox1.Focus();
        }

        // Метод для обновления данных пользователей после регистрации
        private void RefreshUserData()
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        string selectQuery = "SELECT * FROM Пользователи";
                        Class1.sqlDataAdapter = new SqlDataAdapter(selectQuery, sqlConnection);
                        Class1.userSet.Clear(); // Очищаем старые данные
                        Class1.sqlDataAdapter.Fill(Class1.userSet);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Если пользователь пытается закрыть главную форму
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("Закрыть приложение?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true; // Отменяем закрытие
                }
            }
        }
    }
}