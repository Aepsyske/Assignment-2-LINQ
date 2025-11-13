using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace ConsoleApp22.Data
{
    internal static class ListGenerators
    {
        private static List<Product> ProductList = new List<Product>
        {
            new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00M, UnitsInStock = 39 },
            new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19.00M, UnitsInStock = 17 },
            new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00M, UnitsInStock = 13 },
            new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.00M, UnitsInStock = 53 },
            new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35M, UnitsInStock = 0 },
            new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.00M, UnitsInStock = 120 },
            new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.00M, UnitsInStock = 15 },
            new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.00M, UnitsInStock = 6 }
        };

        public static List<Product> GetProducts() => ProductList;

        public static List<Customer> GetCustomersFromXml(string fileName)
        {
            var customers = XDocument.Load(fileName)
                .Root?
                .Elements("customer")
                .Select(e => new Customer
                {
                    CustomerID = (string)e.Element("id"),
                    CustomerName = (string)e.Element("name"),
                    City = (string)e.Element("city"),
                    Orders = e.Element("orders")?
                              .Elements("order")
                              .Select(o => new Order
                              {
                                  OrderID = int.Parse((string)o.Element("id")),
                                  OrderDate = DateTime.Parse((string)o.Element("orderdate")),
                                  Total = decimal.Parse((string)o.Element("total"))
                              })
                              .ToArray() ?? Array.Empty<Order>()
                })
                .ToList();

            return customers ?? new List<Customer>();
        }
    }
}
