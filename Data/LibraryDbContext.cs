using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options) { }

        public DbSet<Book> Books => Set<Book>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Clean Code", Author = "Robert Martin", ISBN = "9780132350884", CopiesAvailable = 5, TimesBorrowed = 12 },
            new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "9780201616224", CopiesAvailable = 3, TimesBorrowed = 9 },
            new Book { Id = 3, Title = "C# in Depth", Author = "Jon Skeet", ISBN = "9781617294532", CopiesAvailable = 4, TimesBorrowed = 15 },
            new Book { Id = 4, Title = "Design Patterns", Author = "Erich Gamma", ISBN = "9780201633610", CopiesAvailable = 2, TimesBorrowed = 20 },
            new Book { Id = 5, Title = "Refactoring", Author = "Martin Fowler", ISBN = "9780201485677", CopiesAvailable = 6, TimesBorrowed = 7 }
        );

        modelBuilder.Entity<AppUser>().HasData(
            new AppUser { Id = 1, Username = "admin", Password = "admin123", Role = "Admin" },
            new AppUser { Id = 2, Username = "user", Password = "user123", Role = "User" }
        );
    }
    }
}