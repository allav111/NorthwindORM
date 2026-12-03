
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NorthwindORM.Data
{
    public class NorthwindContextFactory
        : IDesignTimeDbContextFactory<NorthwindContext>
    {
        public NorthwindContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<NorthwindContext>();

            optionsBuilder.UseSqlServer(
                @"Server=localhost\MSSQLSERVER02;
                  Database=Northwind;
                  Trusted_Connection=True;
                  TrustServerCertificate=True;");

            return new NorthwindContext(optionsBuilder.Options);
        }
    }
}
