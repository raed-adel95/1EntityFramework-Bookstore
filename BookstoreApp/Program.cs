using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BookstoreApp.Data;
using BookstoreApp.Models;

namespace BookstoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using var db = new BookstoreDbContext();

            if (!db.Books.Any())
            {
                var cat = new Category
                {
                    Name = "programing",
                    Description = "books about coding and devlopment",
                    IsActive = true
                };

                var auth = new Author
                {
                    FirstName = "ahmed",
                    LastName = "ali",
                    Email = "ahmed.ali@gamil.com",
                    Biography = "good author",
                    DateOfBirth = new DateTime(1995, 5, 10)
                };

                var b = new Book
                {
                    Title = "learn c sharp fast",
                    ISBN = "123456789",
                    Price = 50.5m,
                    NumberOfPages = 200,
                    PublishedYear = 2023,
                    IsInStock = true,
                    Author = auth,
                    Category = cat
                };

                db.Books.Add(b);
                db.SaveChanges();
            }

            var data = db.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .First();

            Console.WriteLine($"{data.Title} - {data.Price} - {data.Author.FullName} - {data.Category.Name}");

            Console.WriteLine("\n--- Schema Verification ---");
            var authorMeta = db.Model.FindEntityType(typeof(Author))!;
            Console.WriteLine($"Table: {authorMeta.GetTableName()}");
            foreach (var p in authorMeta.GetProperties())
            {
                Console.WriteLine($"{p.GetColumnName()} | {p.GetColumnType()} | Nullable: {p.IsNullable}");
            }

            var bookMeta = db.Model.FindEntityType(typeof(Book))!;
            Console.WriteLine($"\nTable: {bookMeta.GetTableName()}");
            foreach (var p in bookMeta.GetProperties())
            {
                Console.WriteLine($"{p.GetColumnName()} | {p.GetColumnType()} | Nullable: {p.IsNullable}");
            }
        }
    }
}