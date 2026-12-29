using dotnetService.Domain;
using Microsoft.EntityFrameworkCore;

namespace dotnetService.Infrastructure.Postgres;

public class AppDbContext : DbContext
{
     private readonly string _connectionString;
     public AppDbContext(string connectionString)
     {
          _connectionString = connectionString;
     }
     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
     {
          optionsBuilder.UseNpgsql(_connectionString);
     }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
          modelBuilder.Entity<DepartmentLocation>().HasKey(dl => dl.Id);
          modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }


}
