using System;
using System.Collections.Generic;
using WhiteLily.CRM.Data;
using WhiteLily.CRM.Metrics;
using WhiteLily.CRM.Modules;

namespace WhiteLily.CRM
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== WhiteLily CRM — Учебный проект для ревьюирования (ПМ.02) ===");
            Console.WriteLine("1 — Тест авторизации (проверка SQL-инъекции, ПЗ №3)");
            Console.WriteLine("2 — Тест 8 варианта (проверка SQL-инъекции, ПЗ №3)");
            Console.WriteLine("3 — Вывод заказов (демонстрация N+1, ПЗ №5)");
            Console.WriteLine("4 — Тест расчёта суммы корзины (отладчик, ПЗ №5)");
            Console.WriteLine("5 — Тест расчёта скидок (метрики кода, ПЗ №4)");
            Console.Write("Выберите режим: ");


            string choice = Console.ReadLine();
            var db = new rabota_s_Baza();
            var myDb = new DatabaseHelper();

            switch (choice)
            {
                case "1":
                    Console.Write("Логин: ");
                    string login = Console.ReadLine();
                    Console.Write("Пароль: ");
                    string pass = Console.ReadLine();
                    bool ok = db.proverka_usera(login, pass);
                    Console.WriteLine(ok ? "Доступ РАЗРЕШЁН" : "Доступ ЗАПРЕЩЁН");
                    break;
                case "2":
                    Console.Write("Название: ");
                    string name = Console.ReadLine();
                    List<string> res = myDb.SortProducts(name);
                    foreach (string product in res) 
                    {
                        Console.WriteLine(product);
                    }
                    break;
                case "3":
                    db.GetSpisokZakazovIKlientov();
                    break;
                case "4":
                    var calc = new BillingCalculator(new RegularDiscountStrategy());
                    decimal[] prices = [1200m, 850m, 1500m, 450m];
                    Console.WriteLine("Итого к оплате: " + calc.CalculateBatchTotal(prices));
                    break;
                case "5":
                    var dc = new DiscountCalculator();
                    Console.WriteLine("Скидка: " + dc.ComputeTotal(6500m, "VIP", 12, true, false, "WINTER2026"));
                    break;
                default:
                    Console.WriteLine("Режим не выбран.");
                    break;
            }
        }
    }
}
