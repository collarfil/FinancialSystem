using FinancialSystemApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FinancialSystemApp.Migrations
{
    public class FinancialDbContextFactory : IDesignTimeDbContextFactory<FinancialDbContext>
    {
        public FinancialDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FinancialDbContext>();
            optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=FinancialDb;Integrated Security=True;TrustServerCertificate=True");
            return new FinancialDbContext(optionsBuilder.Options);
        }
    }
}
