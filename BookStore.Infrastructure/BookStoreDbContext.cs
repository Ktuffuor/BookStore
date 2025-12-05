using System;
using BookStore.Domain;
using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure
{
    public class BookStoreDbContext : DbContext
    {
        public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options): base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);
        }

        public DbSet<Book> Books { get; set; }
    }
}
