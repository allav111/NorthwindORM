
using System;
using System.Linq;
using NorthwindORM.Data;

namespace NorthwindORM
{
    public class LinqQueries
    {
        private readonly NorthwindContext _context;

        public LinqQueries(NorthwindContext context)
        {
            _context = context;
        }

        // ЗАВДАННЯ 3.
        // Кількість клієнтів у кожній країні
        public void GetCustomersByCountry()
        {
            var result = _context.Customers
                .Where(c => c.Country != null)
                .GroupBy(c => c.Country)
                .Select(g => new
                {
                    Country = g.Key,
                    CustomerCount = g.Count()
                })
                .OrderByDescending(x => x.CustomerCount)
                .ToList();

            Console.WriteLine("\nКІЛЬКІСТЬ КЛІЄНТІВ У КОЖНІЙ КРАЇНІ");
            Console.WriteLine("------------------------------------");

            foreach (var item in result)
            {
                Console.WriteLine(
                    $"{item.Country}: {item.CustomerCount}");
            }
        }

        // ЗАВДАННЯ 4.
        // Кількість клієнтів і співробітників у кожному місті
        // Використання JOIN
        public void GetPeopleByCity()
        {
            var customerCounts = _context.Customers
                .Where(c => c.City != null)
                .GroupBy(c => c.City)
                .Select(g => new
                {
                    City = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var employeeCounts = _context.Employees
                .Where(e => e.City != null)
                .GroupBy(e => e.City)
                .Select(g => new
                {
                    City = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var cities = customerCounts.Select(x => x.City)
                .Union(employeeCounts.Select(x => x.City));

            var result = from city in cities
                         join customer in customerCounts
                             on city equals customer.City into customerGroup
                         from customer in customerGroup.DefaultIfEmpty()
                         join employee in employeeCounts
                             on city equals employee.City into employeeGroup
                         from employee in employeeGroup.DefaultIfEmpty()
                         orderby city
                         select new
                         {
                             City = city,
                             CustomerCount = customer?.Count ?? 0,
                             EmployeeCount = employee?.Count ?? 0
                         };

            Console.WriteLine("\nКІЛЬКІСТЬ КЛІЄНТІВ І СПІВРОБІТНИКІВ ЗА МІСТАМИ");
            Console.WriteLine("------------------------------------------------");

            foreach (var item in result)
            {
                Console.WriteLine(
                    $"{item.City}: клієнтів — {item.CustomerCount}, " +
                    $"співробітників — {item.EmployeeCount}");
            }
        }

        // ЗАВДАННЯ 5.
        // Загальна сума вантажу для кожного перевізника
        public void GetFreightByShipper()
        {
            var result = _context.Shippers
                .Join(
                    _context.Orders,
                    shipper => shipper.ShipperId,
                    order => order.ShipVia,
                    (shipper, order) => new
                    {
                        Shipper = shipper.CompanyName,
                        order.Freight
                    })
                .GroupBy(x => x.Shipper)
                .Select(g => new
                {
                    Shipper = g.Key,
                    TotalFreight = Math.Round(
                        g.Sum(x => x.Freight) ?? 0m, 0)
                })
                .OrderBy(x => x.Shipper)
                .ToList();

            Console.WriteLine("\nЗАГАЛЬНА СУМА ВАНТАЖУ ЗА ПЕРЕВІЗНИКАМИ");
            Console.WriteLine("--------------------------------------");

            foreach (var item in result)
            {
                Console.WriteLine(
                    $"{item.Shipper}: {item.TotalFreight:F0}");
            }
        }

        // ЗАВДАННЯ 6.
        // Список продуктів та їхніх категорій через підзапит
        public void GetProductsWithCategories()
        {
            var result = _context.Products
                .Select(p => new
                {
                    ProductName = p.ProductName,

                    CategoryName = _context.Categories
                        .Where(c => c.CategoryId == p.CategoryId)
                        .Select(c => c.CategoryName)
                        .FirstOrDefault()
                })
                .OrderBy(p => p.CategoryName)
                .ToList();

            Console.WriteLine("\nСПИСОК ПРОДУКТІВ ТА ЇХНІХ КАТЕГОРІЙ");
            Console.WriteLine("------------------------------------");

            foreach (var item in result)
            {
                Console.WriteLine(
                    $"{item.ProductName} — " +
                    $"{item.CategoryName ?? "Без категорії"}");
            }
        }
    }
}
