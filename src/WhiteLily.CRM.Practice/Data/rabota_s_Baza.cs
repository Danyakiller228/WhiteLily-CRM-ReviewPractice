using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace WhiteLily.CRM.Data
{
    // Намеренно дефектный класс из Приложения А методических указаний
    public class rabota_s_Baza
    {
        private string _connStr = @"Server=localhost\MY_SERVER;Database=WhiteLily_CRM_Defective;User Id=test;Password=test1;TrustServerCertificate=True;";

        public bool proverka_usera(string login, string pass)
        {
            SqlConnection conn = new SqlConnection(_connStr);
            conn.Open();
            string query = "SELECT * FROM Polzovateli WHERE Login = '" + login + "' AND Password = '" + pass + "'";
            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        public void GetSpisokZakazovIKlientov()
        {
            const string sql = @"SELECT p.Id AS UserId, o.TotalAmount FROM Polzovateli p
                INNER JOIN FlowerOrders o ON o.UserId = p.Id ORDER BY p.Id;";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int userId = reader.GetInt32(reader.GetOrdinal("UserId"));
                        double amount = Convert.ToDouble(reader["TotalAmount"]);

                        if (amount > 5000)
                        {
                            amount -= amount * 0.10;
                        }
                        else if (amount > 2000)
                        {
                            amount -= amount * 0.05;
                        }

                        Console.WriteLine(
                            "Сотрудник " + userId +
                            " оформил заказ со скидкой. Итого к оплате: " + amount);
                    }
                }
            }
        }
    }
}