using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Store1.model
{
    public partial class CartForm : Form
    {
        private CartManager _cartManager;
        private List<CartItem> _cartItems;
        private int _userId;

        public CartForm(int userId)
        {
            InitializeComponent();

            _userId = userId;
            _cartManager = new CartManager(userId);

            // Подключаем обработчики событий
            this.btnRemove.Click += BtnRemove_Click;
            this.btnOrder.Click += BtnOrder_Click;
            this.btnClear.Click += BtnClear_Click;
            this.button1.Click += button1_Click; // Добавьте эту строку

            LoadCart();
        }

        private void LoadCart()
        {
            try
            {
                _cartItems = _cartManager.GetCartItems();

                // Настраиваем колонки DataGridView
                dgvCart.AutoGenerateColumns = false;
                dgvCart.Columns.Clear();

                // Добавляем колонки
                dgvCart.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ProductName",
                    HeaderText = "Товар",
                    DataPropertyName = "ProductName",
                    Width = 300
                });

                dgvCart.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Price",
                    HeaderText = "Цена",
                    DataPropertyName = "ProductPrice",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
                });

                dgvCart.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Quantity",
                    HeaderText = "Количество",
                    DataPropertyName = "Quantity",
                    Width = 100
                });

                dgvCart.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Total",
                    HeaderText = "Сумма",
                    DataPropertyName = "TotalPrice",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
                });

                dgvCart.DataSource = _cartItems;
                UpdateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки корзины: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTotal()
        {
            try
            {
                decimal total = _cartManager.GetCartTotal();
                lblTotal.Text = $"Итого: {total:C2}";
            }
            catch
            {
                lblTotal.Text = "Итого: 0 руб.";
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                var item = (CartItem)dgvCart.SelectedRows[0].DataBoundItem;

                var result = MessageBox.Show($"Удалить товар \"{item.ProductName}\" из корзины?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (_cartManager.RemoveFromCart(item.CartItemId))
                        {
                            LoadCart();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина уже пуста", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Очистить корзину?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_cartManager.ClearCart())
                    {
                        LoadCart();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при очистке: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnOrder_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Открываем форму оформления заказа
            OrderForm orderForm = new OrderForm(_userId, _cartItems, _cartManager.GetCartTotal());

            // Если заказ подтвержден, закрываем корзину и возвращаемся в каталог
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Заказ успешно оформлен! Корзина очищена.",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Закрываем корзину
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}