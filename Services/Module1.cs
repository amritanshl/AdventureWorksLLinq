using AdventureWorksLLinq.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using AdventureWorksLLinq.Services;

namespace AdventureWorksLLinq.Services
{
    public class Module1
    {
        private readonly AdventureWorksLt2022Context db;
        public Module1(AdventureWorksLt2022Context _db)
        {
            db = _db;
        }
        public void Selects()
        {
            TableHelper tableHelper = new();
            //var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
            //var options = new DbContextOptionsBuilder<AdventureWorksLt2022Context>().UseSqlServer(connectionString).Options;

           // using var db = new AdventureWorksLt2022Context(options);
             
            

            // 1. SELECT * FROM SalesLT.Product
            var q1ms = db.Products.ToList();
            var q1qs = (from p in db.Products select p).ToList();
            tableHelper.Print("1. Select All", q1ms.Take(5));


            // 2. SELECT Name, StandardCost, ListPrice FROM SalesLT.Product
            var q2ms = db.Products.Select(p => new { p.Name, p.StandardCost, p.ListPrice });
            var q2qs = from p in db.Products select new { p.Name, p.StandardCost, p.ListPrice };
            tableHelper.Print("2. Specific Columns", q2ms.Take(5));

            // 3. SELECT Name, ListPrice - StandardCost FROM SalesLT.Product
            var q3ms = db.Products.Select(p => new { p.Name, Markup = p.ListPrice - p.StandardCost });
            var q3qs = from p in db.Products select new { p.Name, Markup = p.ListPrice - p.StandardCost };
            tableHelper.Print("3. Calculated Markup", q3ms.Take(5));

            // 4. SELECT Name AS ProductName, ListPrice - StandardCost AS Markup FROM SalesLT.Product
            var q4ms = db.Products.Select(p => new { ProductName = p.Name, Markup = p.ListPrice - p.StandardCost });
            var q4qs = from p in db.Products select new { ProductName = p.Name, Markup = p.ListPrice - p.StandardCost };
            tableHelper.Print("4. Aliases", q4ms.Take(5));

            // 5. SELECT ProductNumber, Color, Size, Color + ', ' + Size AS ProductDetails
            var q5ms = db.Products.Select(p => new { p.ProductNumber, p.Color, p.Size, ProductDetails = (p.Color ?? "") + ", " + (p.Size ?? "") });
            var q5qs = from p in db.Products select new { p.ProductNumber, p.Color, p.Size, ProductDetails = (p.Color ?? "") + ", " + (p.Size ?? "") };
            tableHelper.Print("5. Concatenation", q5ms.Take(5));

            // 6. SELECT CAST(ProductID AS varchar(5)) + ': ' + Name AS ProductName
            var q6ms = db.Products.Select(p => new { ProductName = p.ProductId.ToString() + ": " + p.Name });
            var q6qs = from p in db.Products select new { ProductName = p.ProductId.ToString() + ": " + p.Name };
            tableHelper.Print("6. Cast ID", q6ms.Take(5));

            // 7. SELECT CONVERT(varchar(5), ProductID) + ': ' + Name AS ProductName
            var q7ms = db.Products.Select(p => new { ProductName = Convert.ToString(p.ProductId) + ": " + p.Name });
            var q7qs = from p in db.Products select new { ProductName = Convert.ToString(p.ProductId) + ": " + p.Name };
            tableHelper.Print("7. Convert ID", q7ms.Take(5));

            // 8. SELECT SellStartDate, CONVERT(nvarchar(30), SellStartDate) AS ConvertedDate, CONVERT(nvarchar(30), SellStartDate, 126) AS ISO8601FormatDate
            var q8ms = db.Products.Select(p => new { p.SellStartDate, ConvertedDate = p.SellStartDate.ToString(), ISO8601FormatDate = p.SellStartDate.ToString("s") });
            var q8qs = from p in db.Products select new { p.SellStartDate, ConvertedDate = p.SellStartDate.ToString(), ISO8601FormatDate = p.SellStartDate.ToString("s") };
            tableHelper.Print("8. Date Formats", q8ms.Take(5));

            // 9. SELECT Name, TRY_CAST(Size AS Integer) AS NumericSize (Requires AsEnumerable for complex parse)
            var q9ms = db.Products.AsEnumerable().Select(p => new { p.Name, NumericSize = int.TryParse(p.Size, out int v) ? (int?)v : null });
            var q9qs = from p in db.Products.AsEnumerable() select new { p.Name, NumericSize = int.TryParse(p.Size, out int v) ? (int?)v : null };
            tableHelper.Print("9. TryCast Size", q9ms.Take(5));

            // 10. SELECT Name, ISNULL(TRY_CAST(Size AS Integer),0) AS NumericSize
            var q10ms = db.Products.AsQueryable().AsEnumerable().Select(p => new { p.Name, NumericSize = int.TryParse(p.Size, out int v) ? v : 0 });
            var q10qs = from p in db.Products.AsEnumerable() select new { p.Name, NumericSize = int.TryParse(p.Size, out int v) ? v : 0 };
            tableHelper.Print("10. ISNULL Numeric Size", q10ms.Take(5));

            // 11. SELECT ProductNumber, ISNULL(Color, '') + ', ' + ISNULL(Size, '') AS ProductDetails
            var q11ms = db.Products.AsEnumerable().AsQueryable().Select(p => new { p.ProductNumber, ProductDetails = (p.Color ?? "") + ", " + (p.Size ?? "") });
            var q11qs = from p in db.Products select new { p.ProductNumber, ProductDetails = (p.Color ?? "") + ", " + (p.Size ?? "") };
            tableHelper.Print("11. ISNULL Concatenation", q11ms.Take(5));

            // 12. SELECT Name, NULLIF(Color, 'Multi') AS SingleColor
            var q12ms = db.Products.Select(p => new { p.Name, SingleColor = p.Color == "Multi" ? null : p.Color });
            var q12qs = from p in db.Products select new { p.Name, SingleColor = p.Color == "Multi" ? null : p.Color };
            tableHelper.Print("12. NULLIF Color", q12ms.Take(5));

            // 13. SELECT Name, COALESCE(SellEndDate, SellStartDate) AS StatusLastUpdated
            var q13ms = db.Products.Select(p => new { p.Name, StatusLastUpdated = p.SellEndDate ?? p.SellStartDate });
            var q13qs = from p in db.Products select new { p.Name, StatusLastUpdated = p.SellEndDate ?? p.SellStartDate };
            tableHelper.Print("13. COALESCE Dates", q13ms.Take(5));

            // 14. SELECT Name, CASE WHEN SellEndDate IS NULL THEN 'Currently for sale' ELSE 'No longer available' END AS SalesStatus
            var q14ms = db.Products.Select(p => new { p.Name, SalesStatus = p.SellEndDate == null ? "Currently for sale" : "No longer available" });
            var q14qs = from p in db.Products select new { p.Name, SalesStatus = p.SellEndDate == null ? "Currently for sale" : "No longer available" };
            tableHelper.Print("14. CASE SalesStatus", q14ms.Take(5));

            // 15. SELECT Name, CASE Size WHEN 'S' THEN 'Small' ... ELSE ISNULL(Size, 'n/a') END AS ProductSize
            var q15ms = db.Products.Select(p => new { p.Name, ProductSize = p.Size == "S" ? "Small" : p.Size == "M" ? "Medium" : p.Size == "L" ? "Large" : p.Size == "XL" ? "Extra-Large" : (p.Size ?? "n/a") });
            var q15qs = from p in db.Products select new { p.Name, ProductSize = p.Size == "S" ? "Small" : p.Size == "M" ? "Medium" : p.Size == "L" ? "Large" : p.Size == "XL" ? "Extra-Large" : (p.Size ?? "n/a") };
            tableHelper.Print("15. CASE ProductSize", q15ms.Take(5));
        }
    }
}
