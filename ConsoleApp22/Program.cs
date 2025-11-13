using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using ConsoleApp22.Data;

namespace ConsoleApp22
{
    class Program
    {
        static void Main(string[] args)
        {
            // Load data from ListGenerators.cs
            var products = ListGenerators.GetProducts();
            var customers = ListGenerators.GetCustomersFromXml("Customers.xml");

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            Console.WriteLine("============== LINQ – ELEMENT OPERATORS ==============\n");

            // 1. Get first Product out of stock
            var e1 = products.First(p => p.UnitsInStock == 0);
            Console.WriteLine("1) First product OUT OF STOCK: " + e1.ProductName);

            // 2. First product > 1000 OR null
            var e2 = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine("\n2) First product with price > 1000:");
            Console.WriteLine(e2 != null ? e2.ProductName : "No product found");

            // 3. Retrieve second number > 5
            var e3 = numbers.Where(n => n > 5).Skip(1).First();
            Console.WriteLine("\n3) Second number greater than 5: " + e3);


            Console.WriteLine("\n============== LINQ – AGGREGATE OPERATORS ==============\n");

            // 1. Count odd numbers
            var a1 = numbers.Count(n => n % 2 != 0);
            Console.WriteLine("1) Odd number count: " + a1);

            // 2. Customers and how many orders each has
            var a2 = customers.Select(c => new
            {
                c.CustomerName,
                OrderCount = c.Orders.Count()
            });

            Console.WriteLine("\n2) Customers and order count:");
            foreach (var c in a2)
                Console.WriteLine($"{c.CustomerName}: {c.OrderCount}");

            // 3. Categories & number of products
            var a3 = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() });

            Console.WriteLine("\n3) Category product counts:");
            foreach (var c in a3)
                Console.WriteLine($"{c.Category}: {c.Count}");

            // 4. Total of numbers in array
            var a4 = numbers.Sum();
            Console.WriteLine("\n4) Sum of array numbers: " + a4);

            // 5–8 work with dictionary_english.txt
            string[] dictionary = File.ReadAllLines("dictionary_english.txt");

            // 5. Total characters in all words
            var a5 = dictionary.Sum(w => w.Length);
            Console.WriteLine("\n5) Total characters in dictionary: " + a5);

            // 6. Shortest word length
            var a6 = dictionary.Min(w => w.Length);
            Console.WriteLine("6) Shortest word length: " + a6);

            // 7. Longest word length
            var a7 = dictionary.Max(w => w.Length);
            Console.WriteLine("7) Longest word length: " + a7);

            // 8. Average word length
            var a8 = dictionary.Average(w => w.Length);
            Console.WriteLine("8) Average word length: " + a8);

            // 9. Total units in stock for each category
            var a9 = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalUnits = g.Sum(p => p.UnitsInStock)
                });

            Console.WriteLine("\n9) Total units in each category:");
            foreach (var c in a9)
                Console.WriteLine($"{c.Category}: {c.TotalUnits}");

            // 10. Cheapest price per category
            var a10 = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    MinPrice = g.Min(p => p.UnitPrice)
                });

            Console.WriteLine("\n10) Cheapest price in each category:");
            foreach (var c in a10)
                Console.WriteLine($"{c.Category}: {c.MinPrice}");

            // 11. Products with cheapest price (using let)
            var a11 = from p in products
                      group p by p.Category into g
                      let minPrice = g.Min(p => p.UnitPrice)
                      select new
                      {
                          Category = g.Key,
                          CheapestProducts = g.Where(p => p.UnitPrice == minPrice)
                      };

            Console.WriteLine("\n11) Cheapest products in each category:");
            foreach (var c in a11)
            {
                Console.WriteLine($"{c.Category}:");
                foreach (var p in c.CheapestProducts)
                    Console.WriteLine($"   {p.ProductName} - {p.UnitPrice}");
            }

            // 12. Most expensive price
            var a12 = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    MaxPrice = g.Max(p => p.UnitPrice)
                });

            Console.WriteLine("\n12) Most expensive price in each category:");
            foreach (var c in a12)
                Console.WriteLine($"{c.Category}: {c.MaxPrice}");

            // 13. Products with most expensive price
            var a13 = from p in products
                      group p by p.Category into g
                      let maxPrice = g.Max(p => p.UnitPrice)
                      select new
                      {
                          Category = g.Key,
                          ExpensiveProducts = g.Where(p => p.UnitPrice == maxPrice)
                      };

            Console.WriteLine("\n13) Most expensive products in each category:");
            foreach (var c in a13)
            {
                Console.WriteLine($"{c.Category}:");
                foreach (var p in c.ExpensiveProducts)
                    Console.WriteLine($"   {p.ProductName} - {p.UnitPrice}");
            }

            // 14. Average price per category
            var a14 = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    AvgPrice = g.Average(p => p.UnitPrice)
                });

            Console.WriteLine("\n14) Average price per category:");
            foreach (var c in a14)
                Console.WriteLine($"{c.Category}: {c.AvgPrice}");

            Console.WriteLine("\n=========== END OF AGGREGATE ===========\n");
        }
    }
}
