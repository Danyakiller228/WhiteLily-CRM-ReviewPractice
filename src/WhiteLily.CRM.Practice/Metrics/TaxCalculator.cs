namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 11: TaxCalculator.ComputeVat()
    public class TaxCalculator
    {
        public decimal ComputeVat(decimal netAmount, string category, bool isExport, bool isUsn, int year)
        {
            if (netAmount <= 0)
            {
                return 0m;
            }

            if (isExport)
            {
                return 0m;
            }

            if (isUsn && year < 2025)
            {
                return 0m;
            }

            if (isUsn && year >= 2025)
            {
                return netAmount * 0.05m;
            }

            if (category == "Medical" || category == "Kids" || category == "Food")
            {
                return netAmount * 0.10m;
            }
            else if (category == "Books")
            {
                return netAmount * 0.10m;
            }
            else if (category == "Services" || category == "Flowers" || category == "Goods")
            {
                return netAmount * 0.20m;
            }

            return netAmount * 0.20m;
        }
    }
}
