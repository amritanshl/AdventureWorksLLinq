using AdventureWorksLLinq.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using AdventureWorksLLinq.Services;

namespace AdventureWorksLLinq.Services
{
    public class Module3
    {
        private readonly AdventureWorksLt2022Context db;
        public Module3(AdventureWorksLt2022Context _db)
        {
            db = _db;
        }
        public void Joins()
        {
            TableHelper tableHelper = new();
            //var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
            //var options = new DbContextOptionsBuilder<AdventureWorksLt2022Context>().UseSqlServer(connectionString).Options;

            //using var db = new AdventureWorksLt2022Context(options);

            // 1 & 2. INNER JOIN Product and ProductCategory
            var q1ms = db.Products
                .Join(db.ProductCategories,
                      p => p.ProductCategoryId,
                      c => c.ProductCategoryId,
                      (p, c) => new { ProductName = p.Name, Category = c.Name })
                .ToList();

            var q1qs = (from p in db.Products
                        join c in db.ProductCategories on p.ProductCategoryId equals c.ProductCategoryId
                        select new { ProductName = p.Name, Category = c.Name }).ToList();

            tableHelper.Print("1. Inner Join (Product & Category)", q1ms.Take(5));

            // 3. Aliased Join (Same logic as above, cleaner in Query Syntax)
            var q3qs = (from p in db.Products
                        join c in db.ProductCategories on p.ProductCategoryId equals c.ProductCategoryId
                        select new { ProductName = p.Name, Category = c.Name }).ToList();
            tableHelper.Print("3. Aliased Join", q3qs.Take(5));

            // 4. Multi-Table Join (Header -> Detail -> Product)
            var q4ms = db.SalesOrderHeaders
                .Join(db.SalesOrderDetails, oh => oh.SalesOrderId, od => od.SalesOrderId, (oh, od) => new { oh, od })
                .Join(db.Products, combined => combined.od.ProductId, p => p.ProductId, (combined, p) => new {
                    combined.oh.OrderDate,
                    combined.oh.PurchaseOrderNumber,
                    ProductName = p.Name,
                    combined.od.OrderQty,
                    combined.od.UnitPrice,
                    combined.oh.SalesOrderId,
                    combined.od.SalesOrderDetailId
                })
                .OrderBy(x => x.OrderDate).ThenBy(x => x.SalesOrderId).ThenBy(x => x.SalesOrderDetailId)
                .ToList();

            var q4qs = (from oh in db.SalesOrderHeaders
                        join od in db.SalesOrderDetails on oh.SalesOrderId equals od.SalesOrderId
                        join p in db.Products on od.ProductId equals p.ProductId
                        orderby oh.OrderDate, oh.SalesOrderId, od.SalesOrderDetailId
                        select new { oh.OrderDate, oh.PurchaseOrderNumber, ProductName = p.Name, od.OrderQty, od.UnitPrice }).ToList();

            tableHelper.Print("4. Multi-Table Join", q4qs.Take(5));

            // 5 & 6. LEFT OUTER JOIN (Customer to SalesOrderHeader)
            var q5ms = db.Customers
                .GroupJoin(db.SalesOrderHeaders,
                           c => c.CustomerId,
                           oh => oh.CustomerId,
                           (c, orders) => new { c, orders })
                .SelectMany(x => x.orders.DefaultIfEmpty(),
                            (x, oh) => new { x.c.FirstName, x.c.LastName, oh.PurchaseOrderNumber, x.c.CustomerId })
                .OrderBy(x => x.CustomerId)
                .ToList();

            var q5qs = (from c in db.Customers
                        join oh in db.SalesOrderHeaders on c.CustomerId equals oh.CustomerId into joinedOrders
                        from oh in joinedOrders.DefaultIfEmpty()
                        orderby c.CustomerId
                        select new { c.FirstName, c.LastName, oh.PurchaseOrderNumber }).ToList();

            tableHelper.Print("5. Left Join (Customer & Orders)", q5qs.Take(5));

            // 7. LEFT JOIN where Order is NULL (Find customers with no orders)
            var q7ms = db.Customers
                .GroupJoin(db.SalesOrderHeaders, c => c.CustomerId, oh => oh.CustomerId, (c, orders) => new { c, orders })
                .SelectMany(x => x.orders.DefaultIfEmpty(), (x, oh) => new { x.c, oh })
                .Where(x => x.oh == null)
                .Select(x => new { x.c.FirstName, x.c.LastName, PurchaseOrderNumber = "NONE" })
                .ToList();

            tableHelper.Print("7. Customers with No Orders", q7ms.Take(5));

            // 8. Multi-Table LEFT JOIN (Product -> Details -> Header)
            var q8qs = (from p in db.Products
                        join od in db.SalesOrderDetails on p.ProductId equals od.ProductId into joinedDetails
                        from od in joinedDetails.DefaultIfEmpty()
                        join oh in db.SalesOrderHeaders on (od != null ? od.SalesOrderId : -1) equals oh.SalesOrderId into joinedHeaders
                        from oh in joinedHeaders.DefaultIfEmpty()
                        orderby p.ProductId
                        select new { ProductName = p.Name, oh.PurchaseOrderNumber }).ToList();

            tableHelper.Print("8. Product Left Join Orders", q8qs.Take(5));

            // 9. Mix of LEFT JOIN and INNER JOIN
            var q9qs = (from p in db.Products
                        join od in db.SalesOrderDetails on p.ProductId equals od.ProductId into joinedDetails
                        from od in joinedDetails.DefaultIfEmpty()
                        join oh in db.SalesOrderHeaders on (od != null ? od.SalesOrderId : -1) equals oh.SalesOrderId into joinedHeaders
                        from oh in joinedHeaders.DefaultIfEmpty()
                        join c in db.ProductCategories on p.ProductCategoryId equals c.ProductCategoryId
                        orderby p.ProductId
                        select new { ProductName = p.Name, Category = c.Name, oh.PurchaseOrderNumber }).ToList();

            tableHelper.Print("9. Mixed Joins", q9qs.Take(5));

            // 10. CROSS JOIN (Every Product x Every Customer) - WARNING: Large result set
            // In LINQ, a Cross Join is achieved by using two 'from' clauses without a 'join' condition
            var q10qs = (from p in db.Products.Take(10) // Limited to 10 for safety
                         from c in db.Customers.Take(10)
                         select new { p.Name, c.FirstName, c.LastName, c.EmailAddress }).ToList();

            tableHelper.Print("10. Cross Join (Sample)", q10qs.Take(5));

            // 11. SELF JOIN (ProductCategory to itself for Parent/Sub relationship)
            var q11ms = db.ProductCategories
                .Join(db.ProductCategories,
                      cat => cat.ParentProductCategoryId,
                      pcat => pcat.ProductCategoryId,
                      (cat, pcat) => new { ParentCategory = pcat.Name, SubCategory = cat.Name })
                .OrderBy(x => x.ParentCategory).ThenBy(x => x.SubCategory)
                .ToList();

            var q11qs = (from cat in db.ProductCategories
                         join pcat in db.ProductCategories on cat.ParentProductCategoryId equals pcat.ProductCategoryId
                         orderby pcat.Name, cat.Name
                         select new { ParentCategory = pcat.Name, SubCategory = cat.Name }).ToList();

            tableHelper.Print("11. Self Join (Categories)", q11qs.Take(5));
        }
    }
}