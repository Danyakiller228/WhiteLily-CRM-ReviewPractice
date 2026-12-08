using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace WhiteLily.CRM.Data
{
    // Все 15 уязвимых методов для ПЗ №3 (Аудит безопасности и защита от SQL-инъекций)
    public class DatabaseHelper
    {
        private readonly string _connStr = @"Server=localhost\MY_SERVER;Database=WhiteLily_CRM_Defective;User Id=test;Password=test1;TrustServerCertificate=True;";

        private List<string> RunQuery(string sql)
        {
            var res = new List<string>();
            SqlConnection conn = new SqlConnection(_connStr);
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                res.Add(rdr[0].ToString());
            }

            conn.Close();
            return res;
        }

        private List<string> RunQuery(SqlCommand cmd)
        {
            var res = new List<string>();
            SqlConnection conn = new SqlConnection(_connStr);
            conn.Open();
            cmd.Connection = conn;
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                res.Add(rdr[0].ToString());
            }

            conn.Close();
            return res;
        }

        private int RunNonQuery(SqlCommand cmd)
        {
            SqlConnection conn = new SqlConnection(_connStr);
            conn.Open();
            cmd.Connection = conn;
            int affected = cmd.ExecuteNonQuery();
            conn.Close();
            return affected;
        }

        // Вариант 1: AuthService.CheckUser
        public bool CheckUser(string login, string pass)
        {
            if (string.IsNullOrWhiteSpace(login) || login.Length > 50)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(pass) || pass.Length > 50)
            {
                return false;
            }

            SqlCommand cmd = new SqlCommand("SELECT Id FROM Polzovateli WHERE Login = @login AND Password = @pass");
            cmd.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
            cmd.Parameters.Add("@pass", SqlDbType.NVarChar, 50).Value = pass;

            return RunQuery(cmd).Count > 0;
        }

        // Вариант 2: ProductRepo.FindByName
        public List<string> FindByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            {
                return new List<string>();
            }

            string pattern = "%" + name.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

            SqlCommand cmd = new SqlCommand("SELECT Name FROM Products WHERE Name LIKE @pattern");
            cmd.Parameters.Add("@pattern", SqlDbType.NVarChar, 102).Value = pattern;

            return RunQuery(cmd);
        }

        // Вариант 3: OrderDAL.GetOrdersByStatus
        public List<string> GetOrdersByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                status = "New";
            }

            SqlCommand cmd = new SqlCommand("SELECT CAST(OrderId AS VARCHAR) + ':' + Status FROM FlowerOrders WHERE Status = @status");
            cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = status;

            return RunQuery(cmd);
        }

        // Вариант 4: UserManager.DeleteUser
        public int DeleteUser(string id)
        {
            int userId;
            if (!int.TryParse(id, out userId) || userId <= 0)
            {
                return 0;
            }

            SqlCommand cmd = new SqlCommand("DELETE FROM Polzovateli WHERE Id = @id");
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;

            return RunNonQuery(cmd);
        }

        // Вариант 5: ReportDal.SearchLog
        public List<string> SearchLog(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || keyword.Length > 100)
            {
                return new List<string>();
            }

            string pattern = "%" + keyword.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

            SqlCommand cmd = new SqlCommand("SELECT ActionDescription FROM AuditLog WHERE ActionDescription LIKE @pattern");
            cmd.Parameters.Add("@pattern", SqlDbType.NVarChar, 102).Value = pattern;

            return RunQuery(cmd);
        }

        // Вариант 6: ClientRepo.GetByPhone
        public List<string> GetByPhone(string phone)
        {
            string normalized = (phone ?? "").Replace(" ", "").Replace("-", "");
            if (normalized.Length == 0 || normalized.Length > 20)
            {
                return new List<string>();
            }

            SqlCommand cmd = new SqlCommand("SELECT FullName FROM Clients WHERE Phone = @phone");
            cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = normalized;

            return RunQuery(cmd);
        }

        // Вариант 7: InvoiceDal.FilterByDate
        public List<string> FilterByDate(string dateStr)
        {
            DateTime orderDate;
            if (!DateTime.TryParse(dateStr, out orderDate))
            {
                return new List<string>();
            }

            SqlCommand cmd = new SqlCommand("SELECT CAST(OrderId AS VARCHAR) FROM FlowerOrders WHERE OrderDate >= @orderDate");
            cmd.Parameters.Add("@orderDate", SqlDbType.DateTime).Value = orderDate;

            return RunQuery(cmd);
        }

        // Вариант 8: CatalogService.SortProducts (ORDER BY injection)
        private static readonly string[] _AllowedSortColumns = { "Name", "Sku", "Price", "StockQty" };

        public List<string> SortProducts(string sortCol)
        {
            string safeColumn;
            if (string.IsNullOrWhiteSpace(sortCol) || !_AllowedSortColumns.Contains(sortCol))
            {
                safeColumn = "Name"; // безопасное дефолтное значение
            }
            else
            {
                safeColumn = sortCol;
            }

            string sql = $"SELECT Name FROM Products ORDER BY {safeColumn}";

            return RunQuery(sql);
        }

        // Вариант 9: ProfileDal.UpdateFio
        public int UpdateFio(int userId, string fio)
        {
            if (userId <= 0)
            {
                return 0;
            }
            if (string.IsNullOrWhiteSpace(fio) || fio.Length > 150)
            {
                return 0;
            }

            SqlCommand cmd = new SqlCommand("UPDATE Polzovateli SET FIO = @fio WHERE Id = @id");
            cmd.Parameters.Add("@fio", SqlDbType.NVarChar, 150).Value = fio;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;

            return RunNonQuery(cmd);
        }

        // Вариант 10: SupportDal.AddTicket
        public int AddTicket(string title, string body)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
            {
                return 0;
            }
            if (body == null || body.Length > 4000)
            {
                return 0;
            }

            SqlCommand cmd = new SqlCommand("INSERT INTO AuditLog (OrderId, Severity, ActionDescription) VALUES (0, @severity, @description)");
            cmd.Parameters.Add("@severity", SqlDbType.NVarChar, 20).Value = title;
            cmd.Parameters.Add("@description", SqlDbType.NVarChar, 4000).Value = body;

            return RunNonQuery(cmd);
        }

        // Вариант 11: SearchService.FindByTag
        public List<string> FindByTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag) || tag.Length > 50)
            {
                return new List<string>();
            }

            string pattern = "%" + tag.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

            SqlCommand cmd = new SqlCommand("SELECT Name FROM Products WHERE Sku LIKE @pattern");
            cmd.Parameters.Add("@pattern", SqlDbType.NVarChar, 52).Value = pattern;

            return RunQuery(cmd);
        }

        // Вариант 12: AuditRepo.GetByUserId
        public List<string> GetByUserId(string userId)
        {
            int id;
            if (!int.TryParse(userId, out id) || id <= 0)
            {
                return new List<string>();
            }

            SqlCommand cmd = new SqlCommand("SELECT ActionDescription FROM AuditLog WHERE OrderId = @id");
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

            return RunQuery(cmd);
        }

        // Вариант 13: WarehouseDal.CheckStock
        public List<string> CheckStock(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku) || sku.Length > 50)
            {
                return new List<string>();
            }

            SqlCommand cmd = new SqlCommand("SELECT CAST(StockQty AS VARCHAR) FROM Products WHERE Sku = @sku");
            cmd.Parameters.Add("@sku", SqlDbType.NVarChar, 50).Value = sku;

            return RunQuery(cmd);
        }

        // Вариант 14: PaymentDal.GetReceipts
        public List<string> GetReceipts(string idsCsv)
        {
            // Список собираем только из проверенных чисел — SQL-код в них попасть не может
            List<int> ids = new List<int>();
            string[] parts = (idsCsv ?? "").Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                int value;
                if (int.TryParse(parts[i].Trim(), out value) && value > 0 && !ids.Contains(value))
                {
                    ids.Add(value);
                }
            }

            if (ids.Count == 0)
            {
                return new List<string>();
            }

            SqlCommand cmd = new SqlCommand();
            string[] placeholders = new string[ids.Count];
            for (int i = 0; i < ids.Count; i++)
            {
                placeholders[i] = "@id" + i;
                cmd.Parameters.Add("@id" + i, SqlDbType.Int).Value = ids[i];
            }

            cmd.CommandText = "SELECT CAST(TotalAmount AS VARCHAR) FROM FlowerOrders WHERE OrderId IN (" + string.Join(", ", placeholders) + ")";

            return RunQuery(cmd);
        }

        // Вариант 15: AdminDal.ExecDynamicReport
        private static readonly string[] _AllowedReportTables = { "FlowerOrders", "Products", "Clients", "AuditLog" };

        public List<string> ExecDynamicReport(string tableName)
        {
            bool allowed = false;
            foreach (string t in _AllowedReportTables)
            {
                if (t == tableName)
                {
                    allowed = true;
                    break;
                }
            }

            if (!allowed)
            {
                throw new ArgumentException("Недопустимое имя таблицы для отчёта.", "tableName");
            }

            // Имя таблицы параметром передать нельзя — защита через белый список + квадратные скобки
            return RunQuery("SELECT TOP 10 * FROM [" + tableName.Replace("]", "]]") + "]");
        }
    }
}