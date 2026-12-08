using System;

namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 8: Вложенные ветвления if-else (5+ уровней), нарушение OCP
    public class DiscountEngine
    {
        private const decimal _vipDiscount = 0.03m;
        private const decimal _sum5000Discount = 0.10m;
        private const decimal _sum2000Discount = 0.05m;
        private const decimal _maxDiscount = 0.15m;
        public decimal GetRate(bool vip, decimal sum)
        {
            decimal totalDiscount = 0m;
            if (vip)
            {
                totalDiscount += _vipDiscount;
            }

            if (sum > 5000m) 
            {
                totalDiscount += _sum5000Discount;
            }
            else if (sum >= 2000m) 
            {
                totalDiscount += _sum2000Discount;
            }

            return Math.Min (totalDiscount, _maxDiscount) ;
        }
    }
}
