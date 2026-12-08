namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 11: Отсутствие интерфейса (нарушение DIP), дублирование строк подключения
    public class InventoryRepo
    {
        public string GetConn1() => @"Server=localhost\SQLEXPRESS;Database=WhiteLily_CRM_Defective;User Id=sa;Password=secret;";
        public string GetConn2() => @"Server=localhost\SQLEXPRESS;Database=WhiteLily_CRM_Defective;User Id=sa;Password=secret;";
    }
}
