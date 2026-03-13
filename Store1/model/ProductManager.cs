using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store1.model
{
    public class ProductManager
    {
        // Получить все товары
        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Товары WHERE статус_товара = 'в_наличии' ORDER BY дата_добавления DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(MapToProduct(reader));
                        }
                    }
                }
            }

            return products;
        }

        // Получить товары по категории
        public List<Product> GetProductsByCategory(int categoryId)
        {
            var products = new List<Product>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Товары WHERE id_категории = @CategoryId AND статус_товара = 'в_наличии'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(MapToProduct(reader));
                        }
                    }
                }
            }

            return products;
        }

        // Получить товар по ID
        public Product GetProductById(int productId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Товары WHERE id_товара = @ProductId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductId", productId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToProduct(reader);
                        }
                    }
                }
            }

            return null;
        }

        // Поиск товаров
        public List<Product> SearchProducts(string searchTerm)
        {
            var products = new List<Product>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT * FROM Товары 
                            WHERE (название_товара LIKE @Search OR описание LIKE @Search OR артикул LIKE @Search)
                            AND статус_товара = 'в_наличии'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(MapToProduct(reader));
                        }
                    }
                }
            }

            return products;
        }

        // Маппинг данных из БД в объект Product
        private Product MapToProduct(SqlDataReader reader)
        {
            return new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("id_товара")),
                Name = reader.GetString(reader.GetOrdinal("название_товара")),
                Description = reader.IsDBNull(reader.GetOrdinal("описание")) ? null : reader.GetString(reader.GetOrdinal("описание")),
                CategoryId = reader.IsDBNull(reader.GetOrdinal("id_категории")) ? null : (int?)reader.GetInt32(reader.GetOrdinal("id_категории")),
                CurrentPrice = reader.GetDecimal(reader.GetOrdinal("текущая_цена")),
                OldPrice = reader.IsDBNull(reader.GetOrdinal("старая_цена")) ? null : (decimal?)reader.GetDecimal(reader.GetOrdinal("старая_цена")),
                Discount = reader.IsDBNull(reader.GetOrdinal("процент_скидки")) ? 0 : (int?)reader.GetInt32(reader.GetOrdinal("процент_скидки")),
                Article = reader.GetString(reader.GetOrdinal("артикул")),
                Unit = reader.GetString(reader.GetOrdinal("единица_измерения")),
                Weight = reader.IsDBNull(reader.GetOrdinal("вес_грамм")) ? null : (int?)reader.GetInt32(reader.GetOrdinal("вес_грамм")),
                ImagePath = reader.IsDBNull(reader.GetOrdinal("путь_к_изображению")) ? null : reader.GetString(reader.GetOrdinal("путь_к_изображению")),
                AddedDate = reader.IsDBNull(reader.GetOrdinal("дата_добавления")) ? null : (DateTime?)reader.GetDateTime(reader.GetOrdinal("дата_добавления")),
                Status = reader.GetString(reader.GetOrdinal("статус_товара")),
                MinStock = reader.IsDBNull(reader.GetOrdinal("минимальный_остаток")) ? null : (int?)reader.GetInt32(reader.GetOrdinal("минимальный_остаток"))
            };
        }
    }
}
