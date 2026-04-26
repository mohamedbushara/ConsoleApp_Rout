using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp_Rout
{
    #region 1. Data Models (Entities)
    // الكيانات المطلوبة بناءً على دراسة حالة المكتبة
    public class Book
    {
        public int Id { get; set; } // Primary Key by convention
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public int PublishedYear { get; set; }
        public bool IsInStock { get; set; }
    }

    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Biography { get; set; }
        public DateTime DateOfBirth { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
    #endregion

    #region 2. DbContext Configuration
    
    public class BookstoreDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
            optionsBuilder.UseSqlServer("Server=MOHAMEDBUSHARA\\SQLEXPRESS;Database=ReadMoreBooksDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            
            using (var context = new BookstoreDbContext())
            {
                Console.WriteLine("=== EF Core Assignment ===");
                if (context.Database.EnsureCreated())  
                    Console.WriteLine("Database 'ReadMoreBooksDb' created successfully!");
                else
                    Console.WriteLine("Database already exists.");
            }

            
            SolveLinqAssignment();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void SolveLinqAssignment()
        {
            Console.WriteLine("\n=== LINQ Assignment Solutions ===");
 
            var ProductList = new List<dynamic>(); 

            
            var q1 = ProductList.Where(p => p.Category == "Seafood");
 
            var q2 = ProductList.Select(p => p.ProductName);

          
            var q3 = ProductList.OrderBy(p => p.UnitPrice);

            
            var q6 = ProductList.Select(p => new {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

           
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BIUeBeRrY", "ClOvEr", "cHeRry" };
            var q12 = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var q13 = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();

            Console.WriteLine("LINQ queries have been initialized successfully.");
        }
    }
}