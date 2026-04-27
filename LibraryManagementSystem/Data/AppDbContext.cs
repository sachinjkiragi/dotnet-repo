using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; } 
        public DbSet<Student> Students { get; set; }
        public DbSet<IssueRecord> IssueRecords { get; set; }
        public DbSet<Branch> Branches { get; set; } 
        public DbSet<Librarian> Librarian { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Librarian>().HasData(
                new Librarian
                {
                    Id = 1,
                    Email = "admin@gmail.com",
                    Password = "admin@gmail.com"
                });
        }
    }
}
