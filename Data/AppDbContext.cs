using Microsoft.EntityFrameworkCore;
using StockProWeb.Models;
using BCrypt.Net;

namespace StockProWeb.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seeding admin and user accounts with BCrypt hashed passwords
        var adminPassword = BCrypt.Net.BCrypt.HashPassword("admin123");
        var userPassword = BCrypt.Net.BCrypt.HashPassword("user123");

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", Password = adminPassword, Role = "Admin", Email = "admin@stockpro.com" },
            new User { Id = 2, Username = "user", Password = userPassword, Role = "User", Email = "user@stockpro.com" }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Aliments" },
            new Category { Id = 2, Name = "Boissons" },
            new Category { Id = 3, Name = "Cosmétique" }
        );
    }
}
