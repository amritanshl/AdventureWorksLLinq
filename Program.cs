using AdventureWorksLLinq.Models;
using Microsoft.EntityFrameworkCore;

using AdventureWorksLLinq.Services;


//var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
var connectionString = @"Server=.\SQLEXPRESS;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True;";
var options = new DbContextOptionsBuilder<AdventureWorksLt2022Context>()
    .UseSqlServer(connectionString)
    .Options;

// 2. Create the single database instance
using var db = new AdventureWorksLt2022Context(options);
// Initialize the service
var queryService = new Module1(db);
var queryService1 = new Module2(db);
var queryService2= new Module3(db);
var queryService3 = new Module4(db);
var queryService4 = new Module5(db);
var queryService5 = new Module6(db);

// Run the entire file of queries
queryService.Selects();
queryService1.Filter();
queryService2.Joins();
queryService3.Subqueries();
queryService4.FunctionsAndAggregates();
queryService5.ModifyData();

Console.WriteLine("\nAll queries completed. Press any key to close.");
Console.ReadKey();




static void PrintTable<T>(string label, IEnumerable<T> data)
{
    Console.WriteLine($"\n[{label}]");
    var props = typeof(T).GetProperties();
    foreach (var pr in props) Console.Write($"{pr.Name,-20} | ");
    Console.WriteLine("\n" + new string('-', props.Length * 23));
    foreach (var row in data)
    {
        foreach (var pr in props) Console.Write($"{row?.GetType().GetProperty(pr.Name)?.GetValue(row),-20} | ");
        Console.WriteLine();
    }
}