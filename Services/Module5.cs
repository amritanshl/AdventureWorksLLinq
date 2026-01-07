using AdventureWorksLLinq.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using AdventureWorksLLinq.Services;

namespace AdventureWorksLLinq.Services
{
    public class Module5
    {
        private readonly AdventureWorksLt2022Context db;
        public Module5(AdventureWorksLt2022Context _db)
        {
            db = _db;
        }
        public void FunctionsAndAggregates()
        {
            TableHelper tableHelper = new();
            //var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
            //var options = new DbContextOptionsBuilder<AdventureWorksLt2022Context>().UseSqlServer(connectionString).Options;

            //using var db = new AdventureWorksLt2022Context(options);

            // 1. Scalar Functions: Date Parts
            var q1ms = db.Products.Select(p => new {
                SellStartYear = p.SellStartDate.Year,
                SellStartMonth = p.SellStartDate.ToString("MMMM"), // Name of month
                SellStartDay = p.SellStartDate.Day,
                SellStartWeekday = p.SellStartDate.ToString("dddd"), // Name of weekday
                YearsSold = DateTime.Now.Year - p.SellStartDate.Year,
                p.ProductId,
                p.Name
            }).OrderBy(x => x.SellStartYear).ToList();
            tableHelper.Print("1. Date Scalar Functions", q1ms.Take(5));

            // 2. String Functions: CONCAT
            var q2ms = db.Customers.Select(c => new {
                FullName = c.FirstName + " " + c.LastName
            }).ToList();
            tableHelper.Print("2. Concatenation", q2ms.Take(5));

            // 3. Complex String Manipulation (UPPER, ROUND, SUBSTRING)
            // Note: EF translates common string methods to SQL. For complex logic, 
            // IndexOf/Substring is used.
            var q3ms = db.Products.AsEnumerable().Select(p => new {
                ProductName = p.Name.ToUpper(),
                p.ProductNumber,
                ApproxWeight = p.Weight.HasValue ? Math.Round(p.Weight.Value, 0) : 0,
                ProductType = p.ProductNumber.Substring(0, 2),
                ModelCode = p.ProductNumber.Contains("-") ?
                            p.ProductNumber.Substring(p.ProductNumber.IndexOf("-") + 1, 4) : "N/A"
            }).ToList();
            tableHelper.Print("3. String & Math Functions", q3ms.Take(5));

            // 4. Logical Functions: IIF & ISNUMERIC
            var q4ms = db.Products.AsEnumerable().Select(p => new {
                p.Name,
                SizeType = int.TryParse(p.Size, out _) ? "Numeric" : "Non-Numeric"
            }).ToList();
            tableHelper.Print("4. Logical IIF/TryParse", q4ms.Take(5));

            // 5. CHOOSE Implementation (using a Switch/Array index)
            var q5ms = (from p in db.Products
                        join c in db.ProductCategories on p.ProductCategoryId equals c.ProductCategoryId
                        select new
                        {
                            ProductName = p.Name,
                            Category = c.Name,
                            ProductType = c.ParentProductCategoryId == 1 ? "Bikes" :
                                         c.ParentProductCategoryId == 2 ? "Components" :
                                         c.ParentProductCategoryId == 3 ? "Clothing" :
                                         c.ParentProductCategoryId == 4 ? "Accessories" : "Other"
                        }).ToList();
            tableHelper.Print("5. Choose/Switch Logic", q5ms.Take(5));

            // 6. Aggregate Functions: COUNT, AVG
            var q6ms = new
            {
                Products = db.Products.Count(),
                Categories = db.Products.Select(p => p.ProductCategoryId).Distinct().Count(),
                AveragePrice = db.Products.Average(p => p.ListPrice)
            };
            Console.WriteLine($"\n6. Aggregates: Total Products: {q6ms.Products}, Categories: {q6ms.Categories}, Avg Price: {q6ms.AveragePrice:C}");

            // 7. Aggregates with Joins
            var q7ms = from p in db.Products
                       join c in db.ProductCategories on p.ProductCategoryId equals c.ProductCategoryId
                       where c.Name.EndsWith("Bikes")
                       group p by 1 into g
                       select new
                       {
                           BikeModels = g.Count(),
                           AveragePrice = g.Average(x => x.ListPrice)
                       };
            tableHelper.Print("7. Aggregate with Join", q7ms);

            // 8. GROUP BY Salesperson
            var q8ms = db.Customers
                .GroupBy(c => c.SalesPerson)
                .Select(g => new {
                    Salesperson = g.Key,
                    Customers = g.Count()
                })
                .OrderBy(x => x.Salesperson).ToList();
            tableHelper.Print("8. Group By Salesperson", q8ms.Take(5));

            // 9. GROUP BY with Join (Total Revenue)
            var q9ms = (from c in db.Customers
                        join oh in db.SalesOrderHeaders on c.CustomerId equals oh.CustomerId
                        group oh by c.SalesPerson into g
                        select new
                        {
                            Salesperson = g.Key,
                            SalesRevenue = g.Sum(x => x.SubTotal)
                        })
                        .OrderByDescending(x => x.SalesRevenue).ToList();
            tableHelper.Print("9. Revenue by Salesperson", q9ms.Take(5));

            // 10. GROUP BY with LEFT JOIN (Including 0.00 for no sales)
            var q10ms = (from c in db.Customers
                         join oh in db.SalesOrderHeaders on c.CustomerId equals oh.CustomerId into joinedOrders
                         from oh in joinedOrders.DefaultIfEmpty()
                         group oh by c.SalesPerson into g
                         select new
                         {
                             Salesperson = g.Key,
                             SalesRevenue = g.Sum(x => x != null ? x.SubTotal : 0)
                         })
                         .OrderByDescending(x => x.SalesRevenue).ToList();
            tableHelper.Print("10. Revenue with Left Join", q10ms.Take(5));

            // 11. HAVING Clause (Filter on aggregated value)
            var q11ms = db.Customers
                .GroupBy(c => c.SalesPerson)
                .Select(g => new {
                    Salesperson = g.Key,
                    Customers = g.Count()
                })
                .Where(x => x.Customers > 100) // In LINQ, 'Where' after 'Select/GroupBy' acts as 'HAVING'
                .OrderBy(x => x.Salesperson).ToList();
            tableHelper.Print("11. Having Customers > 100", q11ms);
        }
    }
}