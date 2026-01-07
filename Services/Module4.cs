using AdventureWorksLLinq.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using AdventureWorksLLinq.Services;

namespace AdventureWorksLLinq.Services
{
    public class Module4
    {
        private readonly AdventureWorksLt2022Context db;
        public Module4(AdventureWorksLt2022Context _db)
        {
            db = _db;
        }
        public void Subqueries()
        {
            TableHelper tableHelper = new();
            //var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
            //var options = new DbContextOptionsBuilder<AdventureWorksLt2022Context>().UseSqlServer(connectionString).Options;

            //using var db = new AdventureWorksLt2022Context(options);

            // 1. SELECT MAX(UnitPrice) FROM SalesLT.SalesOrderDetail;
            var q1ms = db.SalesOrderDetails.Max(od => (decimal?)od.UnitPrice) ?? 0;
            Console.WriteLine($"\n1. Max Unit Price: {q1ms:C}");

            // 2. Subquery in WHERE: Products with Price > Max Unit Price in details
            var maxUnitPrice = db.SalesOrderDetails.Max(od => (decimal?)od.UnitPrice) ?? 0;
            var q2ms = db.Products
                .Where(p => p.ListPrice > maxUnitPrice)
                .Select(p => new { p.Name, p.ListPrice }).ToList();

            var q2qs = (from p in db.Products
                        where p.ListPrice > (db.SalesOrderDetails.Max(od => od.UnitPrice))
                        select new { p.Name, p.ListPrice }).ToList();

            tableHelper.Print("2. Products Price > Max Unit Price", q2ms);

            // 3. SELECT DISTINCT ProductID FROM SalesOrderDetail WHERE OrderQty >= 20
            var q3ms = db.SalesOrderDetails
                .Where(od => od.OrderQty >= 20)
                .Select(od => new { od.ProductId })
                .Distinct().ToList();

            tableHelper.Print("3. Distinct ProductIDs (Qty >= 20)", q3ms.Take(5));

            // 4. SELECT Name FROM Product WHERE ProductID IN (Subquery)
            // Method syntax using Contains
            var productIds = db.SalesOrderDetails.Where(od => od.OrderQty >= 20).Select(od => od.ProductId).Distinct();
            var q4ms = db.Products
                .Where(p => productIds.Contains(p.ProductId))
                .Select(p => new { p.Name }).ToList();

            var q4qs = (from p in db.Products
                        where (from od in db.SalesOrderDetails
                               where od.OrderQty >= 20
                               select od.ProductId).Contains(p.ProductId)
                        select new { p.Name }).ToList();

            tableHelper.Print("4. Products in Subquery", q4ms);

            // 5. Join Equivalent of Question 4
            var q5ms = db.Products
                .Join(db.SalesOrderDetails, p => p.ProductId, o => o.ProductId, (p, o) => new { p, o })
                .Where(x => x.o.OrderQty >= 20)
                .Select(x => new { x.p.Name })
                .Distinct().ToList();

            tableHelper.Print("5. Join Equivalent of Q4", q5ms);

            // 6. Simple OrderBy ProductID
            var q6ms = db.SalesOrderDetails
                .OrderBy(od => od.ProductId)
                .Select(od => new { od.SalesOrderId, od.ProductId, od.OrderQty }).ToList();

            tableHelper.Print("6. Details OrderBy ProductID", q6ms.Take(5));

            // 7. CORRELATED SUBQUERY: Order details where qty is max for that specific product
            var q7ms = db.SalesOrderDetails
                .Where(od => od.OrderQty == db.SalesOrderDetails
                    .Where(d => d.ProductId == od.ProductId)
                    .Max(d => d.OrderQty))
                .OrderBy(od => od.ProductId)
                .Select(od => new { od.SalesOrderId, od.ProductId, od.OrderQty }).ToList();

            var q7qs = (from od in db.SalesOrderDetails
                        where od.OrderQty == (from d in db.SalesOrderDetails
                                              where d.ProductId == od.ProductId
                                              select (int?)d.OrderQty).Max()
                        orderby od.ProductId
                        select new { od.SalesOrderId, od.ProductId, od.OrderQty }).ToList();

            tableHelper.Print("7. Correlated Subquery (Max Qty per Product)", q7ms.Take(5));

            // 8. Basic SalesOrderHeader Select
            var q8ms = db.SalesOrderHeaders
                .OrderBy(o => o.SalesOrderId)
                .Select(o => new { o.SalesOrderId, o.OrderDate, o.CustomerId }).ToList();

            tableHelper.Print("8. Order Headers", q8ms.Take(5));

            // 9. SCALAR SUBQUERY IN SELECT: Fetching CompanyName for each order
            var q9ms = db.SalesOrderHeaders
                .Select(o => new {
                    o.SalesOrderId,
                    o.OrderDate,
                    CompanyName = db.Customers
                        .Where(c => c.CustomerId == o.CustomerId)
                        .Select(c => c.CompanyName)
                        .FirstOrDefault()
                })
                .OrderBy(x => x.SalesOrderId).ToList();

            var q9qs = (from o in db.SalesOrderHeaders
                        orderby o.SalesOrderId
                        select new
                        {
                            o.SalesOrderId,
                            o.OrderDate,
                            CompanyName = (from c in db.Customers
                                           where c.CustomerId == o.CustomerId
                                           select c.CompanyName).FirstOrDefault()
                        }).ToList();

            tableHelper.Print("9. Subquery in Select (CompanyName)", q9ms.Take(5));
        }
    }
}