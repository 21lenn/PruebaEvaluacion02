using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PruebaEvaluacion02.Data
{
    // Esta clase le dice a EF cómo crear ApplicationDbContext en tiempo de diseño
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlite("Data Source=PruebaEvaluacion02.db");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
