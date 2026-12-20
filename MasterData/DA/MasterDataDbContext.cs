using BO;
using Microsoft.EntityFrameworkCore; 
namespace DA;

public class MasterDataDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=MasterData;TrustServerCertificate=true;Trusted_Connection=True;MultipleActiveResultSets=true");
    }

    public DbSet<Employee> Employees { get; set; } 
}
