using System;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace MyApp.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Product> Products { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString =
            "Server=localhost;Database=ProductDB;User=root;Password=hJrJf#db2pWYX$#2;";
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 26));
        optionsBuilder.UseMySql(connectionString, serverVersion);
    }
}
