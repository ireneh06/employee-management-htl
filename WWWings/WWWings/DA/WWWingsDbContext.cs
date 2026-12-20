
using BO;
using Microsoft.EntityFrameworkCore;

namespace DA
{
    public class WWWingsDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=WWWings;TrustServerCertificate=true;Trusted_Connection=True;MultipleActiveResultSets=true");
        }

        public DbSet<Employee> Employees { get; set; } //using BO; um fehler zu beheben! sonst erkennt <Employee> nicht

    }
}
