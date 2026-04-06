using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzeria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PizzaOrder.SetShopName("Додо Пицца");
            PizzaOrder.SetDiscount(10);

            PizzaOrder order = new PizzaOrder();
            order.ProccesOrder();
            PizzaOrder order1 = new PizzaOrder("4 сыра",2,500);
            order1.ProccesOrder();
            PizzaOrder order2 = new PizzaOrder("Пипперони",1,700);
            order2.ProccesOrder();
            PizzaOrder.PrintStatistics();
            Console.WriteLine();

            Console.WriteLine("Скидка постоянному поситителю 20%");
            PizzaOrder.SetDiscount(20);
            PizzaOrder RegularCostumer = new PizzaOrder("Гавайская", 1, 1000);
            RegularCostumer.ProccesOrder();
            PizzaOrder.PrintStatistics();
        }
        class PizzaOrder
        {
            public string PizzaName;
            public int Quantity;
            public double PricePerPizza;

            public static double TotalRevenue = 0.00;
            public static int TotalPizzaSold = 0;
            public static string shopName = "Неизвестно";
            public static double DiscountPercent = 0;

            public PizzaOrder()
            {
                PizzaName = "Неизвестно";
                Quantity = 1;
                PricePerPizza = 0;
            }
            public PizzaOrder(string pizzaName, int quantity, double pricePerPizza)
            {
                PizzaName = pizzaName;
                Quantity = quantity;
                PricePerPizza = pricePerPizza;
            }
            public double CalculateTotalPrice()
            {
                return Quantity * PricePerPizza;
            }
            public double CalculateDiscountPrice()
            {
                double totalprice = CalculateTotalPrice();
                return totalprice * (1 - DiscountPercent / 100);
            }
            public void ProccesOrder()
            {
                double DiscountPercent = CalculateDiscountPrice();
                TotalRevenue += DiscountPercent;
                TotalPizzaSold += Quantity;

                PrintOrderInfo();
                Console.WriteLine();
                
            }
            public void PrintOrderInfo()
            {
                double fullPrice = CalculateTotalPrice();
                double discountedPrice = CalculateDiscountPrice();

                Console.WriteLine($"Пиццерия: {shopName}");
                Console.WriteLine($"Название пиццы: {PizzaName}");
                Console.WriteLine($"Количество {Quantity}");
                Console.WriteLine($"Цена за пиццу {PricePerPizza}");
                Console.WriteLine($"Полная стоимсоть {fullPrice:F2}");
                Console.WriteLine($"Стоимость со скидкой {discountedPrice:F2}. Скидка {DiscountPercent}%");
            }
            public static void SetDiscount(double percent)
            {
                if (percent > 30)
                {
                    Console.WriteLine("Скидка не можеть привешать 30%. Приравниывем скидку к 30%");
                    DiscountPercent = 30;
                }
                else 
                {
                    DiscountPercent = percent;
                }
            }
            public static void SetShopName(string name)
            {
                shopName = name;
            }

            public static void PrintStatistics()
            {
                Console.WriteLine($"Пицц проданно: {TotalPizzaSold}");
                Console.WriteLine($"Общая выручка {TotalRevenue:F2}");
            }
        }
    }
}
