
using Microsoft.EntityFrameworkCore;
using NorthwindORM;
using NorthwindORM.Data;
using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
Console.InputEncoding = Encoding.UTF8;

var options = new DbContextOptionsBuilder<NorthwindContext>()
    .UseSqlServer(
        @"Server=localhost\MSSQLSERVER02;
          Database=Northwind;
          Trusted_Connection=True;
          TrustServerCertificate=True;")
    .Options;

using (var context = new NorthwindContext(options))
{
    var queries = new LinqQueries(context);

    queries.GetCustomersByCountry();

    queries.GetPeopleByCity();

    queries.GetFreightByShipper();

    queries.GetProductsWithCategories();
}

Console.WriteLine("\nУсі запити виконано!");
Console.ReadKey();
