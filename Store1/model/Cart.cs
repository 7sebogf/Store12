using Store1.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store1
{
    public class CartItem
    {
        public int CartItemId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime? AddedDate { get; set; }
        public string CartStatus { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductUnit { get; set; }
        public string ProductImage { get; set; }
        public decimal TotalPrice => ProductPrice * Quantity;
    }
    public class CartManager
    {
        private int _userId;

        public CartManager(int userId)
        {
            _userId = userId;
        }

        // Получить все товары в корзине пользователя
        public List<CartItem> GetCartItems()
        {
            var items = new List<CartItem>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                SELECT k.*, t.название_товара, t.текущая_цена, t.единица_измерения, t.путь_к_изображению
                FROM Корзина k
                JOIN Товары t ON k.id_товара = t.id_товара
                WHERE k.id_пользователя = @UserId AND k.статус_корзины = 'активна'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", _userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new CartItem
                            {
                                CartItemId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                ProductId = reader.GetInt32(2),
                                Quantity = reader.GetInt32(3),
                                AddedDate = reader.IsDBNull(4) ? null : (DateTime?)reader.GetDateTime(4),
                                CartStatus = reader.GetString(5),
                                ProductName = reader.GetString(6),
                                ProductPrice = reader.GetDecimal(7),
                                ProductUnit = reader.GetString(8),
                                ProductImage = reader.IsDBNull(9) ? null : reader.GetString(9)
                            });
                        }
                    }
                }
            }

            return items;
        }

        // Добавить товар в корзину
        public bool AddToCart(int productId, int quantity = 1)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // Проверяем, есть ли уже такой товар в корзине
                string checkQuery = "SELECT id_элемента_корзины, количество FROM Корзина WHERE id_пользователя = @UserId AND id_товара = @ProductId AND статус_корзины = 'активна'";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserId", _userId);
                    checkCmd.Parameters.AddWithValue("@ProductId", productId);

                    object result = checkCmd.ExecuteScalar();

                    if (result != null) // Товар уже есть в корзине
                    {
                        // Обновляем количество
                        string updateQuery = "UPDATE Корзина SET количество = количество + @Quantity WHERE id_пользователя = @UserId AND id_товара = @ProductId AND статус_корзины = 'активна'";
                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@Quantity", quantity);
                            updateCmd.Parameters.AddWithValue("@UserId", _userId);
                            updateCmd.Parameters.AddWithValue("@ProductId", productId);
                            return updateCmd.ExecuteNonQuery() > 0;
                        }
                    }
                    else
                    {
                        // Добавляем новый товар
                        string insertQuery = "INSERT INTO Корзина (id_пользователя, id_товара, количество, дата_добавления, статус_корзины) VALUES (@UserId, @ProductId, @Quantity, GETDATE(), 'активна')";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@UserId", _userId);
                            insertCmd.Parameters.AddWithValue("@ProductId", productId);
                            insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                            return insertCmd.ExecuteNonQuery() > 0;
                        }
                    }
                }
            }
        }

        // Обновить количество товара
        public bool UpdateQuantity(int cartItemId, int quantity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Корзина SET количество = @Quantity WHERE id_элемента_корзины = @CartItemId AND id_пользователя = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@CartItemId", cartItemId);
                    cmd.Parameters.AddWithValue("@UserId", _userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Удалить товар из корзины
        public bool RemoveFromCart(int cartItemId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Корзина WHERE id_элемента_корзины = @CartItemId AND id_пользователя = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CartItemId", cartItemId);
                    cmd.Parameters.AddWithValue("@UserId", _userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Очистить корзину
        public bool ClearCart()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Корзина WHERE id_пользователя = @UserId AND статус_корзины = 'активна'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", _userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Получить общую сумму корзины
        public decimal GetCartTotal()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                SELECT SUM(k.количество * t.текущая_цена)
                FROM Корзина k
                JOIN Товары t ON k.id_товара = t.id_товара
                WHERE k.id_пользователя = @UserId AND k.статус_корзины = 'активна'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", _userId);
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }

        // Получить количество товаров в корзине
        public int GetCartItemsCount()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT SUM(количество) FROM Корзина WHERE id_пользователя = @UserId AND статус_корзины = 'активна'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", _userId);
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToInt32(result);
                }
            }
        }
    }
}


