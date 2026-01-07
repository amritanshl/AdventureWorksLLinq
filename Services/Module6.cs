using AdventureWorksLLinq.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventureWorksLLinq.Services
{
    public class Module6
    {
        private readonly AdventureWorksLt2022Context db;
        public Module6(AdventureWorksLt2022Context _db)
        {
            db = _db;
        }
        public void ModifyData()
        {
            TableHelper tableHelper = new();
            //var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
            //var options = new DbContextOptionsBuilder<AdventureWorksLt2022Context>().UseSqlServer(connectionString).Options;

            //using var db = new AdventureWorksLt2022Context(options);

            // --- INSERT DATA ---

            // 1. Simple Insert
            var log1 = new CallLogs 
            { 
                CallTime = DateTime.Parse("2015-01-01T12:30:00"), 
                SalesPerson = @"adventure-works\pamela0", 
                CustomerId = 1, 
                PhoneNumber = "245-555-0173", 
                Notes = "Returning call re: enquiry about delivery" 
            };
            db.CallLogs.Add(log1);
            db.SaveChanges();

            // 2. Insert with Defaults (CallTime defaults to Now in DB, Notes is null)
            var log2 = new CallLogs 
            { 
                CallTime = DateTime.Now, 
                SalesPerson = @"adventure-works\david8", 
                CustomerId = 2, 
                PhoneNumber = "170-555-0127" 
            };
            db.CallLogs.Add(log2);
            db.SaveChanges();

            // 3. Insert Multiple Rows (List)
            var multiLogs = new List<CallLogs>
            {
                new CallLogs { CallTime = DateTime.Now.AddMinutes(-2), SalesPerson = @"adventure-works\jillian0", CustomerId = 4, PhoneNumber = "710-555-0173" },
                new CallLogs { SalesPerson = @"adventure-works\shu0", CustomerId = 5, PhoneNumber = "828-555-0186", Notes = "Called to arrange delivery" }
            };
            db.CallLogs.AddRange(multiLogs);
            db.SaveChanges();

            // 4. Insert From SELECT (Insert customers from a specific store)
            var promoCalls = db.Customers
                .Where(c => c.CompanyName == "Big-Time Bike Store")
                .Select(c => new CallLogs
                {
                    SalesPerson = c.SalesPerson,
                    CustomerId = c.CustomerId,
                    PhoneNumber = c.Phone,
                    Notes = "Sales promotion call",
                    CallTime = DateTime.Now
                }).ToList();
            db.CallLogs.AddRange(promoCalls);
            db.SaveChanges();

            tableHelper.Print("Current CallLog State", db.CallLogs.ToList());

            // --- UPDATE DATA ---

            // 5. Update where Notes IS NULL
            var nullNotes = db.CallLogs.Where(l => l.Notes == null).ToList();
            foreach (var log in nullNotes)
            {
                log.Notes = "No notes";
            }
            db.SaveChanges();
            tableHelper.Print("After Updating Null Notes", db.CallLogs.ToList());

            // 6. Update based on Join (Syncing salesperson/phone from Customer table)
            // In EF Core, we fetch the data and then update
            var logsToSync = db.CallLogs.ToList();
            foreach (var log in logsToSync)
            {
                var customer = db.Customers.Find(log.CustomerId);
                if (customer != null)
                {
                    log.SalesPerson = customer.SalesPerson;
                    log.PhoneNumber = customer.Phone;
                }
            }
            db.SaveChanges();
            tableHelper.Print("After Syncing with Customer Data", db.CallLogs.ToList());

            // --- DELETE DATA ---

            // 7. Delete records older than 7 days
            var oldDate = DateTime.Now.AddDays(-7);
            var oldLogs = db.CallLogs.Where(l => l.CallTime < oldDate).ToList();
            db.CallLogs.RemoveRange(oldLogs);
            db.SaveChanges();
            tableHelper.Print("After Deleting Old Logs", db.CallLogs.ToList());

            // 8. Truncate (Remove All)
            // EF Core doesn't have a built-in TRUNCATE method for safety; 
            // we use ExecuteSqlRaw for this specific SQL command.
            db.Database.ExecuteSqlRaw("TRUNCATE TABLE SalesLT.CallLog");
            Console.WriteLine("\nTable Truncated.");
        }
    }
}