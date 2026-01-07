using AdventureWorksLLinq.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AdventureWorksLLinq.Services;

namespace AdventureWorksLLinq.Services
{

    public class Module2
    {
        private readonly AdventureWorksLt2022Context db;
        public Module2(AdventureWorksLt2022Context _db)
        {
            db = _db;
        }
        public void Filter()
        {
            TableHelper tableHelper = new();
            //var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
            //var options = new DbContextOptionsBuilder<AdventureWorksLt2022Context>().UseSqlServer(connectionString).Options;

            //using var db = new AdventureWorksLt2022Context(options);

            // 1. SELECT Name, ListPrice FROM SalesLT.Product;
            var q1ms = db.Products.Select(p => new { p.Name, p.ListPrice }).ToList();
            var q1qs = (from p in db.Products select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("1. Select Name and Price", q1ms.Take(5));

            // 2. ORDER BY Name;
            var q2ms = db.Products.OrderBy(p => p.Name).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q2qs = (from p in db.Products orderby p.Name select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("2. Order By Name", q2ms.Take(5));

            // 3. ORDER BY ListPrice;
            var q3ms = db.Products.OrderBy(p => p.ListPrice).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q3qs = (from p in db.Products orderby p.ListPrice select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("3. Order By Price Asc", q3ms.Take(5));

            // 4. ORDER BY ListPrice DESC;
            var q4ms = db.Products.OrderByDescending(p => p.ListPrice).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q4qs = (from p in db.Products orderby p.ListPrice descending select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("4. Order By Price Desc", q4ms.Take(5));

            // 5. ORDER BY ListPrice DESC, Name ASC;
            var q5ms = db.Products.OrderByDescending(p => p.ListPrice).ThenBy(p => p.Name).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q5qs = (from p in db.Products orderby p.ListPrice descending, p.Name ascending select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("5. Multi-column Order", q5ms.Take(5));

            // 6. SELECT TOP (20) ... ORDER BY ListPrice DESC;
            var q6ms = db.Products.OrderByDescending(p => p.ListPrice).Take(20).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q6qs = (from p in db.Products orderby p.ListPrice descending select new { p.Name, p.ListPrice }).Take(20).ToList();
            tableHelper.Print("6. Top 20 by Price", q6ms);

            // 7. SELECT TOP (20) WITH TIES (LINQ doesn't have a direct 'With Ties' operator, logic usually requires a subquery or custom implementation)
            var maxPrice20 = db.Products.OrderByDescending(p => p.ListPrice).Select(p => p.ListPrice).Skip(19).FirstOrDefault();
            var q7ms = db.Products.Where(p => p.ListPrice >= maxPrice20).OrderByDescending(p => p.ListPrice).Select(p => new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("7. Top 20 With Ties", q7ms);

            // 8. SELECT TOP (20) PERCENT WITH TIES
            int count20Percent = (int)Math.Ceiling(db.Products.Count() * 0.2);
            var q8ms = db.Products.OrderByDescending(p => p.ListPrice).Take(count20Percent).Select(p => new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("8. Top 20 Percent", q8ms.Take(5));

            // 9. OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY;
            var q9ms = db.Products.OrderBy(p => p.Name).Skip(0).Take(10).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q9qs = (from p in db.Products orderby p.Name select new { p.Name, p.ListPrice }).Skip(0).Take(10).ToList();
            tableHelper.Print("9. Paging (Page 1)", q9ms);

            // 10. OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;
            var q10ms = db.Products.OrderBy(p => p.Name).Skip(10).Take(10).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q10qs = (from p in db.Products orderby p.Name select new { p.Name, p.ListPrice }).Skip(10).Take(10).ToList();
            tableHelper.Print("10. Paging (Page 2)", q10ms);

            // 11. SELECT Color FROM SalesLT.Product;
            var q11ms = db.Products.Select(p => new { p.Color }).ToList();
            tableHelper.Print("11. Select Colors", q11ms.Take(5));

            // 12. SELECT ALL Color (In LINQ, Select is ALL by default)
            var q12ms = db.Products.Select(p => new { p.Color }).ToList();
            tableHelper.Print("12. Select All Colors", q12ms.Take(5));

            // 13. SELECT DISTINCT Color
            var q13ms = db.Products.Select(p => p.Color).Distinct().Select(c => new { Color = c }).ToList();
            var q13qs = (from p in db.Products select p.Color).Distinct(); // returns strings
            tableHelper.Print("13. Distinct Colors", q13ms);

            // 14. SELECT DISTINCT Color, Size
            var q14ms = db.Products.Select(p => new { p.Color, p.Size }).Distinct().ToList();
            var q14qs = (from p in db.Products select new { p.Color, p.Size }).Distinct().ToList();
            tableHelper.Print("14. Distinct Color and Size", q14ms.Take(5));

            // 15. WHERE ProductModelID = 6
            var q15ms = db.Products.Where(p => p.ProductModelId == 6).OrderBy(p => p.Name).Select(p => new { p.Name, p.Color, p.Size }).ToList();
            var q15qs = (from p in db.Products where p.ProductModelId == 6 orderby p.Name select new { p.Name, p.Color, p.Size }).ToList();
            tableHelper.Print("15. Model 6 Only", q15ms);

            // 16. WHERE ProductModelID <> 6
            var q16ms = db.Products.Where(p => p.ProductModelId != 6).OrderBy(p => p.Name).Select(p => new { p.Name, p.Color, p.Size }).ToList();
            var q16qs = (from p in db.Products where p.ProductModelId != 6 orderby p.Name select new { p.Name, p.Color, p.Size }).ToList();
            tableHelper.Print("16. Not Model 6", q16ms.Take(5));

            // 17. WHERE ListPrice > 1000.00
            var q17ms = db.Products.Where(p => p.ListPrice > 1000).OrderBy(p => p.ListPrice).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q17qs = (from p in db.Products where p.ListPrice > 1000 orderby p.ListPrice select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("17. Price > 1000", q17ms.Take(5));

            // 18. WHERE Name LIKE 'HL Road Frame %'
            var q18ms = db.Products.Where(p => p.Name.StartsWith("HL Road Frame ")).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q18qs = (from p in db.Products where p.Name.StartsWith("HL Road Frame ") select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("18. Like Road Frame", q18ms);

            // 19. WHERE ProductNumber LIKE 'FR-_[0-9][0-9]_-[0-9][0-9]' (EF uses EF.Functions.Like for RegEx-style SQL patterns)
            var q19ms = db.Products.Where(p => EF.Functions.Like(p.ProductNumber, "FR-_[0-9][0-9]_-[0-9][0-9]")).Select(p => new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("19. Complex Like Pattern", q19ms);

            // 20. WHERE SellEndDate IS NOT NULL;
            var q20ms = db.Products.Where(p => p.SellEndDate != null).Select(p => new { p.Name, p.ListPrice }).ToList();
            var q20qs = (from p in db.Products where p.SellEndDate != null select new { p.Name, p.ListPrice }).ToList();
            tableHelper.Print("20. Not Null SellEndDate", q20ms.Take(5));

            // 21. WHERE SellEndDate BETWEEN '2006/1/1' AND '2006/12/31';
            DateTime start = new DateTime(2006, 1, 1);
            DateTime end = new DateTime(2006, 12, 31);
            var q21ms = db.Products.Where(p => p.SellEndDate >= start && p.SellEndDate <= end).Select(p => new { p.Name }).ToList();
            var q21qs = (from p in db.Products where p.SellEndDate >= start && p.SellEndDate <= end select new { p.Name }).ToList();
            tableHelper.Print("21. Between Dates 2006", q21ms);

            // 22. WHERE ProductCategoryID IN (5,6,7);
            int[] ids = { 5, 6, 7 };
            var q22ms = db.Products.Where(p => ids.Contains(p.ProductCategoryId ?? 0)).Select(p => new { p.ProductCategoryId, p.Name, p.ListPrice }).ToList();
            var q22qs = (from p in db.Products where ids.Contains(p.ProductCategoryId ?? 0) select new { p.ProductCategoryId, p.Name, p.ListPrice }).ToList();
            tableHelper.Print("22. Category IN (5,6,7)", q22ms.Take(5));

            // 23. WHERE ProductCategoryID IN (5,6,7) AND SellEndDate IS NULL;
            var q23ms = db.Products.Where(p => ids.Contains(p.ProductCategoryId ?? 0) && p.SellEndDate == null).Select(p => new { p.ProductCategoryId, p.Name, p.ListPrice, p.SellEndDate }).ToList();
            tableHelper.Print("23. Category IN and Null Date", q23ms.Take(5));

            // 24. WHERE ProductNumber LIKE 'FR%' OR ProductCategoryID IN (5,6,7);
            var q24ms = db.Products.Where(p => p.ProductNumber.StartsWith("FR") || ids.Contains(p.ProductCategoryId ?? 0)).Select(p => new { p.Name, p.ProductCategoryId, p.ProductNumber }).ToList();
            tableHelper.Print("24. OR Logic", q24ms.Take(5));
        }
    }
}