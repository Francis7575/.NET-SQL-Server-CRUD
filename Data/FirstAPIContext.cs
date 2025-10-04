using FirstAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Data
{
    public class FirstAPIContext: DbContext
    {
        public FirstAPIContext(DbContextOptions<FirstAPIContext> options): base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>().HasData(
            new Book
            { Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
            new Book
            { Id = 2, Title = "1985", Author = "Test", Year = 1955 }
                );
        }
        public DbSet<Book> Books { get; set; }
        }
}
