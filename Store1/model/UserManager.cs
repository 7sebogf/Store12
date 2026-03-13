using System;
using System.Data.SqlClient;

namespace Store1
{
    public static class UserManager
    {
        public static bool IsAdmin(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT COUNT(*) 
                        FROM ПользователиРоли ur
                        JOIN Роли r ON ur.id_роли = r.id_роли
                        WHERE ur.id_пользователя = @UserId 
                        AND r.название_роли = N'Администратор'";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static string GetUserRole(int userId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Class1.connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT r.название_роли 
                        FROM ПользователиРоли ur
                        JOIN Роли r ON ur.id_роли = r.id_роли
                        WHERE ur.id_пользователя = @UserId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        var result = cmd.ExecuteScalar();

                        if (result != null)
                            return result.ToString();
                    }
                }
            }
            catch { }

            return "Пользователь";
        }
    }
}