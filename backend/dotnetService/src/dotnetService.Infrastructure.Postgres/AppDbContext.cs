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
          base.OnConfiguring(optionsBuilder);

          optionsBuilder.UseNpgsql(_connectionString);
    }
}
